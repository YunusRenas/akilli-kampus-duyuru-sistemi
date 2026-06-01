using SmartCampus.Domain.Common;
using SmartCampus.Domain.Enums;
using SmartCampus.Domain.Interfaces;

namespace SmartCampus.Domain.Entities;

public abstract class User : Entity, IAnnouncementObserver
{
    private readonly List<NotificationPreference> _notificationPreferences = [];
    private readonly List<Guid> _receivedAnnouncementIds = [];

    protected User(string fullName, string email, string phoneNumber)
    {
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public abstract UserType Type { get; }
    public IReadOnlyCollection<NotificationPreference> NotificationPreferences => _notificationPreferences.AsReadOnly();
    public IReadOnlyCollection<Guid> ReceivedAnnouncementIds => _receivedAnnouncementIds.AsReadOnly();

    public void AddNotificationPreference(NotificationChannel channel)
    {
        if (_notificationPreferences.Any(preference => preference.Channel == channel))
        {
            return;
        }

        _notificationPreferences.Add(new NotificationPreference(channel));
    }

    public void Update(Announcement announcement)
    {
        if (announcement.CanBeReceivedBy(this))
        {
            _receivedAnnouncementIds.Add(announcement.Id);
        }
    }
}
