using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.PlantsService
{
    public interface IPlantsService
    {
        Task<List<Plants>> GetPlants();
        Task<Plants> GetPlantsById(int id);
        Task<Plants> CreatePlant(Plants plant);
        Task<Plants> UpdatePlant(Plants plant);
        Task<bool> DeletePlant(Plants plant);
    }
}
