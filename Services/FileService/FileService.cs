using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using DigitalPIR.Client.Shared;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;


namespace DigitalPIR.Client.Services.FileService
{
    public class FileService : IFileService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;
        private readonly ISnackbar _snackbar;
        private readonly IDialogService _dialog;

        public FileService(HttpClient http, IJSRuntime jSRuntime, ISnackbar snackbar, IDialogService dialog)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _js = jSRuntime;
            _snackbar = snackbar;
            _dialog = dialog;
        }

        public async Task DownloadFileEvidence(int idfile, string filename, int? search = null, string? rel = null) //rel can be a ctrl number or another related element
        {
            HttpResponseMessage? response;
            DialogOptions options = new DialogOptions() { CloseOnEscapeKey = true, BackdropClick = false, CloseButton = true };

            response = await _http.GetAsync($"Files/Evidence/{idfile}?type={search}&&relation={rel}");

            if (!response.IsSuccessStatusCode)
            {
                _snackbar.Add("An error ocurred trying to download the File", Severity.Error);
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
            DialogOptions options = new DialogOptions() { CloseOnEscapeKey = true, BackdropClick = false, CloseButton = true };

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
                    _snackbar.Add("An error ocurred in the File Upload", Severity.Error);

                    DialogParameters parameters;

                    parameters = new DialogParameters();
                    parameters.Add("ContentText", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
                    parameters.Add("ButtonText", "Ok");

                    var dialogFile = await _dialog.ShowAsync<InformationDialog>("Files upload fail", parameters, options);
                    var resultFile = await dialogFile.Result;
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
            DialogOptions options = new DialogOptions() { CloseOnEscapeKey = true, BackdropClick = false, CloseButton = true };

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
                    _snackbar.Add("An error ocurred in the File Upload", Severity.Error);

                    DialogParameters parameters;

                    parameters = new DialogParameters();
                    parameters.Add("ContentText", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
                    parameters.Add("ButtonText", "Ok");

                    var dialogFile = await _dialog.ShowAsync<InformationDialog>("Files upload fail", parameters, options);
                    var resultFile = await dialogFile.Result;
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

        public async Task<FileUpload> UploadSupplierDocumentation(MultipartFormDataContent? contentfiles, int pirId, int type)
        {
            DialogOptions options = new DialogOptions() { CloseOnEscapeKey = true, BackdropClick = false, CloseButton = true };

            try
            {
                var response = await _http.PostAsync($"Files/UploadSupplierDocumentation?pirId={pirId}&type={type}", contentfiles);

                if (response.IsSuccessStatusCode)
                {

                    var result = await response.Content.ReadFromJsonAsync<FileUpload>();
                    return result;

                }
                else
                {
                    _snackbar.Add("An error ocurred in the File Upload", Severity.Error);

                    DialogParameters parameters;

                    parameters = new DialogParameters();
                    parameters.Add("ContentText", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
                    parameters.Add("ButtonText", "Ok");

                    var dialogFile = await _dialog.ShowAsync<InformationDialog>("Files upload fail", parameters, options);
                    var resultFile = await dialogFile.Result;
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

        public async Task<FileUpload> UploadRejectDocumentation(MultipartFormDataContent? contentfiles, int pirId)
        {
            DialogOptions options = new DialogOptions() { CloseOnEscapeKey = true, BackdropClick = false, CloseButton = true };

            try
            {
                var response = await _http.PostAsync($"Files/UploadPartsRejectDocumentation?pirId={pirId}", contentfiles);

                if (response.IsSuccessStatusCode)
                {

                    var result = await response.Content.ReadFromJsonAsync<FileUpload>();
                    return result;

                }
                else
                {
                    _snackbar.Add("An error ocurred in the File Upload", Severity.Error);

                    DialogParameters parameters;

                    parameters = new DialogParameters();
                    parameters.Add("ContentText", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
                    parameters.Add("ButtonText", "Ok");

                    var dialogFile = await _dialog.ShowAsync<InformationDialog>("Files upload fail", parameters, options);
                    var resultFile = await dialogFile.Result;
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

        public async Task<ServiceResponse<UploadPartsResponse>> UploadPartFiles(MultipartFormDataContent request)
        {
            var response = await _http.PostAsync("Files", request);

            var content = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<ServiceResponse<UploadPartsResponse>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result;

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

        public async Task<ServiceResponse<UploadResumeDto>> UpdatePartialUsersInfo(MultipartFormDataContent file)
        {
            var token = new CancellationTokenSource(Timeout.InfiniteTimeSpan);
            var response = await _http.PostAsync("Files/UpdatePartialUsersInfo", file, token.Token);
            return response.Content.ReadFromJsonAsync<ServiceResponse<UploadResumeDto>>(_options).Result;
        }

        public string GetContentType(string b64str)
        {
            if (string.IsNullOrWhiteSpace(b64str))
                return "application/octet-stream";

            var match = System.Text.RegularExpressions.Regex.Match(b64str, @"data:(.*?);base64,");
            if (match.Success)
                return match.Groups[1].Value; // e.g. "video/mp4"
            
            return "application/octet-stream";
        }
    }
}
