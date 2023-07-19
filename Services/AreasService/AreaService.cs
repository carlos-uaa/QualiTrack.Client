using DigitalPIR.Client.DataModels;
using DocumentFormat.OpenXml.Drawing;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.AreasService
{
    public class AreaService : IAreaService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public AreaService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }
        public async Task<Areas> CreateArea(Areas area)
        {
            var response = await _http.PostAsJsonAsync("Areas", area);
            area = await response.Content.ReadFromJsonAsync<Areas>();
            return area;
        }

        public async Task<bool> DeleteArea(Areas area)
        {
            var response = await _http.DeleteAsync($"Areas/{area.AreaID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<Areas> GetAreaById(int areaId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Areas>> GetAreas()
        {
            return await _http.GetFromJsonAsync<List<Areas>>("Areas");
        }

        public async Task<Areas> UpdateArea(Areas area)
        {
            var response = await _http.PutAsJsonAsync("Areas", area);
            area = await response.Content.ReadFromJsonAsync<Areas>();
            return area;
        }
    }
}
