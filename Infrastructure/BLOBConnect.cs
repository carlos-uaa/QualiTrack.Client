using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using DigitalPIR.Client.Services.ProgressService;
using DigitalPIR.Client.Shared;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Net;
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
        //     //Declare files information and block size to split into
        //     long totalBytes = fileStream.Length;
        //     const int blockSize = 2 * 1024 * 1024; // 2 MB
        //     const int maxRetries = 3;
        //     int totalBlocks = (int)Math.Ceiling((double)totalBytes / blockSize);

        //     blocksUploaded = 0;

        //     _progressService.SetProgress(0);

        //     using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(30) }; // Big timeout in case of bad connection

        //     try
        //     {
        //         //Generate final blob url
        //         var blobName = $"{ControlNumber}/{fileName}";
        //         var sasParts = _containerSAS.Split('?');
        //         var containerUrl = sasParts[0];  // https://account.blob.core.windows.net/videos
        //         var sasToken = sasParts[1];      // sv=...&sig=...

        //         var blockIds = new List<string>();
        //         byte[] buffer = new byte[blockSize];
        //         int bytesRead;
        //         int blockNumber = 0;

        //         var uploadTasks = new List<Task>();
        //         //Read from file by block
        //         while ((bytesRead = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
        //         {
        //             // Zero out buffer to avoid stale data
        //             if (bytesRead < buffer.Length)
        //                 Array.Clear(buffer, bytesRead, buffer.Length - bytesRead);
        //             blockNumber++;

        //             string blockId = Convert.ToBase64String(Encoding.UTF8.GetBytes($"block-{blockNumber:D6}"));
        //             blockIds.Add(blockId);

        //             var chunkData = new byte[bytesRead];

        //             Buffer.BlockCopy(buffer, 0, chunkData, 0, bytesRead);

        //             uploadTasks.Add(UploadBlockAsync(blockId, chunkData, containerUrl, blobName
        //             , sasToken, contentType, totalBlocks, http));

        //             // limit concurrency to avoid flooding
        //             if (uploadTasks.Count >= 4)
        //             {
        //                 await Task.WhenAll(uploadTasks);
        //                 uploadTasks.Clear();
        //             }
        //         }

        //         // flush leftovers
        //         if (uploadTasks.Count > 0)
        //             await Task.WhenAll(uploadTasks);

        //         // Commit all blocks
        //         var blockListXml = new XElement("BlockList",
        //             blockIds.Select(id => new XElement("Latest", id))
        //         ).ToString();

        //         var commitUri = $"{containerUrl}/{blobName}?{sasToken}&comp=blocklist";
        //         using var commitContent = new StringContent(blockListXml, Encoding.UTF8, "application/xml");

        //         var commitResponse = await http.PutAsync(commitUri, commitContent);
        //         if (!commitResponse.IsSuccessStatusCode)
        //         {
        //             var error = await commitResponse.Content.ReadAsStringAsync();
        //             Console.WriteLine($"Commit failed: {commitResponse.StatusCode} - {error}");
        //             return false;
        //         }


        //         await Task.Delay(2000);
        //         return true;
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"Exception: {ex}");
        //         return false;
        //     }
        // }

        public async Task<bool> UploadVideoAsync(string ControlNumber, string fileName, string base64String, string contentType)
        {
            const int blockSize = 2 * 1024 * 1024; // 2 MB
            int totalBytes = (int)(base64String.Length * 3 / 4); // approximate size after base64 decode
            int totalBlocks = (int)Math.Ceiling((double)totalBytes / blockSize);

            blocksUploaded = 0;
            _progressService.SetProgress(0);

            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };

            try
            {
                var blobName = $"{ControlNumber}/{fileName}";
                var sasParts = _containerSAS.Split('?');
                var containerUrl = sasParts[0];
                var sasToken = sasParts[1];

                var blockIds = new List<string>();
                int blockNumber = 0;

                var uploadTasks = new List<Task>();

                // Each 4 base64 chars = 3 bytes
                int base64BlockSize = (int)((blockSize + 2) / 3.0) * 4;
                int i = 0;

                while(i < base64String.Length)
                {
                    int remaining = base64String.Length - i;
                    if (remaining <= 0) break;

                    int length = Math.Min(base64BlockSize, remaining);
                    int alignedLength = (length / 4) * 4;
                    if (alignedLength == 0) alignedLength = remaining;

                    string base64Chunk = base64String.Substring(i, alignedLength);

                    byte[] chunkData = Convert.FromBase64String(base64Chunk);

                    i += alignedLength;

                    blockNumber++;
                    string blockId = Convert.ToBase64String(Encoding.UTF8.GetBytes($"block-{blockNumber:D6}"));
                    blockIds.Add(blockId);

                    // Upload each block (limit concurrency if needed)
                    //await UploadBlockAsync(blockId, chunkData, containerUrl, blobName, sasToken, contentType, totalBlocks, http);

                    uploadTasks.Add(UploadBlockAsync(blockId, chunkData, containerUrl, blobName
                     , sasToken, contentType, totalBlocks, http));

                     // limit concurrency to avoid flooding
                     if (uploadTasks.Count >= 4)
                     {
                         await Task.WhenAll(uploadTasks);
                         uploadTasks.Clear();
                     }

                }

                if (uploadTasks.Count > 0)
                     await Task.WhenAll(uploadTasks);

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

        int blocksUploaded = 0;

        async Task UploadBlockAsync(string blockId, byte[] chunkData,
            string containerUrl,
            string blobName,
            string sasToken,
            string contentType,
            int totalBlocks,
            HttpClient http)
        {
            //Generate chunk request
            using var chunkStream = new MemoryStream(chunkData);
            var requestUri = $"{containerUrl}/{blobName}?{sasToken}&comp=block&blockid={blockId}";
            using var content = new StreamContent(chunkStream);
            content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            content.Headers.Add("x-ms-blob-type", "BlockBlob");

            int attempt = 0;
            HttpResponseMessage response = null;
            while (attempt < 3)
            {
                attempt++;
                response = await http.PutAsync(requestUri, content);
                if (response.IsSuccessStatusCode) break;

                Console.WriteLine($"Block {blockId} upload failed (attempt {attempt}): {response.StatusCode}");
                if (attempt < 3) await Task.Delay(2000); // wait before retry
            }

            if (response == null || !response.IsSuccessStatusCode)
            {
                var error = response != null ? await response.Content.ReadAsStringAsync() : "No response";
                Console.WriteLine($"Failed to upload block {blockId}: {error}");
                throw new WebException("An error occurred while accessing the web resource.", WebExceptionStatus.ConnectFailure);
            }

            // update progress
            int done = Interlocked.Increment(ref blocksUploaded);
            double progress = (double)done / totalBlocks * 100;
            _progressService.SetProgress(progress);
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
            if (string.IsNullOrEmpty(_containerSAS) || string.IsNullOrEmpty(_containerName))
                throw new InvalidOperationException("Container SAS or name is not configured.");

            // Make sure containerSAS does NOT already have a trailing slash

            var sasParts = _containerSAS.Split('?');
            var containerUrl = sasParts[0];  // https://account.blob.core.windows.net/videos
            var sasToken = sasParts[1];

            // Build full URL
            var videoUrl = $"{containerUrl}/{blobName}?{sasToken}";
            using var http = new HttpClient();

            var response = await http.DeleteAsync(videoUrl);
            return response.IsSuccessStatusCode;
        }
        
        public async Task<bool> MoveVideoContainerAsync(string blobName, string oldBlobName,
        string newControlNumber, string oldControlNumber)
        {
            if (string.IsNullOrEmpty(_containerSAS) || string.IsNullOrEmpty(_containerName))
                throw new InvalidOperationException("Container SAS or name is not configured.");

            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };

            // Make sure containerSAS does NOT already have a trailing slash

            try
            {
                var sasParts = _containerSAS.Split('?');
                var containerUrl = sasParts[0];  // https://account.blob.core.windows.net/videos
                var sasToken = sasParts[1];

                var encodedSourceBlobName = Uri.EscapeDataString(oldBlobName);
                var encodedDestinationBlobName = Uri.EscapeDataString(blobName);

                var oldSourceName = $"{oldControlNumber}/{encodedSourceBlobName}";
                var newDestinyName = $"{newControlNumber}/{encodedDestinationBlobName}";

                var copyUrl = $"{containerUrl}/{newDestinyName}?{sasToken}";
                var copySourceUrl = $"{containerUrl}/{oldSourceName}?{sasToken}";

                Console.WriteLine($"Copying from {copySourceUrl} to {copyUrl}");

                var copyRequest = new HttpRequestMessage(HttpMethod.Put, copyUrl);
                copyRequest.Headers.Add("x-ms-copy-source", copySourceUrl);
                copyRequest.Headers.Add("x-ms-version", "2020-10-02");
                copyRequest.Headers.Add("x-ms-date", DateTime.UtcNow.ToString("R"));
                copyRequest.Headers.Add("x-ms-blob-type", "BlockBlob");

                var copyResponse = await http.SendAsync(copyRequest);
                copyResponse.EnsureSuccessStatusCode();
                Console.WriteLine("✅ Blob copied successfully.");

                // 2️⃣ Delete the old blob
                // var deleteUrl = $"https://{storageAccount}.blob.core.windows.net/{container}/{oldBlob}{sasToken}";
                var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, copySourceUrl);
                deleteRequest.Headers.Add("x-ms-version", "2020-10-02");
                deleteRequest.Headers.Add("x-ms-date", DateTime.UtcNow.ToString("R"));

                var deleteResponse = await http.SendAsync(deleteRequest);
                deleteResponse.EnsureSuccessStatusCode();
                Console.WriteLine("✅ Old blob deleted successfully.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception during move: {ex}");
                return false;
            }
        }
    }
}
