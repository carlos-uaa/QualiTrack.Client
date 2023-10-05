using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Office2016.Excel;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DigitalPIR.Client.Services.NGTicketsService
{
    public class NGTicketService : INGTicketService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public NGTicketService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<TicketPaginationDto> GetAll(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null)
        {
            return await _http.GetFromJsonAsync<TicketPaginationDto>($"NGTickets/All?page={page}&&entries={size}&&sortO={sortOrder}&&sortL={sortLabel}&&filter={filter}&&start={start}&&end={end}");
        }

        public async Task<TicketPaginationDto> GetAllReady(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null)
        {
            return await _http.GetFromJsonAsync<TicketPaginationDto>($"NGTickets/AllReady?page={page}&&entries={size}&&sortO={sortOrder}&&sortL={sortLabel}&&filter={filter}&&start={start}&&end={end}");
        }

        public async Task<List<NgTktDto?>> GetTicketsToRelate(string modelCode, string? filter = null)
        {
            return await _http.GetFromJsonAsync<List<NgTktDto?>>($"NGTickets/TicketCNumber/{modelCode}?filter={filter}");
        }

        public async Task<NGTicket> GetSingle(int tid)
        {
            return await _http.GetFromJsonAsync<NGTicket>($"NGTickets/{tid}");
        }

        public async Task<TicketPaginationDto> GetTicketsByUsr(int uid, int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null)
        {
            return await _http.GetFromJsonAsync<TicketPaginationDto>($"NGTickets?uid={uid}&&page={page}&&entries={size}&&sortO={sortOrder}&&sortL={sortLabel}&&filter={filter}&&start={start}&&end={end}");
        }

        public async Task<bool> CreateTicket(MultipartFormDataContent content)
        {
            var response = await _http.PostAsync("NGTickets", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateTicket(MultipartFormDataContent content)
        {
            var response = await _http.PutAsync("NGTickets", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ChangeStatus(MultipartFormDataContent content)
        {
            var response = await _http.PatchAsync("NGTickets/Status", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTicket(int tid)
        {
            var response = await _http.DeleteAsync($"NGTickets/{tid}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemoveTicket(int tid)
        {
            var response = await _http.DeleteAsync($"NGTickets/Remove/{tid}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteFile(int tid, int fid)
        {
            using var content = new MultipartFormDataContent();

            content.Add(content: new StringContent(tid.ToString()), name: "tid");
            content.Add(content: new StringContent(fid.ToString()), name: "sfid");

            var response = await _http.PatchAsync($"NGTickets", content);
            return response.IsSuccessStatusCode;
        }
    }
}
