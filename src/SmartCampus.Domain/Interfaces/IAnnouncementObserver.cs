using SmartCampus.Domain.Entities;

namespace SmartCampus.Domain.Interfaces;

public interface IAnnouncementObserver
{
    Guid Id { get; }
    void Update(Announcement announcement);
}
