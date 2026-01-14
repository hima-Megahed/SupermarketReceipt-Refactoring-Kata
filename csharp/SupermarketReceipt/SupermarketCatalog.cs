using System.Collections.Generic;
using System.Linq;
using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public class SupermarketCatalog : ISupermarketCatalog
{
    private readonly List<CatalogItem> _catalogItems = [];

    public void AddProduct(Product product, double price) =>
        _catalogItems.Add(new(product, price));

    public double GetUnitPrice(Product product) =>
        _catalogItems.FirstOrDefault(catalogItem => catalogItem.Product == product)?.UnitPrice ?? 0;
}