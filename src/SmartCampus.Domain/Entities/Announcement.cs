using SmartCampus.Domain.Common;
using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public abstract class Announcement : Entity
{
    protected Announcement(string title, string content, AnnouncementAudience audience)
    {
        Title = title;
        Content = content;
        Audience = audience;
    }

    public string Title { get; private set; }
    public string Content { get; private set; }
    public AnnouncementAudience Audience { get; private set; }
    public DateTime? PublishedAtUtc { get; private set; }
    public abstract AnnouncementType Type { get; }

    public void MarkAsPublished(DateTime publishedAtUtc)
    {
        PublishedAtUtc = publishedAtUtc;
    }

    public bool CanBeReceivedBy(User user)
    {
        return Audience == AnnouncementAudience.All
            || Audience == AnnouncementAudience.Students && user.Type == UserType.Student
            || Audience == AnnouncementAudience.Teachers && user.Type == UserType.Teacher;
    }
}
