
namespace DigitalPIR.Client.Services.ExternalFileService
{
    public class ExternalFileService : IExternalFileService
    {
        private readonly HttpClient _httpClient;

        public ExternalFileService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Stream?> GetEvidenceStreamAsync(string path)
        {
            var form = new MultipartFormDataContent
            {
                { new StringContent(path), "path" }
            };

            var response = await _httpClient.PostAsync("ExternalCalls/PirEvidenceExternal", form);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStreamAsync();
            }

            return null;
        }

        public async Task<(byte[] content, string contentType)> GetFileAsync(string dir, string name)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(dir), "dir" },
                { new StringContent(name), "name" }
            };

            var response = await _httpClient.PostAsync("ExternalCalls/Recover", formData);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("No se pudo recuperar el archivo desde la API externa.");
            }

            var content = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";

            return (content, contentType);
        }
    }
}
