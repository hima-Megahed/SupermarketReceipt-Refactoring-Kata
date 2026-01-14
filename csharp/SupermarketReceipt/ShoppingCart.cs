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

            var unitPrice = shoppingCartItem.CatalogItem.UnitPrice;
            ProductDiscount productDiscount = null;
            var numberOfItemsIncludedInOffer = shoppingCartItemEligibleOffer.OfferType switch
            {
                SpecialOfferType.ThreeForTwo => 3,
                SpecialOfferType.TwoForAmount => 2,
                SpecialOfferType.FiveForAmount => 5,
                _ => 1
            };

            var numberOfXs = quantityAsInt / numberOfItemsIncludedInOffer;
            switch (shoppingCartItemEligibleOffer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo when quantityAsInt > 2:
                {
                    var discountAmount = shoppingCartItem.Quantity * unitPrice -
                                         (numberOfXs * 2 * unitPrice + quantityAsInt % 3 * unitPrice);
                    productDiscount = new ProductDiscount(shoppingCartItem, shoppingCartItemEligibleOffer);
                    productDiscount = new ProductDiscount(-discountAmount, SpecialOfferType.ThreeForTwo,
                        shoppingCartItemEligibleOffer.Argument);
                    break;
                }
                case SpecialOfferType.TwoForAmount when quantityAsInt >= 2:
                {
                    var total =
                        shoppingCartItemEligibleOffer.Argument * (quantityAsInt / numberOfItemsIncludedInOffer) +
                        quantityAsInt % 2 * unitPrice;
                    var discountN = unitPrice * shoppingCartItem.Quantity - total;
                    productDiscount = new ProductDiscount(shoppingCartItem, shoppingCartItemEligibleOffer);
                    productDiscount = new ProductDiscount(-discountN, SpecialOfferType.TwoForAmount,
                        shoppingCartItemEligibleOffer.Argument);
                    break;
                }
                case SpecialOfferType.PercentageDiscount:
                {
                    productDiscount = new ProductDiscount(shoppingCartItem, shoppingCartItemEligibleOffer);
                    productDiscount = new ProductDiscount(
                        -shoppingCartItem.Quantity * unitPrice * shoppingCartItemEligibleOffer.Argument / 100.0,
                        SpecialOfferType.PercentageDiscount, shoppingCartItemEligibleOffer.Argument);
                    break;
                }
                case SpecialOfferType.FiveForAmount when quantityAsInt >= 5:
                {
                    var discountTotal = unitPrice * shoppingCartItem.Quantity -
                                        (shoppingCartItemEligibleOffer.Argument * numberOfXs +
                                         quantityAsInt % 5 * unitPrice);
                    productDiscount = new ProductDiscount(shoppingCartItem, shoppingCartItemEligibleOffer);
                    productDiscount = new ProductDiscount(-discountTotal, SpecialOfferType.FiveForAmount,
                        shoppingCartItemEligibleOffer.Argument);
                    break;
                }
            }

            if (productDiscount != null)
                receipt.AddDiscount(productDiscount);
        }
    }
}