using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;

namespace SmartCampus.Application.Services;

public sealed class NotificationCenter : INotificationCenter
{
    private readonly INotificationFactory _notificationFactory;

    public NotificationCenter(INotificationFactory notificationFactory)
    {
        _notificationFactory = notificationFactory;
    }

    public void Notify(User recipient, Announcement announcement)
    {
        foreach (var preference in recipient.NotificationPreferences)
        {
            var notification = _notificationFactory.Create(preference.Channel);
            var message = new NotificationMessage(
                preference.Channel,
                recipient,
                announcement,
                announcement.Title,
                announcement.Content);

            notification.Send(message);
        }
    }
}
