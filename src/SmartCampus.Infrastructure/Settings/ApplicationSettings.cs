using SmartCampus.Domain.Interfaces;

namespace SmartCampus.Infrastructure.Settings;

public sealed class ApplicationSettings : IApplicationSettings
{
    private static readonly Lazy<ApplicationSettings> LazyInstance = new(() => new ApplicationSettings());

    private ApplicationSettings()
    {
    }

    public static ApplicationSettings Instance => LazyInstance.Value;

    public string ApplicationName => "Akilli Kampus Duyuru ve Bildirim Sistemi";

    public string DefaultSenderAddress => "noreply@smartcampus.local";
}
