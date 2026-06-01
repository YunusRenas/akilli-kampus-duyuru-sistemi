namespace SmartCampus.Domain.Interfaces;

public interface IApplicationSettings
{
    string ApplicationName { get; }
    string DefaultSenderAddress { get; }
}
