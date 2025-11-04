using DigitalPIR.Client.DTOs;

namespace DigitalPIR.Client.Services.PIRService
{
    public interface IPIRService
    {
        Task<PirPaginationDto> GetPIRs(int page, int size, int StsFilter, int? sortOrder, string? sortLabel, int? FollowSts = null, string? filter = null, DateTime? start = null, DateTime? end = null);
        Task<List<string>> GetPIRsToRelate(int cpId, string? filter = null, bool includeTicket = false);
        Task<int> GetTimeStatus(int pirId);
        Task<PirPaginationDto> GetPIRsByUser(int id, int page, int size, int StsFilter, int? sortOrder, string? sortLabel, int? FollowSts = null, string? filter = null, DateTime? start = null, DateTime? end = null);
        Task<PirPaginationDto> GetInactivePIRs(int page, int size, int StsFilter, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null);
        Task<string> GetQR(int id);
        Task<PIR> GetPIRById(int pirId);
        Task<bool> GetPIRPDF(int pirId, int flag);
        Task<bool> GetQRLabel(int pirId);
        Task<PIR> GetPIRByControlNumber(string cNumber);
        Task<LocalizationInformation> GetLocalizationInformation(int pirID);
        Task <bool> CreateLocalizationInformation(LocalizationInformation info);
        Task <bool> UpdateLocalizationInformation(LocalizationInformation info);
        Task<bool> DeleteLocalizationInfo(int pirID);
        Task<bool> SetLocalizationType(int  pirID, int type);
        Task<bool> MakeRelation(int tID, int pID);
        Task<PIRCreatedDTO> CreatePIR(MultipartFormDataContent request);
        Task<bool> UpdatePIR(MultipartFormDataContent request);
        Task<bool> LogicDeletePIR(PIR pir);
        Task<bool> RestorePIR(PIR pir);
        Task<bool> DeletePIR(PIR pir);
        Task<bool> UpdateAzureFilesReferences(int pirId, List<string> fileNames);
        Task<bool> UpdateStatus(int id, int status, string? ctrl);
        Task<bool> UpdateScrapType(int id, int scrap, int userID);
        Task<bool> AddShippingInfo(OverseasSupplierInformation request, int pirID);
        Task<bool> AddTransportInfo(Transport request, int pirID);
        Task<bool> UpdateFollowStatus(int id, int status, int UserID, int actualStatus, int closeType = 0);
        Task<bool> UpdateLimitDay(int id, int addDays);
        Task<bool> UpdatePartsReturn(int id, int returnState);
        Task<bool> UpdateIfNotified(int id, bool state);
        Task<bool> Update3rdLevelEscalation(int id, bool state, int uid);
        Task<bool> ChangeStaff(int pirID, int staffID, int authorID);
        Task<bool> ChangeSupplierStaff(int pirID, int staffID, int authorID);
        Task<bool> RemoveEvidence(int pirId, int fileUploadId);
        Task<bool> RemoveDocumentation(int pirId, int fileUploadId);
        Task<bool> RemoveSupplierDocumentation(int pirId, int fileUploadId, int type);

        Task<bool> CreateActionHistory(PIR_ActionHistory request);
        Task<List<PIR_ActionHistory>> GetHistory(int id);
        Task<List<PIR_ActionHistory>> GetSuppliersPIR_History(int id);

        Task<PIR> Get8Ds(int id);
        Task<bool> Upload8Ds(MultipartFormDataContent pir);
        Task<List<RevisionDates>> GetRevisionDates();
        Task<RevisionDates> GetRevisionDateByCompanyID(int companyID);
        Task<bool> CreateRevisionDate(RevisionDates revisionDate);
        Task<bool> UpdateRevisionDate(RevisionDates revisionDate);
        Task<bool> AddPIRDocumentationComments(string comments, int pirID);
        Task<bool> AddTransportistComments(string comment, int pirID);
    }
}
