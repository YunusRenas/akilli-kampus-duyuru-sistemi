using SmartCampus.Domain.Entities;

namespace SmartCampus.Domain.Interfaces;

public interface IAnnouncementPublisher
{
    void Subscribe(IAnnouncementObserver observer);
    void Unsubscribe(Guid observerId);
    void Publish(Announcement announcement);
}
