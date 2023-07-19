using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.AreaServices;

public interface IAreaService
{
    Task<List<Areas>> GetAreas();
    Task<Areas> GetAreaById(int areaId);
    Task<Areas> CreateArea(Areas area);
    Task<Areas> UpdateArea(Areas area);
    Task<bool> DeleteArea(Areas area);
}
