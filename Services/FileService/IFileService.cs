using DigitalPIR.Client.DataModels;
using Microsoft.AspNetCore.Components.Forms;

namespace DigitalPIR.Client.Services.FileService
{
    public interface IFileService
    {
        Task<bool> UploadPartFiles(MultipartFormDataContent request);
        Task<bool> UploadSupplierFiles(MultipartFormDataContent request);
        Task<bool> UploadUsersFile(MultipartFormDataContent request);
        Task<FileUpload> UploadEvidences(MultipartFormDataContent contentfiles, int pirId);
        Task<FileUpload> UploadPSDocumentation(MultipartFormDataContent contentfiles, int pirId);
        Task<FileUpload> UploadCDCPDocumentation(MultipartFormDataContent contentfiles, int pirId);
        Task DownloadFileEvidence(int idfile, string filename, int? search = null, string? ctrlnmb = null);
        Task DownloadPSDocumentation(int idfile, string filename);
        Task DownloadCDCPDocumentation(int idfile, string filename);
    }
}
