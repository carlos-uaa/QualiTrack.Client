using DigitalPIR.Client.Data_Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.LocationsService
{
    public class LocationService : ILocationsService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public LocationService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }
        public async Task<Locations> CreateLocation(Locations location)
        {
            var response = await _http.PostAsJsonAsync("Locations", location);
            location = await response.Content.ReadFromJsonAsync<Locations>();
            return location;
        }

        public async Task<bool> DeleteLocation(Locations location)
        {
            var response = await _http.DeleteAsync($"Locations/{location.LocationID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<Locations> GetLocationById(int lcoationId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Locations>> GetLocations()
        {
            return await _http.GetFromJsonAsync<List<Locations>>("Locations");
        }

        public async Task<Locations> UpdateLocation(Locations location)
        {
            var response = await _http.PutAsJsonAsync("Locations", location);
            location = await response.Content.ReadFromJsonAsync<Locations>();
            return location;
        }
    }
}
