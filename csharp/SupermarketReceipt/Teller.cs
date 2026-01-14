using System.Collections.Generic;
using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public class Teller(ISupermarketCatalog catalog)
{
    private readonly Dictionary<Product, Offer> _offers = new();

    public void AddSpecialOffer(SpecialOfferType offerType, Product product, double argument) =>
        _offers[product] = new Offer(offerType, argument);

    public Receipt ChecksOutArticlesFrom(ShoppingCart shoppingCart)
    {
        var receipt = new Receipt();
        var productsQuantities = shoppingCart.GetProductsQuantities();
        foreach (var (product, quantity) in productsQuantities)
        {
            receipt.AddProduct(product, quantity,
                catalog.GetUnitPrice(product),
                quantity * catalog.GetUnitPrice(product));
        }

        shoppingCart.HandleOffersV2(receipt, _offers, catalog);

        return receipt;
    }
}