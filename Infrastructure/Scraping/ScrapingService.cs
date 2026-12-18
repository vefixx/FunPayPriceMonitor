using Application;
using Application.Repositories;
using Infrastructure.Models;

namespace Infrastructure.Scraping;

public class ScrapingService : IScrapingService
{
    private readonly FunPayScraper _funPayScraper;
    private readonly ILotsRepository _lotsRepository;

    public ScrapingService(FunPayScraper funPayScraper, ILotsRepository lotsRepository)
    {
        _funPayScraper = funPayScraper;
        _lotsRepository = lotsRepository;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var items = await _funPayScraper.ScrapAsync(cancellationToken);
        foreach (ScrapedLotItem item in items)
        {
            await _lotsRepository.AddLotAsync(item.LotId, item.ScreenDate, item.Description, item.Price);
        }
    }
}