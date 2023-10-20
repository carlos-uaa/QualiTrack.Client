using DigitalPIR.Client.Data_Models;

namespace DigitalPIR.Client.Services.SortReportsService
{
    public interface ISortReportsService
    {
        Task<List<SortReport>> GetSortReports();
        Task<SortReport> GetSortReportByID(int id);
        Task<int> CreateSortReport(SortReport sortReport);
        Task<int> EditSortReport(SortReport sortReport);
        Task<int> MakeRelation(int typo, int relationID, int reportID);
        Task<bool> DeleteSortReport(int id);
        Task<bool> LogicDeleteSortReport(int id);
    }
}
