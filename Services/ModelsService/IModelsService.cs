using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.ModelsService
{
    public interface IModelsService
    {
        Task<List<VehicleModel>> GetModel();
        Task<VehicleModel> GetModeleById(int id);
        Task<VehicleModel> CreateModel(VehicleModel model);
        Task<VehicleModel> UpdateModel(VehicleModel model);
        Task<bool> DeleteModel(VehicleModel model);
    }
}
