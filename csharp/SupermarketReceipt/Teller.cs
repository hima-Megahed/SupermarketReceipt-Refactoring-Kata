using System.Collections.Generic;
using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public class Teller(ISupermarketCatalog catalog)
{
    private readonly Dictionary<Product, Offer> _offers = new();

    public void AddSpecialOffer(SpecialOfferType offerType, Product product, double argument) =>
        _offers[product] = new Offer(offerType, argument);

    public Receipt Checkout(ShoppingCart shoppingCart)
    {
        var receipt = new Receipt();
        var shoppingCartItems = shoppingCart.GetShoppingCartItems();
        foreach (var shoppingCartItem in shoppingCartItems)
        {
            receipt.AddProduct(shoppingCartItem.CatalogItem.Product,
                shoppingCartItem.Quantity,
                shoppingCartItem.CatalogItem.UnitPrice);
        }

        shoppingCart.ApplyDiscounts(receipt, _offers, catalog);

        return receipt;
    }
}