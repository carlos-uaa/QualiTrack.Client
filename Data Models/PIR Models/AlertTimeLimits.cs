namespace DigitalPIR.Client.Data_Models.PIR_Models
{
    public class AlertTimeLimits
    {
        public int AlertTimeID { get; set; }
        public string Concept { get; set; }

        public int? OnTime { get; set; }

        //public int? Delay { get; set; }

        public int? Overdue { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
