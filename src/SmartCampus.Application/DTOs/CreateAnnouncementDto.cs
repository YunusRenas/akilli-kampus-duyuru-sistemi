using SmartCampus.Domain.Enums;

namespace SmartCampus.Application.DTOs;

public sealed record CreateAnnouncementDto(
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
