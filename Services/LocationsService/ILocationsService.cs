using DigitalPIR.Client.Data_Models;

namespace DigitalPIR.Client.Services.LocationsService
{
    public interface ILocationsService
    {
        Task<List<Locations>> GetLocations();
        Task<Locations> GetLocationById(int locationId);
        Task<Locations> CreateLocation(Locations location);
        Task<Locations> UpdateLocation(Locations location);
        Task<bool> DeleteLocation(Locations location);
    }
}
