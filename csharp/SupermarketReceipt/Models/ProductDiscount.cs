namespace SupermarketReceipt.Models;

public class ProductDiscount
{
    private readonly double _discountValue;
    private readonly Offer _offer;
    private readonly SpecialOfferType _offerType;
    private readonly ShoppingCartItem _shoppingCartItem;
    public readonly double DiscountAmount;

    public ProductDiscount(double discountAmount, SpecialOfferType offerType, double discountValue)
    {
        _offerType = offerType;
        _discountValue = discountValue;
        DiscountAmount = discountAmount;
    }

    public ProductDiscount(ShoppingCartItem shoppingCartItem, Offer offer)
    {
        _offer = offer;
        _shoppingCartItem = shoppingCartItem;
        _offerType = offer.OfferType;
        _discountValue = offer.Argument;
    }

    public double DiscountAmountV2 => GetDiscountAmount();

    public string Description => GetDiscountDescription();

    private string GetDiscountDescription() =>
        _offerType switch
        {
            SpecialOfferType.PercentageDiscount => $"{_discountValue}% off",
            SpecialOfferType.ThreeForTwo => "3 for 2",
            SpecialOfferType.TwoForAmount => $"2 for {_discountValue:N2}",
            SpecialOfferType.FiveForAmount => $"5 for {_discountValue:N2}",
            _ => string.Empty
        };

    private double GetDiscountAmount() => _offerType switch
    {
        SpecialOfferType.PercentageDiscount => GetPercentageDiscount(),
        SpecialOfferType.ThreeForTwo => GetThreeForTwoDiscount(),
        SpecialOfferType.TwoForAmount => GetItemsForAmount(),
        SpecialOfferType.FiveForAmount => GetItemsForAmount(),
        _ => 0
    };

    private double GetItemsForAmount()
    {
        var numberOfItemsIncludedInOffer = _offerType switch
        {
            SpecialOfferType.ThreeForTwo => 3,
            SpecialOfferType.TwoForAmount => 2,
            SpecialOfferType.FiveForAmount => 5,
            _ => 1
        };
        var quantityAsInt = (int)_shoppingCartItem.Quantity;
        var total =
            _offer.Argument * (quantityAsInt / numberOfItemsIncludedInOffer) +
            quantityAsInt % 2 * _shoppingCartItem.CatalogItem.UnitPrice;
        return -(_shoppingCartItem.CatalogItem.UnitPrice * _shoppingCartItem.Quantity - total);
    }

    private double GetThreeForTwoDiscount()
    {
        var numberOfItemsIncludedInOffer = _offerType switch
        {
            SpecialOfferType.ThreeForTwo => 3,
            SpecialOfferType.TwoForAmount => 2,
            SpecialOfferType.FiveForAmount => 5,
            _ => 1
        };
        var quantityAsInt = (int)_shoppingCartItem.Quantity;
        var numberOfXs = quantityAsInt / numberOfItemsIncludedInOffer;

        return -(_shoppingCartItem.Quantity * _shoppingCartItem.CatalogItem.UnitPrice -
                 (numberOfXs * 2 * _shoppingCartItem.CatalogItem.UnitPrice +
                  quantityAsInt % 3 * _shoppingCartItem.CatalogItem.UnitPrice));
    }

    private double GetPercentageDiscount() =>
        -(_shoppingCartItem.Quantity * _shoppingCartItem.CatalogItem.UnitPrice * _offer.Argument / 100.0);
}