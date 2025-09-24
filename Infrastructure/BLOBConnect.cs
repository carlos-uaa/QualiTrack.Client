using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using System.Net.Http.Headers;

namespace DigitalPIR.Client.Infrastructure
{
    public class BLOBConnect(IConfiguration configuration)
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

        public async Task<bool> UploadVideoAsync(string ControlNumber, string fileName, Stream fileStream, string contentType)
        {
            using (var http = new HttpClient { Timeout = TimeSpan.FromMinutes(15) })
            {
                try
                {
                    var blobName = $"{ControlNumber}/{fileName}";

                    // Split SAS into URL + token
                    var sasParts = _containerSAS.Split('?');
                    var containerUrl = sasParts[0];  // https://account.blob.core.windows.net/videos
                    var sasToken = sasParts[1];      // sv=...&sig=...

                    var blobUrl = $"{containerUrl}/{blobName}?{sasToken}";

                    using var content = new StreamContent(fileStream);
                    content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    content.Headers.Add("x-ms-blob-type", "BlockBlob");

                    var response = await http.PutAsync(blobUrl, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Upload failed: {response.StatusCode} - {error}");
                    }

                    return response.IsSuccessStatusCode;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex}");
                    return false;
                }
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
