using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Models;

public sealed record CreateAnnouncementRequest(
    AnnouncementType Type,
    string Title,
    string Content,
    AnnouncementAudience Audience,
    string? CourseCode = null,
    DateTime? ExamDateUtc = null,
    string? Location = null,
    DateTime? EventDateUtc = null,
    DateTime? MenuDateUtc = null,
    string? WorkingHours = null);
