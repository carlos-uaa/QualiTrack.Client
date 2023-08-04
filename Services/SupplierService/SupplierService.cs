using DigitalPIR.Client.DataModels;
using System.Net.Http.Json;
using System.Reflection;
using Microsoft.JSInterop;
using System.Text.Json;
using static System.Net.WebRequestMethods;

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
                contacts = new
                {
                    contacts = ids,
                    description = supplier.Contacts.Description
                }
            });
            supplier = await response.Content.ReadFromJsonAsync<Supplier>();
            return supplier;
        }
    }
}
