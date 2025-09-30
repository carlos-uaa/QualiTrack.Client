using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using DigitalPIR.Client.DTOs.Supplier;
using DigitalPIR.Server.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using static System.Net.WebRequestMethods;
using MyUsers = DigitalPIR.Client.DataModels.Users;

namespace DigitalPIR.Client.Services.SupplierService
{
    public class SupplierService: ISupplierService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;
        private readonly IJSRuntime _js;

        public SupplierService(HttpClient http, IJSRuntime js)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _js = js;
        }

        public async Task<Supplier> CreateSupplier(Supplier supplier)
        {
            List<int>? ids = null;
            if(supplier.Contacts != null)
            {
                ids = new List<int>();
                foreach (var item in supplier.Contacts.Contacts)
                {
                    if(item.UserID != 0)
                        ids.Add(item.UserID);
                }
                if(!ids.Any())
                    ids = null;
            }
            var response = await _http.PostAsJsonAsync("Supplier", new 
                {
                    supplierNumber = supplier.SupplierNumber,
                    countryCode = supplier.CountryCode,
                    supplierName = supplier.SupplierName,
                    WindowPerson = new {
                        SupplierUserID = 0,
                        Name = supplier.WindowPerson.Name,
                        Email = supplier.WindowPerson.Email,
                        PhoneNumber = supplier.WindowPerson.PhoneNumber
                    },
                    CostumeService = new
                    {
                        SupplierUserID = 0,
                        Name = supplier.CostumeService.Name,
                        Email = supplier.CostumeService.Email,
                        PhoneNumber = supplier.CostumeService.PhoneNumber
                    },
                    Manager = new
                    {
                        SupplierUserID = 0,
                        Name = supplier.Manager.Name,
                        Email = supplier.Manager.Email,
                        PhoneNumber = supplier.Manager.PhoneNumber
                    },
                    Director = new
                    {
                        SupplierUserID = 0,
                        Name = supplier.Director.Name,
                        Email = supplier.Director.Email,
                        PhoneNumber = supplier.Director.PhoneNumber
                    },
                    contacts = new {
                        contacts = ids,
                        description = supplier.Contacts.Description
                    }
                });
            supplier = await response.Content.ReadFromJsonAsync<Supplier>();
            return supplier;
        }

        public async Task<bool> DeleteSupplier(Supplier supplier)
        {
            var response = await _http.DeleteAsync($"supplier/{supplier.SupplierID}");
            return response.IsSuccessStatusCode;
        }        

        public async Task<Supplier> GetSupplierById(int id)
        {
            var response = await _http.GetAsync($"Supplier/{id}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var sup = JsonSerializer.Deserialize<Supplier>(content, _options);
                return sup;
            }
            await _js.InvokeVoidAsync("alert", $"Error : {response.Content.ReadAsStringAsync().Result}");
            return null;
        }

        public async Task<List<Supplier>?> GetSuppliers()
        {
            return await _http.GetFromJsonAsync<List<Supplier>>("Supplier");
        }

        public async Task<Supplier> UpdateSupplier(Supplier supplier)
        {
            List<int> ids = null;
            if (supplier.Contacts != null)
            {
                ids = new List<int>();
                foreach (var item in supplier.Contacts.Contacts)
                {
                    if (item.UserID != 0)
                        ids.Add(item.UserID);
                }
                if (!ids.Any())
                    ids = null;
            }

            var response = await _http.PutAsJsonAsync("supplier", new
            {
                supplierID = supplier.SupplierID,
                supplierNumber = supplier.SupplierNumber,
                countryCode = supplier.CountryCode,
                supplierName = supplier.SupplierName,
                WindowPerson = new
                {
                    SupplierUserID = 0,
                    Name = supplier.WindowPerson.Name,
                    Email = supplier.WindowPerson.Email,
                    PhoneNumber = supplier.WindowPerson.PhoneNumber
                },
                CostumeService = new
                {
                    SupplierUserID = 0,
                    Name = supplier.CostumeService.Name,
                    Email = supplier.CostumeService.Email,
                    PhoneNumber = supplier.CostumeService.PhoneNumber
                },
                Manager = new
                {
                    SupplierUserID = 0,
                    Name = supplier.Manager.Name,
                    Email = supplier.Manager.Email,
                    PhoneNumber = supplier.Manager.PhoneNumber
                },
                Director = new
                {
                    SupplierUserID = 0,
                    Name = supplier.Director.Name,
                    Email = supplier.Director.Email,
                    PhoneNumber = supplier.Director.PhoneNumber
                },
                contacts = new
                {
                    contacts = ids,
                    description = supplier.Contacts.Description
                }
            });
            supplier = await response.Content.ReadFromJsonAsync<Supplier>();
            return supplier;
        }

        public async Task<ServiceResponse<bool>> AddSupplierUserInfoToSupplier(SupplierUserInfo supplierUserInfo, int supplierId, string type)
        {
            var response = await _http.PostAsJsonAsync($"Supplier/AddSupplierUserInfoToSupplier?supplierId={supplierId}&type={type}", supplierUserInfo);
            return response.Content.ReadFromJsonAsync<ServiceResponse<bool>>().Result;
        }

        public async Task<ServiceResponse<bool>> UpdateSupplierUserInfo(SupplierUserInfo supplierUserInfo)
        {
            var response = await _http.PutAsJsonAsync("Supplier/UpdateSupplierInfo", supplierUserInfo);
            return response.Content.ReadFromJsonAsync<ServiceResponse<bool>>().Result;
        }

        public async Task<ServiceResponse<bool>> DeleteSupplierUserInfo(int supplierUserInfoId, int supplierId, string type)
        {
            var response = await _http.DeleteAsync($"Supplier/DeleteSupplierUserInfo?supplierUserInfoId={supplierUserInfoId}&supplierId={supplierId}&type={type}");
            return response.Content.ReadFromJsonAsync<ServiceResponse<bool>>().Result;
        }

        public async Task<List<MyUsers>?> GetAdditionalWPsToBeNotified(int supplierID)
        {
            return await _http.GetFromJsonAsync<List<MyUsers>>($"Supplier/{supplierID}/AdditionalWPs");
        }

        public async Task<bool> SetAdditionalWPsToBeNotified(AdditionalWindowPersonToBeNotified addWp)
        {
            var response = await _http.PostAsJsonAsync($"Supplier/AddWPsToBeNotified", addWp);
            return response.Content.ReadFromJsonAsync<bool>().Result;
        }
    }
}
