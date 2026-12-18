namespace Infrastructure.Models;

public class ScrapedLotItem
{
    public ScrapedLotItem(long lotId, DateTime screenDate, string description, double price)
    {
        LotId = lotId;
        ScreenDate = screenDate;
        Description = description;
        Price = price;
    }

    public long LotId { get; set; }
    public DateTime ScreenDate { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
}