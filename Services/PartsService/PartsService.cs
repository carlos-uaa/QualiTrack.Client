using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.PartsService
{
    public class PartsService : IPartsService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public PartsService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<PartMaster> CreatePart(PartMaster part)
        {
            var response = await _http.PostAsJsonAsync("PartMaster", new
            {
                partID = 0,
                companyID = part.Company.CompanyID,
                partNumber = part.PartNumber,
                aditionalPartNumber = part.AditionalPartNumber,
                modelID = part.Model.ModelID,
                staffUserID = part.CompasStaff?.UserID,
                motherCompanyStaffUserID = part.MotherCompanyStaff?.UserID,
                SupplierStaffId = part.SupplierStaff?.UserID,
                partDescription = part.PartDescription,
                supplierInfoID = part.SupplierInfo.SupplierID,
                plantID = part.Plant.PlantID,
                shop = part.Shop
            });
            var opt = await response.Content.ReadFromJsonAsync<PartMaster>();
            return opt;
        }

        public async Task<bool> DeletePart(PartMaster part)
        {
            var response = await _http.DeleteAsync($"PartMaster/{part.PartID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<PartMaster> GetPartById(int partId)
        {
            return await _http.GetFromJsonAsync<PartMaster>($"PartMaster/{partId}");
        }
        
        public async Task<PartMaster> GetPartByPartNumber(string partNumber)
        {
            return await _http.GetFromJsonAsync<PartMaster>($"PartMaster/byPartNumber/{partNumber}");
        }

        public async Task<PartPaginationDto> GetParts(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, int? splrID = null, int? cmpId = null)
        {
            return await _http.GetFromJsonAsync<PartPaginationDto>($"PartMaster?page={page}&&entries={size}&&sortO={sortOrder}&&sortL={sortLabel}&&filter={filter}&&splrID={splrID}&&cmpId={cmpId}");
        }

        public async Task<PartMaster> UpdatePart(PartMaster part)
        {
            var response = await _http.PutAsJsonAsync("PartMaster", new
            {
                partID = part.PartID,
                companyID = part.Company.CompanyID,
                partNumber = part.PartNumber,
                aditionalPartNumber = part.AditionalPartNumber,
                modelID = part.Model.ModelID,
                staffUserID = part.CompasStaff?.UserID,
                motherCompanyStaffUserID = part.MotherCompanyStaff?.UserID,
                SupplierStaffId = (part.SupplierStaff != null && part.SupplierStaff.UserID != 0)
                            ? part.SupplierStaff.UserID : (int?)null,
                partDescription = part.PartDescription,
                supplierInfoID = part.SupplierInfo.SupplierID,
                plantID = part.Plant.PlantID,
                shop = part.Shop
            });
            part = await response.Content.ReadFromJsonAsync<PartMaster>();
            return part;
        }

        public async Task<PartMaster> UpdateStaff(int partID, int userID, bool type)
        {
            var content = new MultipartFormDataContent();
            content.Add(content: new StringContent(partID.ToString()), name: "partID");
            content.Add(content: new StringContent(userID.ToString()), name: "userID");
            content.Add(content: new StringContent(type.ToString()), name: "type");

            var response = await _http.PatchAsync("PartMaster/editStaff", content);
            var part = await response.Content.ReadFromJsonAsync<PartMaster>();
            return part;
        }
    }
}
