namespace DigitalPIR.Client.DataModels
{
    public class PIRFollowUpLogs
    {
        public int ID { get; set; }
        public int FollowUpStatus { get; set; }
        public DateTime InitialDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TimeStatus { get; set; }
    }
}
