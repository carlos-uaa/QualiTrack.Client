namespace DigitalPIR.Client.Services.NotificationsService
{
    public interface INotificationService
    {
        Task<List<Notification>> GetNotification(int id, int page);
        Task<Notification> GetNotificationById(int id);
        Task<int> GetTotal(int id);
        Task CheckLimitDates();
        Task<int> CreateNotification(Notification notification);
        Task<Notification> CreateNotificationWMessage(Notification notification);
        Task<int> CreateMany(Notification notification, int? position = null, int? type = null);
        Task<Notification> UpdateNotification(Notification notification);
        Task<bool> DeleteNotification(int NotificationID);
        Task<bool> UpdateRead(int id, int state);
        Task<Tuple<bool, string?>> ValidateEmail(string? email, string user);
        Task<int> ValidateMany(int? position = null, int? type = null);
        Task<bool> GetExistRejectNotification(int pirID);
        Task<bool> DeleteSpecificNotifications(string type, int pirID);
        Task<bool> CreateNotificationEmailToSupplierGroup(int SupplierID, Notification email);
    }
}
