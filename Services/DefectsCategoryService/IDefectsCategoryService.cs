using DigitalPIR.Client.DataModels;

namespace DigitalPIR.Client.Services.DefectsCategoryService
{
    public interface IDefectsCategoryService
    {
        Task<List<DefectsCategory>> GetDefects();
        Task<DefectsCategory> GetDefectsById(int id);
        Task<DefectsCategory> GetDefectsByDescription(string description);
        Task<List<DefectsCategory>> GetDefectsByCode(string query);
        Task<DefectsCategory> CreateDefect(DefectsCategory defect);
        Task<DefectsCategory> UpdateDefect(DefectsCategory defect);
        Task<bool> DeleteDefect(DefectsCategory defect);
    }
}
