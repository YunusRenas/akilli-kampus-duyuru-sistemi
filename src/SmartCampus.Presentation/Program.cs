using Microsoft.OpenApi.Models;
using SmartCampus.Application.Interfaces;
using SmartCampus.Application.Services;
using SmartCampus.Application.DTOs;
using SmartCampus.Domain.Enums;
using SmartCampus.Domain.Factories;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Infrastructure.Factories;
using SmartCampus.Infrastructure.Settings;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = FindClientPath()
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Akilli Kampus Duyuru ve Bildirim Sistemi",
        Version = "v1",
        Description = "Duyuru yayinlama, kullanici bilgilendirme ve bildirim kanallarini test etmek icin Web API."
    });

    options.TagActionsBy(_ => ["Duyurular"]);
    options.CustomSchemaIds(type => type switch
    {
        _ when type == typeof(CreateAnnouncementDto) => "DuyuruOlusturDto",
        _ when type == typeof(AnnouncementType) => "DuyuruTipi",
        _ when type == typeof(AnnouncementAudience) => "HedefKitle",
        _ => type.Name
    });
});

builder.Services.AddSingleton<IApplicationSettings>(ApplicationSettings.Instance);
builder.Services.AddSingleton<INotificationFactory, NotificationFactory>();
builder.Services.AddSingleton<INotificationCenter, NotificationCenter>();
builder.Services.AddSingleton<IAnnouncementPublisher, AnnouncementPublisher>();
builder.Services.AddSingleton<IAnnouncementFactory, AnnouncementFactory>();
builder.Services.AddSingleton<IAnnouncementService, AnnouncementService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();

static string FindClientPath()
{
    var directory = new DirectoryInfo(AppContext.BaseDirectory);

    while (directory is not null)
    {
        var clientPath = Path.Combine(directory.FullName, "client");

        if (File.Exists(Path.Combine(clientPath, "index.html")))
        {
            return clientPath;
        }

        directory = directory.Parent;
    }

    throw new DirectoryNotFoundException("Frontend client klasoru bulunamadi.");
}
