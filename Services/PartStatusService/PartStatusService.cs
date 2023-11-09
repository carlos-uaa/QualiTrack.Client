using DigitalPIR.Client.Data_Models;
using DigitalPIR.Client.DataModels;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.JSInterop;
using MudBlazor.Charts;
using System.Net.Http.Json;
using System.Text;

namespace DigitalPIR.Client.Services.PartStatusService
{
    public class PartStatusService : IPartStatusService
    {
        private readonly HttpClient _http;
        private readonly IJSRuntime _js;

        public PartStatusService(HttpClient http, IJSRuntime jSRuntime)
        {
            _http = http;
            _js = jSRuntime;
        }

        public async Task<List<PartStatus>?> getPirPartStatuses(int id)
        {
            return await _http.GetFromJsonAsync<List<PartStatus>>($"PartStatus/all/{id}");
        }

        public async Task<PartStatus> getSingle(int id)
        {
            var response = await _http.GetFromJsonAsync<PartStatus>($"PartStatus/{id}");
            if (response != null)
            {
                return response;
            }
            await _js.InvokeVoidAsync("alert", "Error : Failed to Fetch requested status");
            return null;
        }

        public async Task<PartStatus> getLatest(int id)
        {
            var response = await _http.GetFromJsonAsync<PartStatus>($"PartStatus/Latest/{id}");
            if (response != null)
            {
                return response;
            }
            await _js.InvokeVoidAsync("alert", "Error : Failed to Fetch requested status");
            return null;
        }

        public async Task<bool> Create(MultipartFormDataContent request)
        {
            var response = await _http.PostAsync("PartStatus", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SaveLocation(int id, string? context)
        {

            var response = await _http.GetAsync($"PartStatus/SaveLocation/{id}?text={context}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Update(MultipartFormDataContent request)
        {
            var response = await _http.PutAsync("PartStatus", request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> LogicDelete(int id)
        {
            var response = await _http.DeleteAsync($"PartStatus/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Delete(int id)
        {
            var response = await _http.DeleteAsync($"PartStatus/Remove/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteFile(int sid, int fid, string clnm)
        {
            using var content = new MultipartFormDataContent();

            content.Add(content: new StringContent(sid.ToString()), name: "sid");
            content.Add(content: new StringContent(fid.ToString()), name: "sfid");
            content.Add(content: new StringContent(clnm), name: "clnm");

            var response = await _http.PatchAsync($"PartStatus", content);
            return response.IsSuccessStatusCode;
        }
    }
}
