using DigitalPIR.Client.Data_Models;
using DigitalPIR.Client.DTOs.SortReportsDtos;

namespace DigitalPIR.Client.Services.SortReportsService
{
    public interface ISortReportsService
    {
        Task<SortReportPaginationDto> GetSortReports(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null);
        Task<SortReport> GetSortReportByID(int id);
        Task<int> CreateSortReport(SortReport sortReport);
        Task<int> EditSortReport(SortReport sortReport);
        Task<int> MakeRelation(int typo, int relationID, int reportID);
        Task<bool> DeleteSortReport(int id);
        Task<bool> LogicDeleteSortReport(int id);
    }
}
