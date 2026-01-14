namespace SupermarketReceipt.Models;

public class Discount
{
    private readonly double _discountValue;
    private readonly SpecialOfferType _offerType;
    public readonly double DiscountAmount;

    public Discount(double discountAmount, SpecialOfferType offerType, double discountValue)
    {
        _offerType = offerType;
        _discountValue = discountValue;
        DiscountAmount = discountAmount;
    }

    public Discount(Offer offer)
    {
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
        SpecialOfferType.PercentageDiscount => 0,
        SpecialOfferType.ThreeForTwo => 0,
        SpecialOfferType.TwoForAmount => 0,
        SpecialOfferType.FiveForAmount => 0,
        _ => 0
    };
}