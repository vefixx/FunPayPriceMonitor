namespace Application;

public interface IScrapingService
{
    Task ExecuteAsync(CancellationToken cancellationToken);
}