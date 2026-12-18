using Application;

namespace Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IScrapingService _scrapingService;

    public Worker(ILogger<Worker> logger, IScrapingService scrapingService)
    {
        _logger = logger;
        _scrapingService = scrapingService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _scrapingService.ExecuteAsync(stoppingToken);
    }
}