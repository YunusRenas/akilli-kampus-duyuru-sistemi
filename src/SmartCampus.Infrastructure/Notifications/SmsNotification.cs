using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;

namespace SmartCampus.Infrastructure.Notifications;

public sealed class SmsNotification : INotification
{
    public void Send(NotificationMessage message)
    {
        Console.WriteLine($"[SMS] To: {message.Recipient.PhoneNumber} | Message: {message.Subject} - {message.Body}");
    }
}
