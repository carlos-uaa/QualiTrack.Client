namespace DigitalPIR.Client.Services.ExternalFileService
{
    public interface IExternalFileService
    {
        Task<Stream?> GetEvidenceStreamAsync(string path);
        Task<(byte[] content, string contentType)> GetFileAsync(string dir, string name);
    }
}
