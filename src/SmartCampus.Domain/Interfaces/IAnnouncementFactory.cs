using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Interfaces;

public interface IAnnouncementFactory
{
    Announcement Create(CreateAnnouncementRequest request);
}
