using DigitalPIR.Client.DTOs.ReporterDTOs;

namespace DigitalPIR.Client.Services.ReporterService
{
    public interface IReporterService
    {
        Task<List<GeneralPIRsDto>> GetGeneralPIRs();
        Task<List<GeneralPIRsDto>> GetUserPIRs(int UserID);
        Task<List<GeneralPIRsDto>> GetCompanyPIRs(int CompanyID);
        Task<List<GeneralPIRsDto>> GetSupplierPIRs(int SupplierID);
        Task<List<GeneralPIRsDto>> GetModelPIRs(int ModelID);
        Task<List<PIR>> GetAllPIRs();
        Task<bool> GetExcelReport(string request);
        Task<bool> GetExcelReportTest(List<int> request);
    }
}
