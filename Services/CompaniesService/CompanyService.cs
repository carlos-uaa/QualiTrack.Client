using DigitalPIR.Client.DataModels;
using System.Net.Http.Json;
using System.Text.Json;

namespace DigitalPIR.Client.Services.CompaniesService
{
    public class CompanyService : ICompanyService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _options;

        public CompanyService(HttpClient http)
        {
            _http = http;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true};
        }

        public async Task<Company> CreateCompany(Company company)
        {
            var response = await _http.PostAsJsonAsync("Companies", company);
            company = await response.Content.ReadFromJsonAsync<Company>();
            return company;
        }

        public async Task<bool> DeleteCompany(Company company)
        {
            var response = await _http.DeleteAsync($"Companies/{company.CompanyID}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Company>> GetCompanies()
        {
            return await _http.GetFromJsonAsync<List<Company>>("Companies");
        }

        public async Task<Company> GetCompanyById(int id)
        {
            return await _http.GetFromJsonAsync<Company>($"Companies/{id}");
        }
        
        public async Task<Company> GetCompanyByName(string name)
        {
            return await _http.GetFromJsonAsync<Company>($"Companies/ByName/{name}");
        }

        public async Task<Company> UpdateCompany(Company company)
        {
            var response = await _http.PutAsJsonAsync("Companies", company);
            company = await response.Content.ReadFromJsonAsync<Company>();
            return company;
        }
    }
}
