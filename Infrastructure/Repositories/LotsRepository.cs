using Application.Repositories;
using Infrastructure.Data;
using Infrastructure.Entities;

namespace Infrastructure.Repositories;

public class LotsRepository :  ILotsRepository
{
    private readonly ApplicationDbContext _context;

    public LotsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddLotAsync(long lotId, DateTime screenDate, string description, double price)
    {
        Lot lot = new Lot(lotId, screenDate, description, price);
        await _context.AddAsync(lot);
    }
}