using DigitalPIR.Client.Data_Models.PIR_Models;

namespace DigitalPIR.Client.Services.AlertTimeLimitsService
{
    public interface IAlertTimeLimitService
    {
        Task<List<AlertTimeLimits>> GetAlertLimitTimes();
        Task<AlertTimeLimits> GetAlertLimitTimeById(int alertId);
        Task<AlertTimeLimits> CreateAlertLimitTime(AlertTimeLimits alert);
        Task<AlertTimeLimits> UpdateAlertLimitTime(AlertTimeLimits alert);
        Task<bool> DeleteAlertLimitTime(AlertTimeLimits alert);
    }
}
