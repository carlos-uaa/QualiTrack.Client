using DigitalPIR.Client.Data_Models.PIR_Models;
using DigitalPIR.Client.DataModels;
using System.Net.Http.Json;
using System.Text.Json;
using static MudBlazor.CategoryTypes;

namespace DigitalPIR.Client.Services.AlertTimeLimitsService
{
    public class AlertTimeLimitService : IAlertTimeLimitService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public AlertTimeLimitService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }
        public async Task<AlertTimeLimits> CreateAlertLimitTime(AlertTimeLimits alert)
        {
            var response = await _http.PostAsJsonAsync("AlertTimeLimit", alert);
            alert = await response.Content.ReadFromJsonAsync<AlertTimeLimits>();
            return alert;
        }

        public async Task<bool> DeleteAlertLimitTime(AlertTimeLimits alert)
        {
            var response = await _http.DeleteAsync($"AlertTimeLimit/{alert.AlertTimeID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<AlertTimeLimits> GetAlertLimitTimeById(int alertId)
        {
            return await _http.GetFromJsonAsync<AlertTimeLimits>($"AlertTimeLimit/{alertId}");
        }

        public async Task<List<AlertTimeLimits>> GetAlertLimitTimes()
        {
            return await _http.GetFromJsonAsync<List<AlertTimeLimits>>("AlertTimeLimit");
        }

        public async Task<AlertTimeLimits> UpdateAlertLimitTime(AlertTimeLimits alert)
        {
            var content = new
            {
                AlertTimeID = alert.AlertTimeID,
                OnTime = alert.OnTime,
                Overdue = alert.Overdue
            };

            var response = await _http.PutAsJsonAsync("AlertTimeLimit", content);
            alert = await response.Content.ReadFromJsonAsync<AlertTimeLimits>();
            return alert;
        }
    }
}
