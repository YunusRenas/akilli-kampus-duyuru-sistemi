using Microsoft.AspNetCore.Mvc;
using SmartCampus.Application.DTOs;
using SmartCampus.Application.Interfaces;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Enums;

namespace SmartCampus.Presentation.Controllers;

[ApiController]
[Route("api/duyurular")]
public sealed class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _announcementService;

    public AnnouncementsController(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    [HttpPost("ornek-kullanicilari-ekle")]
    public IActionResult SeedUsers()
    {
        var student = new Student(
            "Ali Yilmaz",
            "ali.yilmaz@ogrenci.edu.tr",
            "5551112233",
            "20240001");

        student.AddNotificationPreference(NotificationChannel.Email);
        student.AddNotificationPreference(NotificationChannel.Push);

        var teacher = new Teacher(
            "Dr. Ayse Demir",
            "ayse.demir@universite.edu.tr",
            "5554446677",
            "Bilgisayar Muhendisligi");

        teacher.AddNotificationPreference(NotificationChannel.Email);
        teacher.AddNotificationPreference(NotificationChannel.Sms);

        _announcementService.RegisterObserver(student);
        _announcementService.RegisterObserver(teacher);

        return Ok(new
        {
            Mesaj = "Ornek ogrenci ve ogretmen observer olarak sisteme eklendi.",
            Kullanicilar = new[]
            {
                new { student.Id, AdSoyad = student.FullName, KullaniciTipi = student.Type.ToString() },
                new { teacher.Id, AdSoyad = teacher.FullName, KullaniciTipi = teacher.Type.ToString() }
            }
        });
    }

    [HttpPost]
    public IActionResult PublishAnnouncement(CreateAnnouncementDto dto)
    {
        var announcement = _announcementService.PublishAnnouncement(dto);

        return Ok(new
        {
            announcement.Id,
            DuyuruTipi = announcement.Type.ToString(),
            Baslik = announcement.Title,
            Icerik = announcement.Content,
            HedefKitle = announcement.Audience.ToString(),
            YayinlanmaTarihiUtc = announcement.PublishedAtUtc
        });
    }

    [HttpPost("ornek-sinav-duyurusu-yayinla")]
    public IActionResult PublishSampleExamAnnouncement()
    {
        var dto = new CreateAnnouncementDto(
            AnnouncementType.Exam,
            "Final Sinavi Tarihi Guncellendi",
            "BIL 3204 final sinavi 10 Haziran saat 10:00 olarak guncellenmistir.",
            AnnouncementAudience.All,
            CourseCode: "BIL3204",
            ExamDateUtc: DateTime.UtcNow.AddDays(10));

        var announcement = _announcementService.PublishAnnouncement(dto);

        return Ok(new
        {
            Mesaj = "Ornek sinav duyurusu yayinlandi. Bildirim ciktilarini terminalde gorebilirsin.",
            announcement.Id,
            Baslik = announcement.Title,
            YayinlanmaTarihiUtc = announcement.PublishedAtUtc
        });
    }

    [HttpGet]
    public IActionResult GetPublishedAnnouncements()
    {
        var announcements = _announcementService
            .GetPublishedAnnouncements()
            .Select(announcement => new
            {
                announcement.Id,
                DuyuruTipi = announcement.Type.ToString(),
                Baslik = announcement.Title,
                Icerik = announcement.Content,
                HedefKitle = announcement.Audience.ToString(),
                YayinlanmaTarihiUtc = announcement.PublishedAtUtc
            });

        return Ok(announcements);
    }
}
