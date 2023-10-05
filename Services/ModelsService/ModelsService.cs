using DigitalPIR.Client.DataModels;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.ModelsService
{
    public class ModelsService : IModelsService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public ModelsService(HttpClient http)
        {
            _http= http;
            _options= new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<VehicleModel> CreateModel(VehicleModel model)
        {
            var response = await _http.PostAsJsonAsync("Models", model);
            model = await response.Content.ReadFromJsonAsync<VehicleModel>();
            return model;
        }

        public async Task<bool> DeleteModel(VehicleModel model)
        {
            var response = await _http.DeleteAsync($"Models/{model.ModelID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<VehicleModel>> GetModel()
        {
            return await _http.GetFromJsonAsync<List<VehicleModel>>("Models");
        }

        public async Task<VehicleModel> GetModeleById(int id)
        {
            return await _http.GetFromJsonAsync<VehicleModel>($"Models/{id}");
        }

        public async Task<VehicleModel?> UpdateModel(VehicleModel model)
        {
            //var obj = new VehicleModel({
            //    ModelID = model.ModelID,
            //    Code = model.Code,
            //    Description = model.Description,
            //    IsActive = model.IsActive,
            //    Company = model.Company
            //});
            var response = await _http.PutAsJsonAsync("Models", model);
            model = await response.Content.ReadFromJsonAsync<VehicleModel>();
            return model;
        }
    }
}
