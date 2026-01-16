using System.Collections.Generic;
using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public class Teller
{
    private readonly List<Offer> _offers = [];

    public void AddProductDiscount(SpecialOfferType offerType, Product product, double argument) =>
        _offers.Add(new Offer(product, offerType, argument));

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

        shoppingCart.ApplyDiscounts(receipt, _offers.AsReadOnly());

        return receipt;
    }
}