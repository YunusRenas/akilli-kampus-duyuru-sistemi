using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public sealed class LibraryAnnouncement : Announcement
{
    public LibraryAnnouncement(
        string title,
        string content,
        AnnouncementAudience audience,
        string workingHours)
        : base(title, content, audience)
    {
        WorkingHours = workingHours;
    }

    public override AnnouncementType Type => AnnouncementType.Library;
    public string WorkingHours { get; private set; }
}
