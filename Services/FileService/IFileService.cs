using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;
using Microsoft.AspNetCore.Components.Forms;

namespace DigitalPIR.Client.Services.FileService
{
    public interface IFileService
    {
        Task<ServiceResponse<UploadPartsResponse>> UploadPartFiles(MultipartFormDataContent request);
        Task<bool> UploadSupplierFiles(MultipartFormDataContent request);
        Task<bool> UploadUsersFile(MultipartFormDataContent request);
        Task<ServiceResponse<UploadResumeDto>> UpdatePartialUsersInfo(MultipartFormDataContent file);
        Task<FileUpload> UploadEvidences(MultipartFormDataContent contentfiles, int pirId);
        Task<FileUpload> UploadDocumentation(MultipartFormDataContent contentfiles, int pirId);
        Task<FileUpload> UploadSupplierDocumentation(MultipartFormDataContent contentfiles, int pirId, int type);
        Task<FileUpload> UploadRejectDocumentation(MultipartFormDataContent contentfiles, int pirId);
        Task DownloadFileEvidence(int idfile, string filename, int? search = null, string? rel = null);
        Task<string?> RecoverImage(int rel, int type, string name);

        string GetContentType(string b64str);
    }
}
