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

    public void ApplyDiscounts(Receipt receipt, IList<Offer> offers, ISupermarketCatalog catalog)
    {
        foreach (var shoppingCartItem in _shoppingCartItems)
        {
            var quantity = shoppingCartItem.Quantity;
            var quantityAsInt = (int)quantity;

            var shoppingCartItemEligibleOffer =
                offers.FirstOrDefault(offer => offer.Product == shoppingCartItem.CatalogItem.Product);
            if (shoppingCartItemEligibleOffer == null) continue;

            var unitPrice = catalog.GetUnitPrice(shoppingCartItem.CatalogItem.Product);
            Discount discount = null;
            var x = 1;
            switch (shoppingCartItemEligibleOffer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo:
                    x = 3;
                    break;
                case SpecialOfferType.TwoForAmount:
                {
                    x = 2;
                    if (quantityAsInt >= 2)
                    {
                        var total = shoppingCartItemEligibleOffer.Argument * (quantityAsInt / x) +
                                    quantityAsInt % 2 * unitPrice;
                        var discountN = unitPrice * quantity - total;
                        discount = new Discount(-discountN, SpecialOfferType.TwoForAmount,
                            shoppingCartItemEligibleOffer.Argument);
                    }

                    break;
                }
                case SpecialOfferType.FiveForAmount:
                    x = 5;
                    break;
                case SpecialOfferType.PercentageDiscount:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            var numberOfXs = quantityAsInt / x;
            switch (shoppingCartItemEligibleOffer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo when quantityAsInt > 2:
                {
                    var discountAmount = quantity * unitPrice -
                                         (numberOfXs * 2 * unitPrice + quantityAsInt % 3 * unitPrice);
                    discount = new Discount(-discountAmount, SpecialOfferType.ThreeForTwo,
                        shoppingCartItemEligibleOffer.Argument);
                    break;
                }
                case SpecialOfferType.PercentageDiscount:
                    discount = new Discount(-quantity * unitPrice * shoppingCartItemEligibleOffer.Argument / 100.0,
                        SpecialOfferType.PercentageDiscount, shoppingCartItemEligibleOffer.Argument);
                    break;
                case SpecialOfferType.FiveForAmount when quantityAsInt >= 5:
                {
                    var discountTotal = unitPrice * quantity -
                                        (shoppingCartItemEligibleOffer.Argument * numberOfXs +
                                         quantityAsInt % 5 * unitPrice);
                    discount = new Discount(-discountTotal, SpecialOfferType.FiveForAmount,
                        shoppingCartItemEligibleOffer.Argument);
                    break;
                }
            }

            if (discount != null)
                receipt.AddDiscount(discount);
        }
    }
}