using DigitalPIR.Client.DataModels;
using DigitalPIR.Client.DTOs;

namespace DigitalPIR.Client.Services.PartsService
{
    public interface IPartsService
    {
        Task<PartPaginationDto> GetParts(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, int? splrID = null, int? cmpId = null);
        Task<PartMaster> GetPartById(int partId);
        Task<PartMaster> GetPartByPartNumber(string partNumber);
        Task<PartMaster> CreatePart(PartMaster part);
        Task<PartMaster> UpdatePart(PartMaster part);
        Task<PartMaster> UpdateStaff(int partID, int userID, bool type);
        Task<bool> DeletePart(PartMaster part);
    }
}
