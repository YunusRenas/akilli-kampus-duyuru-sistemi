using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Enums;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Factories;

public sealed class AnnouncementFactory : IAnnouncementFactory
{
    public Announcement Create(CreateAnnouncementRequest request)
    {
        return request.Type switch
        {
            AnnouncementType.Exam => new ExamAnnouncement(
                request.Title,
                request.Content,
                request.Audience,
                Require(request.CourseCode, nameof(request.CourseCode)),
                RequireDate(request.ExamDateUtc, nameof(request.ExamDateUtc))),

            AnnouncementType.Event => new EventAnnouncement(
                request.Title,
                request.Content,
                request.Audience,
                Require(request.Location, nameof(request.Location)),
                RequireDate(request.EventDateUtc, nameof(request.EventDateUtc))),

            AnnouncementType.FoodMenu => new FoodMenuAnnouncement(
                request.Title,
                request.Content,
                request.Audience,
                RequireDate(request.MenuDateUtc, nameof(request.MenuDateUtc))),

            AnnouncementType.Library => new LibraryAnnouncement(
                request.Title,
                request.Content,
                request.Audience,
                Require(request.WorkingHours, nameof(request.WorkingHours))),

            _ => throw new ArgumentOutOfRangeException(nameof(request.Type), request.Type, "Unsupported announcement type.")
        };
    }

    private static T Require<T>(T? value, string name)
    {
        return value ?? throw new ArgumentException($"{name} is required.", name);
    }

    private static DateTime RequireDate(DateTime? value, string name)
    {
        return value ?? throw new ArgumentException($"{name} is required.", name);
    }
}
