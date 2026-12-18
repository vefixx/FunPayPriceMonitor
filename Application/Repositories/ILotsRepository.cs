
namespace Application.Repositories;

public interface ILotsRepository
{
    Task AddLotAsync(long lotId, DateTime screenDate, string description, double price);
}