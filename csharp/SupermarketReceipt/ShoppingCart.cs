using System;
using System.Collections.Generic;
using SupermarketReceipt.Models;

namespace SupermarketReceipt;

public class ShoppingCart
{
    private readonly Dictionary<Product, double> _productQuantities = new();
    private readonly List<ProductQuantity> _productsQuantities = [];
    private readonly List<ShoppingCartItem> _shoppingCartItems = [];

    public IReadOnlyList<ProductQuantity> GetProductsQuantities() => _productsQuantities.AsReadOnly();

    public void AddProductV2(CatalogItem catalogItem, double quantity)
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


    public void AddProduct(Product product, double quantity)
    {
        _productsQuantities.Add(new ProductQuantity(product, quantity));
        if (_productQuantities.TryAdd(product, quantity)) return;
        var newAmount = _productQuantities[product] + quantity;
        _productQuantities[product] = newAmount;
    }

    public void HandleOffers(Receipt receipt, Dictionary<Product, Offer> offers, ISupermarketCatalog catalog)
    {
        foreach (var product in _productQuantities.Keys)
        {
            var quantity = _productQuantities[product];
            var quantityAsInt = (int)quantity;
            if (!offers.TryGetValue(product, out var offer)) continue;
            var unitPrice = catalog.GetUnitPrice(product);
            Discount discount = null;
            var x = 1;
            switch (offer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo:
                    x = 3;
                    break;
                case SpecialOfferType.TwoForAmount:
                {
                    x = 2;
                    if (quantityAsInt >= 2)
                    {
                        var total = offer.Argument * (quantityAsInt / x) + quantityAsInt % 2 * unitPrice;
                        var discountN = unitPrice * quantity - total;
                        discount = new Discount(-discountN, SpecialOfferType.TwoForAmount, offer.Argument);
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
            switch (offer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo when quantityAsInt > 2:
                {
                    var discountAmount = quantity * unitPrice -
                                         (numberOfXs * 2 * unitPrice + quantityAsInt % 3 * unitPrice);
                    discount = new Discount(-discountAmount, SpecialOfferType.ThreeForTwo, offer.Argument);
                    break;
                }
                case SpecialOfferType.PercentageDiscount:
                    discount = new Discount(-quantity * unitPrice * offer.Argument / 100.0,
                        SpecialOfferType.PercentageDiscount, offer.Argument);
                    break;
                case SpecialOfferType.FiveForAmount when quantityAsInt >= 5:
                {
                    var discountTotal = unitPrice * quantity -
                                        (offer.Argument * numberOfXs + quantityAsInt % 5 * unitPrice);
                    discount = new Discount(-discountTotal, SpecialOfferType.FiveForAmount, offer.Argument);
                    break;
                }
            }

            if (discount != null)
                receipt.AddDiscount(discount);
        }
    }

    public void HandleOffersV2(Receipt receipt, Dictionary<Product, Offer> offers, ISupermarketCatalog catalog)
    {
        foreach (var shoppingCartItem in _shoppingCartItems)
        {
            var quantity = _productQuantities[shoppingCartItem.CatalogItem.Product];
            var quantityAsInt = (int)quantity;
            if (!offers.TryGetValue(shoppingCartItem.CatalogItem.Product, out var offer)) continue;
            var unitPrice = catalog.GetUnitPrice(shoppingCartItem.CatalogItem.Product);
            Discount discount = null;
            var x = 1;
            switch (offer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo:
                    x = 3;
                    break;
                case SpecialOfferType.TwoForAmount:
                {
                    x = 2;
                    if (quantityAsInt >= 2)
                    {
                        var total = offer.Argument * (quantityAsInt / x) + quantityAsInt % 2 * unitPrice;
                        var discountN = unitPrice * quantity - total;
                        discount = new Discount(-discountN, SpecialOfferType.TwoForAmount, offer.Argument);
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
            switch (offer.OfferType)
            {
                case SpecialOfferType.ThreeForTwo when quantityAsInt > 2:
                {
                    var discountAmount = quantity * unitPrice -
                                         (numberOfXs * 2 * unitPrice + quantityAsInt % 3 * unitPrice);
                    discount = new Discount(-discountAmount, SpecialOfferType.ThreeForTwo, offer.Argument);
                    break;
                }
                case SpecialOfferType.PercentageDiscount:
                    discount = new Discount(-quantity * unitPrice * offer.Argument / 100.0,
                        SpecialOfferType.PercentageDiscount, offer.Argument);
                    break;
                case SpecialOfferType.FiveForAmount when quantityAsInt >= 5:
                {
                    var discountTotal = unitPrice * quantity -
                                        (offer.Argument * numberOfXs + quantityAsInt % 5 * unitPrice);
                    discount = new Discount(-discountTotal, SpecialOfferType.FiveForAmount, offer.Argument);
                    break;
                }
            }

            if (discount != null)
                receipt.AddDiscount(discount);
        }
    }
}