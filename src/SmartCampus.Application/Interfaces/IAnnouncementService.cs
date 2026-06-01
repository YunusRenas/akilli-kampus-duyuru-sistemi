using SmartCampus.Application.DTOs;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Interfaces;

namespace SmartCampus.Application.Interfaces;

public interface IAnnouncementService
{
    void RegisterObserver(IAnnouncementObserver observer);
    Announcement PublishAnnouncement(CreateAnnouncementDto dto);
    IReadOnlyCollection<Announcement> GetPublishedAnnouncements();
}
