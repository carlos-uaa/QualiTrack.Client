using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.DataModels
{
    public class _8D
    {
        public int ID { get; set; }
        public int status { get; set; } = 0;
        public FileUpload? InitialFile { get; set; }
        public FileUpload? FinalFile { get; set; }
    }
}
