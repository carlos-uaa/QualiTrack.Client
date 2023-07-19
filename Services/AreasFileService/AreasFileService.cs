using DigitalPIR.Client.Services.AreasFileService;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace DigitalPIR.Client.Services.FileService
{
    public class AreasFileService : IAreasFileService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public AreasFileService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<bool> UploadFiles(MultipartFormDataContent request)
        {
            var response = await _http.PostAsync("Files/areas", request);
            return response.IsSuccessStatusCode;
        }
    }
}
