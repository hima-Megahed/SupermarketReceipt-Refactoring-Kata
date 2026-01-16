using System.Collections.Generic;
using System.Linq;
using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public class SupermarketCatalog : ISupermarketCatalog
{
    private readonly List<CatalogItem> _catalogItems = [];

    public CatalogItem AddProduct(Product product, double price)
    {
        var catalogItem = new CatalogItem(product, price);
        _catalogItems.Add(catalogItem);
        return catalogItem;
    }


    public double GetUnitPrice(Product product) =>
        _catalogItems.FirstOrDefault(catalogItem => catalogItem.Product == product)?.UnitPrice ?? 0;
}