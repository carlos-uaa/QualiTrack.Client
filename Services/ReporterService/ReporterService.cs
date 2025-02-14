using DigitalPIR.Client.DTOs.ReporterDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.ReporterService
{
    public class ReporterService : IReporterService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;

        public ReporterService(HttpClient http, IJSRuntime jSRuntime)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _js = jSRuntime;
        }

        public async Task<List<GeneralPIRsDto>> GetGeneralPIRs()
        {
            return await _http.GetFromJsonAsync<List<GeneralPIRsDto>>("/Reporter/GetGeneralPIRs");
        }

        public async Task<List<GeneralPIRsDto>> GetUserPIRs(int UserID)
        {
            return await _http.GetFromJsonAsync<List<GeneralPIRsDto>>($"/Reporter/GetUserPIRs/{UserID}");
        }
        
        public async Task<List<GeneralPIRsDto>> GetCompanyPIRs(int CompanyID)
        {
            return await _http.GetFromJsonAsync<List<GeneralPIRsDto>>($"/Reporter/GetCompanyPIRs/{CompanyID}");
        }
        
        public async Task<List<GeneralPIRsDto>> GetSupplierPIRs(int SupplierID)
        {
            return await _http.GetFromJsonAsync<List<GeneralPIRsDto>>($"/Reporter/GetSupplierPIRs/{SupplierID}");
        }

        public async Task<List<GeneralPIRsDto>> GetModelPIRs(int ModelID)
        {
            return await _http.GetFromJsonAsync<List<GeneralPIRsDto>>($"/Reporter/GetModelPIRs/{ModelID}");
        }

        public async Task<List<PIR>> GetAllPIRs()
        {
            return await _http.GetFromJsonAsync<List<PIR>>("/Reporter/GetAllPIRs");
        }

        public async Task<bool> GetExcelReport(string request)
        {
            var requestData = new
            {
                jsonData = request
            };
            var response = await _http.PostAsJsonAsync("/Reporter/GetExcelReport", request);
            if (response.IsSuccessStatusCode)
            {
                // Leer los bytes del archivo desde la respuesta
                var excelBytes = await response.Content.ReadAsByteArrayAsync();

                // Generar un nombre de archivo dinámico
                string fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ??
                          $"Usage_Details_Log.xlsx";

                // Convertir los bytes a Base64 para enviarlo al navegador
                var base64String = Convert.ToBase64String(excelBytes);

                // Llamar a JavaScript para descargar el archivo en el navegador
                await _js.InvokeVoidAsync("downloadFile", base64String,
                                  "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                  fileName);

                return true;
            }

            return false;
        }

        public async Task<bool> GetExcelReportTest(List<int> request)
        {
            var requestData = new
            {
                jsonData = request
            };
            var response = await _http.PostAsJsonAsync("/Reporter/GetExcelReportTest", request);
            if (response.IsSuccessStatusCode)
            {
                // Leer los bytes del archivo desde la respuesta
                var excelBytes = await response.Content.ReadAsByteArrayAsync();

                // Generar un nombre de archivo dinámico
                string fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ??
                          $"Usage_Details_Log.xlsx";

                // Convertir los bytes a Base64 para enviarlo al navegador
                var base64String = Convert.ToBase64String(excelBytes);

                // Llamar a JavaScript para descargar el archivo en el navegador
                await _js.InvokeVoidAsync("downloadFile", base64String,
                                  "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                  fileName);

                return true;
            }

            return false;
        }
    }
}
