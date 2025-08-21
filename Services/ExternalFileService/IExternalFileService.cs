using Microsoft.AspNetCore.Components.Forms;

namespace DigitalPIR.Client.Services.ExternalFileService
{
    public interface IExternalFileService
    {
        Task<Stream?> GetEvidenceStreamAsync(string path);
        Task<string> GetVideoThumbnail(string uri);
        Task<Stream?> GetVideoStreamAsync(string path);
        Task<(byte[] content, string contentType)> GetFileAsync(string dir, string name);
        Task DownloadFile(int fileId, int pirId);
        Task<FileUpload> UploadFromExternal(MultipartFormDataContent content, int pirId, int type);
    }
}
