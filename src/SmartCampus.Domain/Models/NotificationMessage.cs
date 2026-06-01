using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Models;

public sealed record NotificationMessage(
    NotificationChannel Channel,
    User Recipient,
    Announcement Announcement,
    string Subject,
    string Body);
