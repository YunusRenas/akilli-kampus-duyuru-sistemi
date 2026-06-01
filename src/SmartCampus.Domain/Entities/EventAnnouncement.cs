using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public sealed class EventAnnouncement : Announcement
{
    public EventAnnouncement(
        string title,
        string content,
        AnnouncementAudience audience,
        string location,
        DateTime eventDateUtc)
        : base(title, content, audience)
    {
        Location = location;
        EventDateUtc = eventDateUtc;
    }

    public override AnnouncementType Type => AnnouncementType.Event;
    public string Location { get; private set; }
    public DateTime EventDateUtc { get; private set; }
}
