using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public interface ISupermarketCatalog
{
    CatalogItem AddProduct(Product product, double price);

    double GetUnitPrice(Product product);
}