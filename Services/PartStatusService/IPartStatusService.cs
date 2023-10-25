using DigitalPIR.Client.Data_Models;

namespace DigitalPIR.Client.Services.PartStatusService
{
    public interface IPartStatusService
    {
        Task<List<PartStatus>> getPirPartStatuses(int id);
        Task<PartStatus> getSingle(int id);
        Task<PartStatus> getLatest(int id);
        Task<bool> Create(MultipartFormDataContent request);
        Task<bool> Update(MultipartFormDataContent request);
        Task<bool> SaveLocation(int id, string context);
        Task<bool> LogicDelete(int id);
        Task<bool> Delete(int id);
        Task<bool> DeleteFile(int sid, int fid, string clnm);
    }
}
