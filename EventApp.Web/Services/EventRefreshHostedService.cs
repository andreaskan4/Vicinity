using EventApp.Shared.Services;

namespace EventApp.Web.Services;

public class EventRefreshHostedService : BackgroundService
{
    private readonly IServiceProvider _services;

    public EventRefreshHostedService(IServiceProvider services) => _services = services;

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        EventRefreshLoop.RunAsync(_services, stoppingToken);
}
