using System.Globalization;
using HtmlAgilityPack;
using Infrastructure.Models;

namespace Infrastructure.Scraping;

public class FunPayParser
{
    public IReadOnlyCollection<ScrapedLotItem> Parse(string html)
    {
        Console.WriteLine(html);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var items = doc.DocumentNode.SelectNodes(
            "//a[contains(concat(' ', normalize-space(@class), ' '), ' tc-item ')]"
        );

        if (items != null && items.Count > 0)
        {
            List<ScrapedLotItem> scrapedItems = new List<ScrapedLotItem>(items.Count);
            
            foreach (var item in items)
            {
                var priceNode = item.SelectSingleNode(
                    "./div[contains(concat(' ', normalize-space(@class), ' '), ' tc-price ')]"
                );

                if (priceNode == null)
                {
                    continue;
                }

                string dataS = priceNode.GetAttributeValue("data-s", string.Empty);

                if (!double.TryParse(dataS, NumberStyles.Float, CultureInfo.InvariantCulture, out double price))
                {
                    // TODO: add logging
                    continue;
                }
                
                string href = item.GetAttributeValue("href", string.Empty);
                string lotIdString = href.Replace("https://funpay.com/lots/offer?id=", "");

                if (!long.TryParse(lotIdString, out long lotId))
                {
                    // TODO: logging
                    continue;
                }
                
                var descriptionNode = item.SelectSingleNode(
                    ".//div[contains(concat(' ', normalize-space(@class), ' '), ' tc-desc-text ')]"
                );

                string description = string.Empty;
                if (descriptionNode != null)
                {
                    description = descriptionNode.InnerText;
                }
                
                scrapedItems.Add(new ScrapedLotItem(lotId, DateTime.UtcNow, description, price));
            }

            return scrapedItems;
        }
        else
        {
            return [];
        }
    }
}