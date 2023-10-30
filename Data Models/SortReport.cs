namespace DigitalPIR.Client.Data_Models
{
    public class SortReport
    {
        public int ReporttID { get; set; }
        public bool ShowDetails { get; set; } = false;
        public Users PQAStaff { get; set; }
        public DateTime Date { get; set; }
        public Supplier Supplier { get; set; }
        public string ControlNumber { get; set; }
        public int SortingMotive { get; set; }
        public Groups Group { get; set; } //
        public string SupplierStaffName { get; set; }
        public string SupplierStaffPhone { get; set; }
        public string SortingCompany { get; set; }
        public string SortingStaffName { get; set; }
        public string SortingStaffPhone { get; set; }
        public string InspectionReason { get; set; }
        public List<ReportEntry> ReportEntries { get; set; }
        public PIR PIR { get; set; }
        public NGTicket NGTicket { get; set; }
    }
}
