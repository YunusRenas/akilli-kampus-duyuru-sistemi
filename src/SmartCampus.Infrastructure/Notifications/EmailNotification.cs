using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;

namespace SmartCampus.Infrastructure.Notifications;

public sealed class EmailNotification : INotification
{
    public void Send(NotificationMessage message)
    {
        Console.WriteLine($"[EMAIL] To: {message.Recipient.Email} | Subject: {message.Subject} | Body: {message.Body}");
    }
}
