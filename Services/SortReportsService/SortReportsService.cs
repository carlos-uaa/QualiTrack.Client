using DigitalPIR.Client.Data_Models;
using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using DigitalPIR.Client.DTOs.SortReportsDtos;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DigitalPIR.Client.Services.SortReportsService
{
    public class SortReportsService : ISortReportsService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;

        public SortReportsService(HttpClient http, IJSRuntime js)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _js = js;
        }
        public async Task<int> CreateSortReport(SortReport sortReport)
        {
            int ticketID = 0;
            int pirID = 0;

            if(sortReport.PIR != null)
            {
                pirID = sortReport.PIR.PIRID;
            }
            if(sortReport.NGTicket != null)
            {
                ticketID = sortReport.NGTicket.TicketID;
            }

            var parameters = new
            {
                ReportID = 0,
                PQAStaffID = sortReport.PQAStaff.UserID,
                Date = sortReport.Date,
                SupplierID = sortReport.Supplier.SupplierID,
                ControlNumber = sortReport.ControlNumber,
                SortingMotive = sortReport.SortingMotive,
                GroupID = sortReport.Group.GroupID,
                SupplierStaffName = sortReport.SupplierStaffName,
                SupplierStaffPhone = sortReport.SupplierStaffPhone,
                SortingCompany = sortReport.SortingCompany,
                InspectionReason = sortReport.InspectionReason,
                ReportEntries = sortReport.ReportEntries,
                PIRID = pirID,
                NGTicketID = ticketID
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync("SortingReports", content);
            if (response.IsSuccessStatusCode)
            {
                var resp = response.Content;
                var pir = Int32.Parse(resp.ReadAsStringAsync().Result);
                return pir;
            }
            else
            {
                return -1;
            }
        }

        public async Task<SortReport> GetSortReportByID(int id)
        {
            return await _http.GetFromJsonAsync<SortReport>($"SortingReports/{id}");
        }

        public async Task<SortReportPaginationDto> GetSortReports(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null)
        {
            return await _http.GetFromJsonAsync<SortReportPaginationDto>($"SortingReports?page={page}&&size={size}&&sortO={sortOrder}&&sortL={sortLabel}&&filter={filter}&&start={start}&&end={end}");
        }

        public async Task<bool> DeleteSortReport(int id)
        {
            var response = await _http.DeleteAsync($"SortingReports/Remove/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<int> EditSortReport(SortReport sortReport)
        {
            int ticketID = 0;
            int pirID = 0;

            if (sortReport.PIR != null)
            {
                pirID = sortReport.PIR.PIRID;
            }
            if (sortReport.NGTicket != null)
            {
                ticketID = sortReport.NGTicket.TicketID;
            }

            var parameters = new
            {
                ReportID = sortReport.ReporttID,
                PQAStaffID = sortReport.PQAStaff.UserID,
                Date = sortReport.Date,
                SupplierID = sortReport.Supplier.SupplierID,
                ControlNumber = sortReport.ControlNumber,
                SortingMotive = sortReport.SortingMotive,
                GroupID = sortReport.Group.GroupID,
                SupplierStaffName = sortReport.SupplierStaffName,
                SupplierStaffPhone = sortReport.SupplierStaffPhone,
                SortingCompany = sortReport.SortingCompany,
                InspectionReason = sortReport.InspectionReason,
                ReportEntries = sortReport.ReportEntries,
                PIRID = pirID,
                NGTicketID = ticketID
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PutAsync("SortingReports", content);
            if (response.IsSuccessStatusCode)
            {
                var resp = response.Content;
                var pir = Int32.Parse(resp.ReadAsStringAsync().Result);
                return pir;
            }
            else
            {
                return -1;
            }
        }

        public async Task<int> MakeRelation(int typo, int relationID, int reportID)
        {
            var parameters = new
            {
                typo = typo,
                relationID = relationID,
                reportID = reportID
            };
            var json = JsonSerializer.Serialize(parameters);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _http.PatchAsync("SortingReports/Relate", content);
            var resp = response.Content;
            var pir = Int32.Parse(resp.ReadAsStringAsync().Result);
            return pir;
        }

        public async Task<bool> LogicDeleteSortReport(int id)
        {
            var response = await _http.DeleteAsync($"SortingReports/LogicDelete/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
