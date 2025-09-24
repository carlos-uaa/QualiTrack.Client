using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using DigitalPIR.Client.Services.ProgressService;
using DigitalPIR.Client.Shared;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;

namespace DigitalPIR.Client.Infrastructure
{
    public class BLOBConnect(IConfiguration configuration, ProgressService _progressService)
    {
        private readonly string? _connectionString = configuration.GetSection("AzureStorageSettings:BLOB_CONNECTION_STRING").Value;
        private readonly string? _containerName = configuration.GetSection("AzureStorageSettings:BLOB_CONTAINER_NAME").Value;
        private readonly string? _containerSAS = configuration.GetSection("AzureStorageSettings:ContainerSasUrl").Value;


        public async Task<string> GetBlobSasToken(string blobName)
        {
            var blobSvcClient = new BlobServiceClient(_connectionString);
            var containerClient = blobSvcClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            var sasBuilder = new BlobSasBuilder(BlobContainerSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(15))
            {
                BlobContainerName = _containerName,
                BlobName = blobName,
                Resource = "b",
                //StartsOn = DateTimeOffset.UtcNow.AddMinutes(-1),
                //ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(15)
            };
            await containerClient.SetAccessPolicyAsync(PublicAccessType.None);
            //sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var sasToken = blobClient.GenerateSasUri(sasBuilder).Query;
            return await Task.FromResult($"{blobClient.Uri}{sasToken}");
        }

        // code to list all blobs in a container
        public List<string> ListBlobs()
        //public List<string> ListBlobs(string ControlNumber)
        {
            var blobSvcClient = new BlobServiceClient(_connectionString);
            var containerClient = blobSvcClient.GetBlobContainerClient(_containerName);
            //in case we need to filter by file type
            //var blobs = containerClient.GetBlobs(prefix: ControlNumber).Select(b => b.Name).Where(b => b.EndsWith(".mp4")).ToList();
            //var blobs = containerClient.GetBlobs(prefix: ControlNumber).Select(b => b.Name).ToList();
            var blobs = containerClient.GetBlobs().Select(b => b.Name).ToList();
            return blobs;
        }


        public async Task<Stream> GetBlobFileStream(string blobName)
        {
            var blobSvcClient = new BlobServiceClient(_connectionString);
            var containerClient = blobSvcClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(blobName);
            return await blobClient.OpenReadAsync();
        }

        // public async Task<bool> UploadVideoAsync(string ControlNumber, string fileName, Stream fileStream, string contentType)
        // {
        //     using (var http = new HttpClient { Timeout = TimeSpan.FromMinutes(15) })
        //     {
        //         try
        //         {
        //             var blobName = $"{ControlNumber}/{fileName}";

        //             // Split SAS into URL + token
        //             var sasParts = _containerSAS.Split('?');
        //             var containerUrl = sasParts[0];  // https://account.blob.core.windows.net/videos
        //             var sasToken = sasParts[1];      // sv=...&sig=...

        //             var blobUrl = $"{containerUrl}/{blobName}?{sasToken}";

        //             using var content = new StreamContent(fileStream);
        //             content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        //             content.Headers.Add("x-ms-blob-type", "BlockBlob");

        //             var response = await http.PutAsync(blobUrl, content);

        //             if (!response.IsSuccessStatusCode)
        //             {
        //                 var error = await response.Content.ReadAsStringAsync();
        //                 Console.WriteLine($"Upload failed: {response.StatusCode} - {error}");
        //             }

        //             return response.IsSuccessStatusCode;
        //         }
        //         catch (Exception ex)
        //         {
        //             Console.WriteLine($"Exception: {ex}");
        //             return false;
        //         }
        //     }
        // }

        public async Task<bool> UploadVideoAsync(string ControlNumber, string fileName, Stream fileStream, string contentType)
        {
            long totalBytes = fileStream.Length;
            const int blockSize = 4 * 1024 * 1024; // 4 MB
            const int maxRetries = 3;
            int totalBlocks = (int)Math.Ceiling((double)totalBytes / blockSize);

            int blocksUploaded = 0;

            using var http = new HttpClient(); // No huge timeout needed for small chunks

            try
            {
                var blobName = $"{ControlNumber}/{fileName}";
                var sasParts = _containerSAS.Split('?');
                var containerUrl = sasParts[0];  // https://account.blob.core.windows.net/videos
                var sasToken = sasParts[1];      // sv=...&sig=...

                var blockIds = new List<string>();
                byte[] buffer = new byte[blockSize];
                int bytesRead;
                int blockNumber = 0;

                while ((bytesRead = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    blockNumber++;
                    string blockId = Convert.ToBase64String(Encoding.UTF8.GetBytes($"block-{blockNumber:D6}"));
                    blockIds.Add(blockId);

                    using var chunkStream = new MemoryStream(buffer, 0, bytesRead);
                    var requestUri = $"{containerUrl}/{blobName}?{sasToken}&comp=block&blockid={blockId}";
                    using var content = new StreamContent(chunkStream);
                    content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    content.Headers.Add("x-ms-blob-type", "BlockBlob");

                    int attempt = 0;
                    HttpResponseMessage response = null;
                    while (attempt < maxRetries)
                    {
                        attempt++;
                        response = await http.PutAsync(requestUri, content);
                        if (response.IsSuccessStatusCode) break;

                        Console.WriteLine($"Block {blockNumber} upload failed (attempt {attempt}): {response.StatusCode}");
                        if (attempt < maxRetries) await Task.Delay(2000); // wait before retry
                    }

                    if (response == null || !response.IsSuccessStatusCode)
                    {
                        var error = response != null ? await response.Content.ReadAsStringAsync() : "No response";
                        Console.WriteLine($"Failed to upload block {blockNumber}: {error}");
                        return false;
                    }

                    blocksUploaded++;
                    double progress = (double)blocksUploaded / totalBlocks * 100;
                    
                    _progressService.SetProgress(progress);
                }

                // Commit all blocks
                var blockListXml = new XElement("BlockList",
                    blockIds.Select(id => new XElement("Latest", id))
                ).ToString();

                var commitUri = $"{containerUrl}/{blobName}?{sasToken}&comp=blocklist";
                using var commitContent = new StringContent(blockListXml, Encoding.UTF8, "application/xml");

                var commitResponse = await http.PutAsync(commitUri, commitContent);
                if (!commitResponse.IsSuccessStatusCode)
                {
                    var error = await commitResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"Commit failed: {commitResponse.StatusCode} - {error}");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex}");
                return false;
            }
        }


        public string GetVideoUrl(string sourceName)
        {
            if (string.IsNullOrEmpty(_containerSAS) || string.IsNullOrEmpty(_containerName))
                throw new InvalidOperationException("Container SAS or name is not configured.");

            // Make sure containerSAS does NOT already have a trailing slash

            var sasParts = _containerSAS.Split('?');
            var containerUrl = sasParts[0];  // https://account.blob.core.windows.net/videos
            var sasToken = sasParts[1];

            // Build full URL
            var videoUrl = $"{containerUrl}/{sourceName}?{sasToken}";
            return videoUrl;
        }

        public async Task<bool> DeleteVideoAsync(string blobName)
        {
            try
            {
                var blobSvcClient = new BlobServiceClient(_connectionString);
                var containerClient = blobSvcClient.GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(blobName);

                var response = await blobClient.DeleteIfExistsAsync();
                return response.Value;
            }
            catch (Exception)
            {
                // Log exception here if logging is available
                return false;
            }
        }
    }
}
