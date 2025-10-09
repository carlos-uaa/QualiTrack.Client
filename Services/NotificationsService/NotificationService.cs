using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs.NotificationsDtos;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Routing;
using MudBlazor;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DigitalPIR.Client.Services.NotificationsService
{
    public class NotificationService : INotificationService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly ISnackbar snackbar;

        public NotificationService(HttpClient http, ISnackbar snackbar)
        {
            _http = http;
            this.snackbar = snackbar;
            snackbar.Configuration.PositionClass = Defaults.Classes.Position.TopRight;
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
            return response.IsSuccessStatusCode ? 1 : (int)response.StatusCode;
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

            return response.IsSuccessStatusCode ? 1 : ((int)response.StatusCode);
        }

        public async Task<bool> DeleteNotification(int NotificationID)
        {
            var response = await _http.DeleteAsync($"Notifications/{NotificationID}");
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

        public async Task<List<Notification>> GetNotification(int id, int page)
        {
            return await _http.GetFromJsonAsync<List<Notification>>($"Notifications/{id}?page={page}");
        }

        public async Task<int> GetTotal(int id)
        {
            return await _http.GetFromJsonAsync<int>($"Notifications/total/{id}");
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

        public async Task CheckLimitDates()
        {
            HttpResponseMessage response = new HttpResponseMessage();
            try
            {
                response = await _http.GetAsync($"Notifications/LimitsPIR");
                if (response == null)
                {
                    snackbar.Add("Error checking Limit Dates, no response received", Severity.Error);
                    return;
                }

                // Verifica si la respuesta es un error 500
                if (response.StatusCode == HttpStatusCode.InternalServerError)
                {
                    snackbar.Add("Error checking Limit Dates, no server connection", Severity.Error);
                    return;
                }

                // Manejo específico para el estado 204
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    // No hay nada que hacer en caso de 204
                    snackbar.Add("No content available", Severity.Info);
                    return;
                }

                var content = await response.Content.ReadAsStringAsync();
                NotifOverdueDto responseObject = null;

                // Deserializar solo si hay contenido
                if (!string.IsNullOrEmpty(content))
                {
                    responseObject = JsonSerializer.Deserialize<NotifOverdueDto>(content);
                }

                switch ((int)response.StatusCode)
                {
                    case 210:
                        break;
                    case 200:
                        snackbar.Add("Overdue PIR's notified", Severity.Success);
                        break;
                    case 206:
                        snackbar.Add(new MarkupString("<h3>Overdue PIR's email errors</h3><br><h5>Some emails have not been sent</h5>"), Severity.Warning);
                        break;
                    default:
                        snackbar.Add(new MarkupString("<h3>Overdue PIR's where not notified</h3><br><h5>check console for errors</h5>"), Severity.Error);
                        Console.WriteLine(responseObject?.message);
                        break;
                }
                return;
            }
            catch (HttpRequestException httpRequestEx)
            {
                Console.WriteLine(httpRequestEx.ToString());
                snackbar.Add("HTTP request error when checking Limit Dates", Severity.Error);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Response: " + response);
                Console.WriteLine(ex.ToString());
                snackbar.Add("Unexpected error when checking Limit Dates", Severity.Error);
            }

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

        public async Task<bool> GetExistRejectNotification(int pirID)
        {
            var response = await _http.GetAsync($"Notifications/GetExistRejectNotification/{pirID}");
            bool valueResponse = await response.Content.ReadFromJsonAsync<bool>();
            return valueResponse;
        }

        public async Task<bool> DeleteSpecificNotifications(string type, int pirID)
        {
            try
            {
                var response = await _http.PutAsync($"Notifications/DeleteSpecificNotifications?type={Uri.EscapeDataString(type)}&relation={pirID}", null);

                if (response.IsSuccessStatusCode)
                {
                    snackbar.Add("Notifications deleted successfully!", Severity.Success);
                    return true;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    snackbar.Add($"Bad Request: {error}", Severity.Error);
                    return false;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    snackbar.Add($"Not Found: {error}", Severity.Warning);
                    return false;
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    snackbar.Add($"Error: {response.StatusCode}, Message: {error}", Severity.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                snackbar.Add($"Exception: {ex.Message}", Severity.Error);
                return false;
            }
        }


        public async Task<bool> CreateNotificationEmailToSupplierGroup(int SupplierID, Notification notification)
        {

            var parameters = new
            {
                SupplierID = SupplierID,
                notification = new { 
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

            try
            {
                var json = JsonSerializer.Serialize(parameters);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _http.PostAsync("Notifications/EmailToSupplierGroup", content);
                if (response.IsSuccessStatusCode)
                {
                    bool result = await response.Content.ReadFromJsonAsync<bool>();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return true;
            }
        }
    }
}
