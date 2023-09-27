using DigitalPIR.Client.DataModels;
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
        public async Task<int> CreateNotification(Notification notification)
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
            //notification = await response.Content.ReadFromJsonAsync<Notification>();
            return response.IsSuccessStatusCode?1:(int)response.StatusCode;
        }

        public async Task<Notification?> CreateNotificationWMessage(Notification notification)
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
            if (response.IsSuccessStatusCode)
            {
                notification = await response.Content.ReadFromJsonAsync<Notification>();
                return notification;
            }
            else
            {
                return null;
            }
        }
        
        public async Task<int> CreateMany(Notification notification, int? position = null, int? type = null)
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

            return response.IsSuccessStatusCode?1:((int)response.StatusCode);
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

        public async Task<int> ValidateMany(int? position = null, int? type = null)
        {
            var parameters = new
            {
                position = position,
                typeId = type
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("Notifications/ValidateMany", content);

            return response.IsSuccessStatusCode ? 1 : ((int)response.StatusCode);
        }

        public async Task<Tuple<bool, string?>> ValidateEmail(string? email, string user)
        {
            if (string.IsNullOrEmpty(email))
            {
                return new Tuple<bool, string?>(false, $"The User {user} does not have an email related to them");
            }
            var trimmedEmail = email.Trim();

            if (trimmedEmail.EndsWith("."))
            {
                return new Tuple<bool, string?>( false, $"The User {user} does not have a valid email" );
            }
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return new Tuple<bool, string?>(addr.Address == trimmedEmail, string.Empty);
            }
            catch
            {
                return new Tuple<bool, string?>(false, $"The User {user} does not have a valid email");
            }
        }
    }
}
