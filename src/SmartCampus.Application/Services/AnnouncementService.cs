using SmartCampus.Application.DTOs;
using SmartCampus.Application.Interfaces;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;

namespace SmartCampus.Application.Services;

public sealed class AnnouncementService : IAnnouncementService
{
    private readonly IAnnouncementFactory _announcementFactory;
    private readonly IAnnouncementPublisher _announcementPublisher;
    private readonly List<Announcement> _publishedAnnouncements = [];

    public AnnouncementService(
        IAnnouncementFactory announcementFactory,
        IAnnouncementPublisher announcementPublisher)
    {
        _announcementFactory = announcementFactory;
        _announcementPublisher = announcementPublisher;
    }

    public void RegisterObserver(IAnnouncementObserver observer)
    {
        _announcementPublisher.Subscribe(observer);
    }

    public Announcement PublishAnnouncement(CreateAnnouncementDto dto)
    {
        var request = new CreateAnnouncementRequest(
            dto.Type,
            dto.Title,
            dto.Content,
            dto.Audience,
            dto.CourseCode,
            dto.ExamDateUtc,
            dto.Location,
            dto.EventDateUtc,
            dto.MenuDateUtc,
            dto.WorkingHours);

        var announcement = _announcementFactory.Create(request);

        _announcementPublisher.Publish(announcement);
        _publishedAnnouncements.Add(announcement);

        return announcement;
    }

    public IReadOnlyCollection<Announcement> GetPublishedAnnouncements()
    {
        return _publishedAnnouncements.AsReadOnly();
    }
}
