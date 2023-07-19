using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.FaultyPartsService
{
    public interface IFaultyPartsService
    {
        Task<List<FaultyPart>> GetFaultyPart();
        Task<FaultyPart> GetFaultyPartById(int id);
        Task<FaultyPart> CreateFaultyPart(FaultyPart faultyPart);
        Task<FaultyPart> UpdateFaultyPart(FaultyPart faultyPart);
        Task<bool> DeleteFaultyPart(FaultyPart faultyPart);
        Task<bool> RemoveEvidence(int fPartId, int fileUploadId);
        Task<FileUpload> UploadEvidences(MultipartFormDataContent contentfiles, int pirId);
        Task DownloadFileEvidence(int idfile, string filename);
    }
}
