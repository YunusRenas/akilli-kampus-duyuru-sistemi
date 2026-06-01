using SmartCampus.Domain.Entities;

namespace SmartCampus.Domain.Interfaces;

public interface INotificationCenter
{
    void Notify(User recipient, Announcement announcement);
}
