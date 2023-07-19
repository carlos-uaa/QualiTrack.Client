namespace DigitalPIR.Client.Services.PIRService
{
    public interface IPIRService
    {
        Task<List<PIR>> GetPIRs();
        Task<List<string>> GetPIRsCtrl(int cpId, string? filter = null);
        Task<int> GetTimeStatus(int pirId);
        Task<List<PIR>> GetPIRsByUser(int id);
        Task<List<PIR>> GetInactivePIRs();
        Task<string> GetQR(int id);
        Task<PIR> GetPIRById(int pirId);
        Task<int> CreatePIR(MultipartFormDataContent request);
        Task<bool> UpdatePIR(MultipartFormDataContent request);
        Task<bool> LogicDeletePIR(PIR pir);
        Task<bool> DeletePIR(PIR pir);

        Task<bool> UpdateStatus(int id, int status);
        Task<bool> UpdateFollowStatus(int id, int status, int UserID);
        Task<bool> UpdateLimitDay(int id, int addDays);
        Task<bool> UpdatePartsReturn(int id, int returnState);
        Task<bool> UpdateIfNotified(int id, bool state);
        Task<bool> Update3rdLevelEscalation(int id, bool state);
        Task<bool> RemoveEvidence(int pirId, int fileUploadId);
        Task<bool> RemovePSDocumentation(int pirId, int fileUploadId);
        Task<bool> RemoveCDCPDocumentation(int pirId, int fileUploadId);

        Task<bool> CreateActionHistory(PIR_ActionHistory request);
        Task<List<PIR_ActionHistory>> GetHistory();

        Task<PIR> Get8Ds(int id);
        Task<bool> Upload8Ds(MultipartFormDataContent pir);
    }
}
