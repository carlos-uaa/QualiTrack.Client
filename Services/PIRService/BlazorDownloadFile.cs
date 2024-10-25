namespace DigitalPIR.Client.Services.PIRService
{
    internal class BlazorDownloadFile
    {
        public string FileName { get; set; }
        public byte[] Content { get; set; }
        public string ContentType { get; set; }
    }
}