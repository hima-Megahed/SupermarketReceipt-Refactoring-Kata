using System.Collections.Generic;

namespace SupermarketReceipt;

public class Teller(ISupermarketCatalog catalog)
{
    private readonly Dictionary<Product, Offer> _offers = new();

    public void AddSpecialOffer(SpecialOfferType offerType, Product product, double argument) =>
        _offers[product] = new Offer(offerType, argument);

    public Receipt ChecksOutArticlesFrom(ShoppingCart shoppingCart)
    {
        var receipt = new Receipt();
        var productQuantities = shoppingCart.GetProductsQuantities();
        foreach (var pq in productQuantities)
        {
            var p = pq.Product;
            var quantity = pq.Quantity;
            var unitPrice = catalog.GetUnitPrice(p);
            var price = quantity * unitPrice;
            receipt.AddProduct(p, quantity, unitPrice, price);
        }

        shoppingCart.HandleOffers(receipt, _offers, catalog);

        return receipt;
    }
}