using SmartCampus.Domain.Enums;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Infrastructure.Notifications;

namespace SmartCampus.Infrastructure.Factories;

public sealed class NotificationFactory : INotificationFactory
{
    public INotification Create(NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Email => new EmailNotification(),
            NotificationChannel.Sms => new SmsNotification(),
            NotificationChannel.Push => new PushNotification(),
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unsupported notification channel.")
        };
    }
}
