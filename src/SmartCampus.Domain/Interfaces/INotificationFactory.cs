using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Interfaces;

public interface INotificationFactory
{
    INotification Create(NotificationChannel channel);
}
