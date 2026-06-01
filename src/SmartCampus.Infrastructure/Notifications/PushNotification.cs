using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;

namespace SmartCampus.Infrastructure.Notifications;

public sealed class PushNotification : INotification
{
    public void Send(NotificationMessage message)
    {
        Console.WriteLine($"[PUSH] User: {message.Recipient.FullName} | Title: {message.Subject} | Body: {message.Body}");
    }
}
