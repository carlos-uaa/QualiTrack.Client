using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DataModels;
using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.FaultyPartsService
{
    public class FaultyPartsService : IFaultyPartsService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;

        public FaultyPartsService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<FaultyPart> CreateFaultyPart(FaultyPart request)
        {
            var response = await _http.PostAsJsonAsync("FaultyParts", new
            {
                FaultyPartId = 0,
                PartID = request.Part.PartID,
                Quantity = request.Quantity,
                AreaDetected = request.AreaDetected,
                NotifyPQA = request.NotifyPQA
            }) ;
            var opt = await response.Content.ReadFromJsonAsync<FaultyPart>();
            return opt;
        }

        public async Task<bool> DeleteFaultyPart(FaultyPart faultyPart)
        {
            var response = await _http.DeleteAsync($"FaultyParts/{faultyPart.FaultyPartId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<FaultyPart>> GetFaultyPart()
        {
            return await _http.GetFromJsonAsync<List<FaultyPart>>("FaultyParts");
        }

        public async Task<FaultyPart> GetFaultyPartById(int id)
        {
            var response = await _http.GetAsync($"FaultyParts/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var fPart = JsonSerializer.Deserialize<FaultyPart>(content, _options);
                return fPart;
            }
            await _js.InvokeVoidAsync("alert", $"Error : {response.Content.ReadAsStringAsync().Result}");
            return null;
        }

        public async Task<bool> RemoveEvidence(int fPartId, int fileUploadId)
        {
            var response = await _http.PostAsJsonAsync($"FaultyParts/{fPartId}/evidence/remove", fileUploadId);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return true;
            }

            return false;
        }

        public async Task<FileUpload> UploadEvidences(MultipartFormDataContent? contentfiles, int fPartId)
        {
            try
            {
                var response = await _http.PostAsync($"FaultyParts/UploadEvidences?fPartId={fPartId}", contentfiles);

                if (response.IsSuccessStatusCode)
                {

                    var result = await response.Content.ReadFromJsonAsync<FileUpload>();
                    return result;

                }
                else
                {
                    await _js.InvokeVoidAsync("alert", $"Error Upload Data error: {response.Content.ReadAsStringAsync().Result}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al hacer la solicitud: {ex.Message}");
            }
            catch (TaskCanceledException ex)
            {
                Console.WriteLine($"La solicitud ha sido cancelada: {ex.Message}");
            }

            return null;
        }

        public async Task DownloadFileEvidence(int idfile, string filename)
        {
            var response = await _http.GetAsync($"FaultyParts/Evidence/{idfile}");

            if (!response.IsSuccessStatusCode)
            {
                await _js.InvokeVoidAsync("alert", "Error File Download");
            }
            else
            {
                var fileStream = response.Content.ReadAsStreamAsync();
                using var streamRef = new DotNetStreamReference(stream: await fileStream);
                await _js.InvokeVoidAsync("downloadFileFromStream", $"{filename}", streamRef);
            }
        }

        public async Task<FaultyPart> UpdateFaultyPart(FaultyPart request)
        {
            var response = await _http.PutAsJsonAsync("FaultyParts", new
            {
                FaultyPartId = request.FaultyPartId,
                PartID = request.Part.PartID,
                Quantity = request.Quantity,
                AreaDetected = request.AreaDetected,
                NotifyPQA = request.NotifyPQA
            });
            var opt = await response.Content.ReadFromJsonAsync<FaultyPart>();
            return opt;
        }
    }
}
