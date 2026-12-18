using Application;
using Infrastructure.Models;
using Microsoft.Extensions.Options;

namespace Infrastructure.Scraping;

public class FunPayScraper
{
    private readonly HttpClient _httpClient;
    private readonly FunPayParser _parser;
    private readonly ScraperOptions _scraperOptions;

    public FunPayScraper(HttpClient httpClient, FunPayParser parser, IOptions<ScraperOptions> scraperOptions)
    {
        _httpClient = httpClient;
        _parser = parser;
        _scraperOptions = scraperOptions.Value;
    }
    
    public async Task<IReadOnlyCollection<ScrapedLotItem>> ScrapAsync(CancellationToken cancellationToken)
    {
        string html = await _httpClient.GetStringAsync(_scraperOptions.Url, cancellationToken);
        return _parser.Parse(html);
    }
}