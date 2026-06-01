using SmartCampus.Domain.Common;
using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public sealed class NotificationPreference : Entity
{
    public NotificationPreference(NotificationChannel channel)
    {
        Channel = channel;
    }

    public NotificationChannel Channel { get; private set; }
}
