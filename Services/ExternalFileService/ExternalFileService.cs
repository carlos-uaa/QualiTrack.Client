
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace DigitalPIR.Client.Services.ExternalFileService
{
    public class ExternalFileService : IExternalFileService
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _js;

        public ExternalFileService(HttpClient httpClient, IJSRuntime js)
        {
            _httpClient = httpClient;
            _js = js;
        }

        public async Task<Stream?> GetEvidenceStreamAsync(string path)
        {
            var parameters = new Dictionary<string, string>
            {
                { "path", path }
            };

            var content = new FormUrlEncodedContent(parameters);

            var response = await _httpClient.PostAsync("ExternalCalls/PirEvidenceExternal", content);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStreamAsync();
            }

            return null;

        }

        public async Task<string> GetVideoThumbnail(string uri)
        {
            if (string.IsNullOrEmpty(uri))
                return null;

            try
            {
                var requestUri = $"ExternalCalls/PirVideoThumbnail?path={Uri.EscapeDataString(uri)}";

                var bytes = await _httpClient.GetByteArrayAsync(requestUri);
                return $"data:image/jpeg;base64,{Convert.ToBase64String(bytes)}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generando thumbnail para {uri}: {ex.Message}");
            }

            return null;
        }

        public async Task<Stream?> GetVideoStreamAsync(string path)
        {
            var requestUri = $"ExternalCalls/PirVideoExternal?path={Uri.EscapeDataString(path)}";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
            var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

            if (response.IsSuccessStatusCode)
            {
                return response.Content.ReadAsStream();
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

        public async Task DownloadFile(int fileId, int pirId)
        {
            var response = await _httpClient.GetAsync($"ExternalCalls/DownloadFile?fileId={fileId}&pirId={pirId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Error al descargar el archivo.");
            }

            var fileName = GetFileNameFromHeaders(response) ?? "archivo";

            using var stream = await response.Content.ReadAsStreamAsync();
            using var streamRef = new DotNetStreamReference(stream);

            await _js.InvokeVoidAsync("downloadFileFromStream", fileName, streamRef);
        }

        private string? GetFileNameFromHeaders(HttpResponseMessage response)
        {
            if (response.Content.Headers.ContentDisposition != null)
                return response.Content.Headers.ContentDisposition.FileName?.Trim('"');

            if (response.Content.Headers.TryGetValues("Content-Disposition", out var values))
            {
                var header = values.FirstOrDefault();
                if (header != null && header.Contains("filename="))
                {
                    var parts = header.Split("filename=");
                    return parts.Length > 1 ? parts[1].Trim('"') : null;
                }
            }
            return null;
        }

        public async Task<FileUpload> UploadFromExternal(MultipartFormDataContent content, int pirId, int type)
        {
            string url = $"ExternalCalls/UploadFromExternal?pirId={pirId}&type={type}";

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException("Error al subir el archivo al servidor externo.");
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<FileUpload>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result!;
        }

    }
}
