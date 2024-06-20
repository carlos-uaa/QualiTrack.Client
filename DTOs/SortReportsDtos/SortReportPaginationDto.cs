using DigitalPIR.Client.Data_Models;

namespace DigitalPIR.Client.DTOs.SortReportsDtos
{
    public class SortReportPaginationDto
    {
        public List<SortReport> SortReports { get; set; }
        public int TotalCount { get; set; }
    }
}
