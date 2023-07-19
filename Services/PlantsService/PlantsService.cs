using DigitalPIR.Client.DataModels;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.PlantsService
{
    public class PlantsService : IPlantsService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public PlantsService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<Plants> CreatePlant(Plants plant)
        {
            var response = await _http.PostAsJsonAsync("Plants", plant);
            plant = await response.Content.ReadFromJsonAsync<Plants>();
            return plant;
        }

        public async Task<bool> DeletePlant(Plants plant)
        {
            var response = await _http.DeleteAsync($"Plants/{plant.PlantID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Plants>> GetPlants()
        {
            return await _http.GetFromJsonAsync<List<Plants>>("Plants");
        }

        public Task<Plants> GetPlantsById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Plants> UpdatePlant(Plants plant)
        {
            var response = await _http.PutAsJsonAsync("Plants", plant);
            plant = await response.Content.ReadFromJsonAsync<Plants>();
            return plant;
        }
    }
}
