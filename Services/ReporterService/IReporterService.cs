using DigitalPIR.Client.DTOs.ReporterDTOs;

namespace DigitalPIR.Client.Services.ReporterService
{
    public interface IReporterService
    {
        Task<List<GeneralPIRsDto>> GetGeneralPIRs();
        Task<List<GeneralPIRsDto>> GetUserPIRs(int UserID);
    }
}
