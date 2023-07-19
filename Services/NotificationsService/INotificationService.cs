namespace DigitalPIR.Client.Services.NotificationsService
{
    public interface INotificationService
    {
        Task<List<Notification>> GetNotification(int id);
        Task<Notification> GetNotificationById(int id);
        Task<Notification> CreateNotification(Notification notification);
        Task<Notification> CreateNotificationWMessage(Notification notification);
        Task<Notification> UpdateNotification(Notification notification);
        Task<bool> DeleteNotification(Notification notification);
        Task<bool> UpdateRead(int id, int state);
    }
}
