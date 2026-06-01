using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Interfaces;

namespace SmartCampus.Application.Services;

public sealed class AnnouncementPublisher : IAnnouncementPublisher
{
    private readonly List<IAnnouncementObserver> _observers = [];
    private readonly INotificationCenter _notificationCenter;

    public AnnouncementPublisher(INotificationCenter notificationCenter)
    {
        _notificationCenter = notificationCenter;
    }

    public void Subscribe(IAnnouncementObserver observer)
    {
        if (_observers.Any(existingObserver => existingObserver.Id == observer.Id))
        {
            return;
        }

        _observers.Add(observer);
    }

    public void Unsubscribe(Guid observerId)
    {
        _observers.RemoveAll(observer => observer.Id == observerId);
    }

    public void Publish(Announcement announcement)
    {
        announcement.MarkAsPublished(DateTime.UtcNow);

        foreach (var observer in _observers)
        {
            observer.Update(announcement);

            if (observer is User user && announcement.CanBeReceivedBy(user))
            {
                _notificationCenter.Notify(user, announcement);
            }
        }
    }
}
