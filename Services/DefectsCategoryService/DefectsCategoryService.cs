using DigitalPIR.Client.DataModels;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.DefectsCategoryService
{
    public class DefectsCategoryService: IDefectsCategoryService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public DefectsCategoryService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true } ;
        }

        public async Task<DefectsCategory> CreateDefect(DefectsCategory defect)
        {
            var response = await _http.PostAsJsonAsync("Defects", defect);
            defect = await response.Content.ReadFromJsonAsync<DefectsCategory>();
            return defect;
        }

        public async Task<bool> DeleteDefect(DefectsCategory defect)
        {
            var response = await _http.DeleteAsync($"Defects/{defect.DefectID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<DefectsCategory>> GetDefects()
        {
            return await _http.GetFromJsonAsync<List<DefectsCategory>>("Defects");
        }

        public async Task<DefectsCategory> GetDefectsByDescription(string description)
        {
            return await _http.GetFromJsonAsync<DefectsCategory>($"Defects/ByDescription/{description}");
        }

        public async Task<List<DefectsCategory>> GetDefectsByCode(string query)
        {
            var response = await _http.GetAsync($"Defects/CodeSearch?query={query}");

            if (response.IsSuccessStatusCode)
            {
                var defects = await response.Content.ReadFromJsonAsync<List<DefectsCategory>>();
                return defects ?? new List<DefectsCategory>();
            }

            throw new ApplicationException($"Error fetching defects: {response.ReasonPhrase}");
        }

        public Task<DefectsCategory> GetDefectsById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<DefectsCategory> UpdateDefect(DefectsCategory defect)
        {
            var response = await _http.PutAsJsonAsync("Defects", defect);
            defect = await response.Content.ReadFromJsonAsync<DefectsCategory>();
            return defect;
        }
    }
}
