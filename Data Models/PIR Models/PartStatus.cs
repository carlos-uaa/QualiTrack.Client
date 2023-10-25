namespace DigitalPIR.Client.DataModels
{
    public class PartStatus
    {
        public int StatusID { get; set; }

        public PIR Pir { get; set; }
        public Users? Responsible { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public int StatusStep { get; set; }

        public List<FileUpload>? Files { get; set; }

        public string? Location { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
