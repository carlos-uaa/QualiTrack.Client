namespace DigitalPIR.Client.Data_Models
{
    public class ReportEntry
    {
        public int Id { get; set; }
        public bool ShowDetails { get; set; } = false;
        public string PartNumber { get; set; }
        public string PartName { get; set; }
        public DateTime? DateRecived { get; set; } = DateTime.Today;
        public DateTime? InspectionBegining { get; set; } = DateTime.Today;
        public DateTime? InspectionEnding { get; set; } = DateTime.Today;
        public DateTime? DateDeliverd { get; set; } = DateTime.Today;
        public bool Repetition { get; set; }
        public int InspectedMaterial { get; set; }
        public int MaterialOk { get; set; }
        public int MaterialNG { get; set; }
        public int MaterialRW { get; set; }
        public int PendingMat { get; set; }
        public int TotalOk { get; set; }
        public string PartDefect { get; set; }
        public string RAN { get; set; }
        public Areas AreaDetected { get; set; }
        public string Inspector { get; set; }
    }
}
