using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public sealed class FoodMenuAnnouncement : Announcement
{
    public FoodMenuAnnouncement(
        string title,
        string content,
        AnnouncementAudience audience,
        DateTime menuDateUtc)
        : base(title, content, audience)
    {
        MenuDateUtc = menuDateUtc;
    }

    public override AnnouncementType Type => AnnouncementType.FoodMenu;
    public DateTime MenuDateUtc { get; private set; }
}
