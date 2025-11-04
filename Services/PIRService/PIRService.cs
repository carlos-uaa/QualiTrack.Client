using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.JSInterop;
using MudBlazor;
using MudBlazor.Charts;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DigitalPIR.Client.Services.PIRService
{
    public class PIRService : IPIRService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;
        private readonly ISnackbar _snackbar;

        public PIRService(HttpClient http, IJSRuntime jSRuntime, ISnackbar snackbar)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _js = jSRuntime;
            _snackbar = snackbar;
        }
        public async Task<PIRCreatedDTO> CreatePIR(MultipartFormDataContent request)
        {
            var response = await _http.PostAsync("PIRs", request);
            if (response.IsSuccessStatusCode)
            {
                var pir = await response.Content.ReadFromJsonAsync<PIRCreatedDTO>(_options);
                return pir;
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> CreateActionHistory(PIR_ActionHistory request)
        {
            var parameters = new
            {
                HistoryID = 0,
                PirID = request.Pir.PIRID,
                EditedByID = request.EditedBy.UserID,
                Type = request.Type,
                ActionType = request.ActionType,
                Message = request.Message,
                Date = request.Date
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("PIRs/ActionHistory", content);
            return response.IsSuccessStatusCode;

        }

        public async Task<int> GetTimeStatus(int pirId)
        {
            return await _http.GetFromJsonAsync<int>($"PIRs/TimingStatus");
        }

        public async Task<bool> LogicDeletePIR(PIR pir)
        {
            var response = await _http.DeleteAsync($"PIRs/{pir.PIRID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RestorePIR(PIR pir)
        {
            var response = await _http.DeleteAsync($"PIRs/Restore/{pir.PIRID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeletePIR(PIR pir)
        {
            var response = await _http.DeleteAsync($"PIRs/Remove/{pir.PIRID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAzureFilesReferences(int pirId, List<string> azureFiles)
        {
            var parameters = new
            {
                pirId = pirId,
                azureFiles = azureFiles
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PutAsync("PIRs/UpdateAzureFilesReferences", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<PIR> GetPIRById(int pirId)
        {
            var response = await _http.GetAsync($"PIRs/{pirId}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var pir = JsonSerializer.Deserialize<PIR>(content, _options);
                return pir;
            }
            await _js.InvokeVoidAsync("alert", $"Error : {response.Content.ReadAsStringAsync().Result}");
            return null;
        }

        public async Task<PIR> GetPIRByControlNumber(string cNumber)
        {
            var response = await _http.GetAsync($"PIRs/ControlNumber/{cNumber}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var pir = JsonSerializer.Deserialize<PIR>(content, _options);
                return pir;
            }
            await _js.InvokeVoidAsync("alert", $"Error : {response.Content.ReadAsStringAsync().Result}");
            return null;
        }

        public async Task<bool> MakeRelation(int tID, int pID)
        {
            var parameters = new
            {
                TicketID = tID,
                PirID = pID
            };

            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/RelatePIR", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<PirPaginationDto> GetPIRs(int page, int size, int StsFilter, int? sortOrder, string? sortLabel, int? FollowSts = null, string? filter = null, DateTime? start = null, DateTime? end = null)
        {
            string? initialdDate = null;
            if (start.HasValue)
                initialdDate = start.Value.ToString("MM/dd/yyyy");

            string? enddDate = null;
            if(end.HasValue)
                enddDate = end.Value.ToString("MM/dd/yyyy");

            return await _http.GetFromJsonAsync<PirPaginationDto>($"PIRs?page={page}&&entries={size}&&StsFilter={StsFilter}&&sortO={sortOrder}&&sortL={sortLabel}&&FollowSts={FollowSts}&&filter={filter}&&start={initialdDate}&&end={enddDate}");
        }

        public async Task<List<string>> GetPIRsToRelate(int cpId, string? filter = null, bool includeTicket = false)
        {
            return await _http.GetFromJsonAsync<List<string>>($"PIRs/ControlNumbers/{cpId}?filter={filter}&&includeTicket={includeTicket}");
        }

        public async Task<PirPaginationDto> GetPIRsByUser(int id, int page, int size, int StsFilter, int? sortOrder, string? sortLabel, int? FollowSts = null, string? filter = null, DateTime? start = null, DateTime? end = null)
        {
            string? initialdDate = null;
            if (start.HasValue)
                initialdDate = start.Value.ToString("MM/dd/yyyy");

            string? enddDate = null;
            if (end.HasValue)
                enddDate = end.Value.ToString("MM/dd/yyyy");

            return await _http.GetFromJsonAsync<PirPaginationDto>($"PIRs/ToUser/{id}?page={page}&&entries={size}&&StsFilter={StsFilter}&&sortO={sortOrder}&&sortL={sortLabel}&&FollowSts={FollowSts}&&filter={filter}&&start={initialdDate}&&end={enddDate}");
        }

        public async Task<PirPaginationDto> GetInactivePIRs(int page, int size, int StsFilter, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null)
        {
            string? initialdDate = null;
            if (start.HasValue)
                initialdDate = start.Value.ToString("MM/dd/yyyy");

            string? enddDate = null;
            if (end.HasValue)
                enddDate = end.Value.ToString("MM/dd/yyyy");

            return await _http.GetFromJsonAsync<PirPaginationDto>($"PIRs/Inactives?page={page}&&entries={size}&&StsFilter={StsFilter}&&sortO={sortOrder}&&sortL={sortLabel}&&filter={filter}&&start={initialdDate}&&end={enddDate}");
        }

        public async Task<string> GetQR(int pirId)
        {
            var response = await _http.GetAsync($"PIRs/QR/{pirId}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return content;
            }
            await _js.InvokeVoidAsync("alert", $"Error : {response.Content.ReadAsStringAsync().Result}");
            return null;
        }

        public async Task<List<PIR_ActionHistory>> GetHistory(int id)
        {
            return await _http.GetFromJsonAsync<List<PIR_ActionHistory>>($"PIRs/PIR_History/{id}");
        }

        public async Task<List<PIR_ActionHistory>> GetSuppliersPIR_History(int id)
        {
            return await _http.GetFromJsonAsync<List<PIR_ActionHistory>>($"PIRs/PIR_HistoryForSuppliers/{id}");
        }

        public async Task<bool> UpdatePIR(MultipartFormDataContent request)
        {
            var response = await _http.PutAsync("PIRs", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateStatus(int id, int status, string? ctrl)
        {
            //var content = new MultipartFormDataContent();
            //content.Add(content: new StringContent(id.ToString(), Encoding.UTF8, "application/json"), name: "PIRID");
            //content.Add(content: new StringContent(status.ToString(), Encoding.UTF8, "application/json"), name: "state");
            var content = new StringContent($"{{\"PIRID\":{id},\"state\":{status},\"CtrlNmbr\":\"{ctrl}\"}}", Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateScrapType(int id, int scrap, int userID)
        {
            var content = new StringContent($"{{\"PIRID\":{id},\"Scrap\":{scrap},\"UserID\":\"{userID}\"}}", Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/UpdateScrapType", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateFollowStatus(int id, int status, int UserID, int actualStatus, int closeType = 0)
        {
            var parameters = new
            {
                PIRID = id,
                state = status,
                UserID = UserID,
                actualStatus = actualStatus,
                closeType = closeType
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/FollowUpStatus", content);

            if (response.IsSuccessStatusCode)
            {
                return response.IsSuccessStatusCode;
            }
            else
            {
                var errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                string currentStatus = "";

                switch (errorResponse.CurrentStatus)
                {
                    case 0:
                        currentStatus = "Created"; break;
                    case 1:
                        currentStatus = "MC Analysis"; break;
                    case 2:
                        currentStatus = "Creation of Documentation"; break;
                    case 3:
                        currentStatus = "Sent to Supplier"; break;
                    case 4:
                        currentStatus = "Ready to send parts"; break;
                    case 5:
                        currentStatus = "Parts Sent"; break;
                    case 6:
                        currentStatus = "Completed"; break;
                    case 7:
                        currentStatus = "In COMPAS revision"; break;
                    case 8:
                        currentStatus = "Returned"; break;
                    case 9:
                        currentStatus = "Rejected"; break;
                    case 10:
                        currentStatus = "Documentation Review"; break;
                    case 11:
                        currentStatus = "Closed"; break;
                }

                _snackbar.Add($"Error: {errorResponse.Message}, Current state: {currentStatus}", Severity.Warning);
                return false;
            }
        }

        public async Task<bool> RemoveEvidence(int pirId, int fileUploadId)
        {
            var response = await _http.PostAsJsonAsync($"PIRs/{pirId}/evidence/remove", fileUploadId);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return true;
            }

            return false;
        }

        public async Task<bool> RemoveDocumentation(int pirId, int fileUploadId)
        {
            var response = await _http.PostAsJsonAsync($"PIRs/{pirId}/documentation/remove", fileUploadId);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return true;
            }

            return false;
        }

        public async Task<bool> RemoveSupplierDocumentation(int pirId, int fileUploadId, int type)
        {
            var response = await _http.PostAsJsonAsync($"PIRs/{pirId}/supplierdocumentation/remove/{type}", fileUploadId);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return true;
            }

            return false;
        }

        public async Task<bool> UpdateLimitDay(int id, int addDays)
        {
            var content = new StringContent($"{{\"PIRID\":{id},\"addDays\":{addDays}}}", Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/LimitDate", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateIfNotified(int id, bool state)
        {
            var parameters = new
            {
                PIRID = id,
                state = state
            };

            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/LimitDate/Notified", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Update3rdLevelEscalation(int id, bool state, int uid)
        {
            var parameters = new
            {
                PIRID = id,
                state = state,
                UserID = uid
            };

            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/3rdLevelEscalation", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ChangeStaff(int pirID, int staffID, int authorID)
        {
            var parameters = new
            {
                pirid = pirID,
                userID = staffID,
                author = authorID
            };

            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/ChangeStaff", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ChangeSupplierStaff(int pirID, int staffID, int authorID)
        {
            var parameters = new
            {
                pirid = pirID,
                userID = staffID,
                author = authorID
            };

            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/ChangeSupplierStaff", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<PIR> Get8Ds(int id)
        {
            var response = await _http.GetAsync($"PIRs/8D/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var pir = JsonSerializer.Deserialize<PIR>(content, _options);
                return pir;
            }
            await _js.InvokeVoidAsync("alert", $"Error : {response.Content.ReadAsStringAsync().Result}");
            return null;
        }

        public async Task<bool> Upload8Ds(MultipartFormDataContent request)
        {
            var response = await _http.PostAsync($"Files/Upload8D", request);
            if (response.IsSuccessStatusCode)
            {
                //var content = await response.Content.ReadAsStringAsync();

                //var pir = JsonSerializer.Deserialize<PIR>(content, _options);
                return true;
            }
            await _js.InvokeVoidAsync("alert", $"Error : {response.Content.ReadAsStringAsync().Result}");
            return false;
        }

        public async Task<bool> UpdatePartsReturn(int id, int returnState)
        {
            var parameters = new
            {
                PIRID = id,
                state = returnState
            };

            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/PartsReturn", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddShippingInfo(OverseasSupplierInformation request, int pirID)
        {
            var parameters = new
            {
                PIRID = pirID,
                SupplierName = request.SupplierName,
                TaxID = request.TaxID,
                Adress = request.Adress,
                FedexAccount = request.FedexAccount,
                NameOfResponsible = request.NameOfResponsible,
                Email = request.Email,
                Phone = request.Phone,
                PackInstructions = request.PackInstructions
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/ShippingInfo", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddTransportInfo(Transport request, int pirID)
        {
            var parameters = new
            {
                PIRID = pirID,
                TransportNumber = request.TransportNumber,
                TransportistName = request.TransportistName,
                ContainerNumber = request.ContainerNumber,
                TransportistLine = request.TransportistLine,
                AdditionalComments = request.AdditionalComments
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("PIRs/TransportInfo", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> GetPIRPDF(int pirId, int flag)
        {
            HttpResponseMessage response = null;

            if (flag == 1)
            {
                response = await _http.GetAsync($"PIRs/PDFGeneratorMercedes/{pirId}");
            }
            else if (flag == 2)
            {
                response = await _http.GetAsync($"PIRs/PDFGeneratorInfiniti/{pirId}");
            }

            if (response.IsSuccessStatusCode)
            {
                string fileName = "";

                // Leer los bytes del PDF desde la respuesta
                var pdfBytes = await response.Content.ReadAsByteArrayAsync();

                PIR pir = await GetPIRById(pirId);
                if (pir != null)
                {
                    fileName = $"{pir.ControlNumber}{DateTime.Now.ToString("dd/MM/yyy-HH:mm")}";
                }
                else
                {
                    fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "downloaded-file.pdf";
                }

                // Convertir los bytes a Base64 para enviarlo al navegador
                var base64String = Convert.ToBase64String(pdfBytes);

                // Llamar a JavaScript para descargar el archivo en el navegador
                await _js.InvokeVoidAsync("downloadFilePDF", fileName, base64String);

                return true;
            }

            return false;
        }

        public async Task<bool> GetQRLabel(int pirId)
        {
            HttpResponseMessage response = null;

            response = await _http.GetAsync($"PIRs/GetQRLabel/{pirId}");

            if (response.IsSuccessStatusCode)
            {
                string fileName = "";

                // Leer los bytes del PDF desde la respuesta
                var pdfBytes = await response.Content.ReadAsByteArrayAsync();

                PIR pir = await GetPIRById(pirId);
                if (pir != null)
                {
                    fileName = $"QRLabel{pir.ControlNumber}{DateTime.Now.ToString("dd/MM/yyy-HH:mm")}";
                }
                else
                {
                    fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "downloaded-file.pdf";
                }

                // Convertir los bytes a Base64 para enviarlo al navegador
                var base64String = Convert.ToBase64String(pdfBytes);

                // Llamar a JavaScript para descargar el archivo en el navegador
                await _js.InvokeVoidAsync("downloadFilePDF", fileName, base64String);

                return true;
            }

            return false;
        }

        public async Task<LocalizationInformation> GetLocalizationInformation(int pirID)
        {
            var response = await _http.GetAsync($"PIRs/LocalizationInformation/{pirID}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (content == "")
                    return null;
                var info = JsonSerializer.Deserialize<LocalizationInformation>(content, _options);
                return info;
            }

            return null;
        }

        public async Task<bool> CreateLocalizationInformation(LocalizationInformation info)
        {
            var parameters = new
            {
                ID = 0,
                PIRID = info.PIRID,
                Floor = info.Floor,
                Shelf = info.Shelf,
                Level = info.Level,
                Box = info.Box,
                TRP = info.TRP
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("PIRs/CreateLocalizationInformation", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateLocalizationInformation(LocalizationInformation info)
        {
            var parameters = new
            {
                ID = info.ID,
                PIRID = info.PIRID,
                Floor = info.Floor,
                Shelf = info.Shelf,
                Level = info.Level,
                Box = info.Box,
                TRP = info.TRP
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PutAsync("PIRs/UpdateLocalizationInformation", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteLocalizationInfo(int pirID)
        {
            var response = await _http.DeleteAsync($"PIRs/DeleteLocalizationInfo/{pirID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SetLocalizationType(int pirID, int type)
        {
            var response = await _http.PatchAsync($"PIRs/SetLocalizationType?PIRID={pirID}&locType={type}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<RevisionDates>> GetRevisionDates()
        {
            return await _http.GetFromJsonAsync<List<RevisionDates>>("PIRs/GetRevisionDates");
        }

        public async Task<RevisionDates> GetRevisionDateByCompanyID(int companyID)
        {
            var response = await _http.GetAsync($"PIRs/GetRevisionDateByCompanyID/{companyID}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var dates = JsonSerializer.Deserialize<RevisionDates>(content, _options);
                return dates;
            }
            return null;
        }

        public async Task<bool> CreateRevisionDate(RevisionDates revisionDate)
        {
            var parameters = new
            {
                RevisionDateID = 0,
                RevisionNumber = revisionDate.RevisionNumber,
                LastRevision = revisionDate.LastRevision,
                NextRevision = revisionDate.NextRevision,
                CompanyID = revisionDate.CompanyID
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync($"PIRs/CreateRevisionDate", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateRevisionDate(RevisionDates revisionDate)
        {
            var parameters = new
            {
                RevisionDateID = revisionDate.RevisionDateID,
                RevisionNumber = revisionDate.RevisionNumber,
                LastRevision = revisionDate.LastRevision,
                NextRevision = revisionDate.NextRevision,
                CompanyID = revisionDate.CompanyID
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PutAsync($"PIRs/UpdateRevisionDate", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddPIRDocumentationComments(string comment, int pirID)
        {
            try
            {
                var response = await _http.PatchAsync($"PIRs/AddPIRDocumentationComments?PIRID={pirID}&comment={Uri.EscapeDataString(comment)}", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding comments: {ex.Message}");
                return false;
            }
        }

         public async Task<bool> AddTransportistComments(string comment, int pirID)
        {
            try
            {
                var response = await _http.PatchAsync($"PIRs/AddPIRTransportistPartsSendComments?PIRID={pirID}&comment={Uri.EscapeDataString(comment)}", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding comments: {ex.Message}");
                return false;
            }
        }

    }

    public class ErrorResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int CurrentStatus { get; set; }
    }
}
