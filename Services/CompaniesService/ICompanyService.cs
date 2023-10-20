using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.CompaniesService
{
    public interface ICompanyService
    {
        Task<List<Company>> GetCompanies();
        Task<Company> GetCompanyById(int id);
        Task<Company> GetCompanyByName(string name);
        Task<Company> CreateCompany(Company company);
        Task<Company> UpdateCompany(Company company);
        Task<bool> DeleteCompany(Company company);
    }
}
