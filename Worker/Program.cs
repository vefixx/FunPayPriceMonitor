using Application;
using Application.Repositories;
using Infrastructure;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Scraping;
using Microsoft.EntityFrameworkCore;

namespace Worker;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services
            .AddOptions<ScraperOptions>()
            .Bind(builder.Configuration.GetSection(ScraperOptions.SectionName));

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
        });

        builder.Services.AddSingleton<ILotsRepository, LotsRepository>();
        builder.Services.AddSingleton<IScrapingService, ScrapingService>();
        builder.Services.AddSingleton<FunPayScraper>();
        builder.Services.AddSingleton<FunPayParser>();

        builder.Services.AddHttpClient<FunPayScraper>();
        
        builder.Services.AddHostedService<Worker>();

        var host = builder.Build();
        host.Run();
    }
}