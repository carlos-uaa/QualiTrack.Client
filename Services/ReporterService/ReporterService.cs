using DigitalPIR.Client.DTOs.ReporterDTOs;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.ReporterService
{
    public class ReporterService : IReporterService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public ReporterService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<List<GeneralPIRsDto>> GetGeneralPIRs()
        {
            return await _http.GetFromJsonAsync<List<GeneralPIRsDto>>("/Reporter/GetGeneralPIRs");
        }

        public async Task<List<GeneralPIRsDto>> GetUserPIRs(int UserID)
        {
            return await _http.GetFromJsonAsync<List<GeneralPIRsDto>>($"/Reporter/GetUserPIRs/{UserID}");
        }
    }
}
