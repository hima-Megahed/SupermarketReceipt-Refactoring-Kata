using System;
using System.Collections.Generic;
using System.Linq;
using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public class ShoppingCart
{
    private readonly List<ShoppingCartItem> _shoppingCartItems = [];

    public IReadOnlyList<ShoppingCartItem> GetShoppingCartItems() => _shoppingCartItems.AsReadOnly();

    public void AddProduct(CatalogItem catalogItem, double quantity)
    {
        var shoppingCartItemIndex = _shoppingCartItems.FindIndex(i => i.CatalogItem == catalogItem);
        if (shoppingCartItemIndex >= 0)
        {
            var existingShoppingCartItem = _shoppingCartItems[shoppingCartItemIndex];
            _shoppingCartItems[shoppingCartItemIndex] =
                new ShoppingCartItem(catalogItem, existingShoppingCartItem.Quantity + quantity);
            return;
        }

        _shoppingCartItems.Add(new ShoppingCartItem(catalogItem, quantity));
    }

    public void ApplyDiscounts(Receipt receipt, IList<Offer> offers)
    {
        foreach (var shoppingCartItem in _shoppingCartItems)
        {
            var shoppingCartItemEligibleOffer =
                offers.FirstOrDefault(offer => offer.Product == shoppingCartItem.CatalogItem.Product);
            if (shoppingCartItemEligibleOffer == null) continue;

            var quantityAsInt = (int)shoppingCartItem.Quantity;

            switch (shoppingCartItemEligibleOffer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo when quantityAsInt > 2:
                case SpecialOfferType.TwoForAmount when quantityAsInt >= 2:
                case SpecialOfferType.PercentageDiscount:
                case SpecialOfferType.FiveForAmount when quantityAsInt >= 5:
                {
                    receipt.AddDiscount(new ProductDiscount(shoppingCartItem, shoppingCartItemEligibleOffer));
                    return;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}