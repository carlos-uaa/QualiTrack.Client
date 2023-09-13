using DigitalPIR.Client.DataModels;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace DigitalPIR.Client.Services.FileService
{
    public class FileService : IFileService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;

        public FileService(HttpClient http, IJSRuntime jSRuntime)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _js = jSRuntime;
        }

        public async Task DownloadFileEvidence(int idfile, string filename, int? search = null, string? rel = null) //rel can be a ctrl number or another related element
        {
            HttpResponseMessage? response;

            response = await _http.GetAsync($"Files/Evidence/{idfile}?type={search}&&relation={rel}");

            if (!response.IsSuccessStatusCode)
            {
                await _js.InvokeVoidAsync("alert", "Error File Download");
            }
            else
            {
                var fileStream = response.Content.ReadAsStreamAsync();
                using var streamRef = new DotNetStreamReference(stream: await fileStream);
                await _js.InvokeVoidAsync("downloadFileFromStream", $"{filename}", streamRef);
            }
        }

        public async Task<string?> RecoverImage(int rel, int type, string name)
        {
            var response = await _http.GetAsync($"Files/Recover/{rel}?type={type}&&filename={name}");
            if (response.IsSuccessStatusCode)
            {
                var Rcontent = await response.Content.ReadAsStreamAsync();
                var headers = response.Content.Headers;
                using MemoryStream ms = new();
                await Rcontent.CopyToAsync(ms);
                string MediaUri = $"data:{headers.ContentType.MediaType};base64,{Convert.ToBase64String(ms.ToArray())}";
                return MediaUri;
            }
            return null;
        }

        public async Task<FileUpload> UploadEvidences(MultipartFormDataContent? contentfiles, int pirId)
        {
            try
            {
                var response = await _http.PostAsync($"Files/UploadEvidences?pirId={pirId}", contentfiles);

                if (response.IsSuccessStatusCode)
                {

                    var result = await response.Content.ReadFromJsonAsync<FileUpload>();
                    return result;

                }
                else
                {
                    await _js.InvokeVoidAsync("alert", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error while making the request: {ex.Message}");
            }
            catch (TaskCanceledException ex)
            {
                Console.WriteLine($"The request has been canceled: {ex.Message}");
            }

            return null;
        }

        public async Task<FileUpload> UploadDocumentation(MultipartFormDataContent? contentfiles, int pirId)
        {
            try
            {
                var response = await _http.PostAsync($"Files/UploadPartsDocumentation?pirId={pirId}", contentfiles);

                if (response.IsSuccessStatusCode)
                {

                    var result = await response.Content.ReadFromJsonAsync<FileUpload>();
                    return result;

                }
                else
                {
                    await _js.InvokeVoidAsync("alert", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error while making the request: {ex.Message}");
            }
            catch (TaskCanceledException ex)
            {
                Console.WriteLine($"The request has been canceled: {ex.Message}");
            }

            return null;
        }

        public async Task<bool> UploadPartFiles(MultipartFormDataContent request)
        {
            //_http.Timeout = System.Threading.Timeout.InfiniteTimeSpan;
            var response = await _http.PostAsync("Files", request);
            //_http.Timeout = TimeSpan.FromSeconds(100);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UploadSupplierFiles(MultipartFormDataContent request)
        {
            var token = new CancellationTokenSource(Timeout.InfiniteTimeSpan);
            var response = await _http.PostAsync("Files/supplier", request, token.Token);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UploadUsersFile(MultipartFormDataContent request)
        {
            var token = new CancellationTokenSource(Timeout.InfiniteTimeSpan);
            var response = await _http.PostAsync("Files/UploadUsers", request, token.Token);
            return response.IsSuccessStatusCode;
        }
    }
}
