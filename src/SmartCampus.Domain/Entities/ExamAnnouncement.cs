using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public sealed class ExamAnnouncement : Announcement
{
    public ExamAnnouncement(
        string title,
        string content,
        AnnouncementAudience audience,
        string courseCode,
        DateTime examDateUtc)
        : base(title, content, audience)
    {
        CourseCode = courseCode;
        ExamDateUtc = examDateUtc;
    }

    public override AnnouncementType Type => AnnouncementType.Exam;
    public string CourseCode { get; private set; }
    public DateTime ExamDateUtc { get; private set; }
}
