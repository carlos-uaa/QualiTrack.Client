using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Routing;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DigitalPIR.Client.Services.NotificationsService
{
    public class NotificationService : INotificationService
    {

        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public NotificationService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }
        public async Task<Notification> CreateNotification(Notification notification)
        {
            var response = await _http.PostAsJsonAsync("Notifications", new
            {
                NotificationID = 0,
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                StaffId = notification.StaffId,
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate,
                NotificationType = notification.NotificationType
            });
            notification = await response.Content.ReadFromJsonAsync<Notification>();
            return notification;
        }

        public async Task<Notification> CreateNotificationWMessage(Notification notification)
        {

            var parameters = new
            {
                NotificationID = 0,
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                StaffId = notification.StaffId,
                Message = notification.Message,
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate,
                NotificationType = notification.NotificationType
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("Notifications/WithMessage", content);
            notification = await response.Content.ReadFromJsonAsync<Notification>();
            return notification;
        }
        
        public async Task<bool> CreateMany(Notification notification, int? position = null, int? type = null)
        {

            var parameters = new
            {
                position = position,
                typeId = type,
                notification = new
                {
                    NotificationID = 0,
                    MadeBy = notification.MadeBy,
                    TargetRelation = notification.TargetRelation,
                    StaffId = notification.StaffId,
                    Message = notification.Message,
                    IsAccepted = notification.IsAccepted,
                    EntryDate = notification.EntryDate,
                    NotificationType = notification.NotificationType
                }
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("Notifications/Many", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteNotification(Notification notification)
        {
            var response = await _http.DeleteAsync($"Notifications/{notification.NotificationID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateRead(int id, int state)
        {
            var parameters = new 
            {
                 NotificationID = id,
                 state = state
            };

            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PatchAsync("Notifications", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<List<Notification>> GetNotification(int id)
        {
            return await _http.GetFromJsonAsync<List<Notification>>($"Notifications/{id}");
        }

        public Task<Notification> GetNotificationById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Notification> UpdateNotification(Notification notification)
        {
            var response = await _http.PutAsJsonAsync("Notifications", new
            {
                NotificationID = notification.NotificationID,
                MadeBy = notification.MadeBy,
                TargetRelation = notification.TargetRelation,
                StaffId = notification.StaffId,
                IsAccepted = notification.IsAccepted,
                EntryDate = notification.EntryDate,
                NotificationType = notification.NotificationType
            });
            notification = await response.Content.ReadFromJsonAsync<Notification>();
            return notification;
        }

        public async Task<int> CheckLimitDates()
        {
            return await _http.GetFromJsonAsync<int>($"Notifications/LimitsPIR");

        }
    }
}
