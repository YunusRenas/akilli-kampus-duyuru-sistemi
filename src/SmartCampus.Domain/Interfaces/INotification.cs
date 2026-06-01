using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Interfaces;

public interface INotification
{
    void Send(NotificationMessage message);
}
