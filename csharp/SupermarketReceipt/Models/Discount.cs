namespace SupermarketReceipt.Models;

public class Discount(Product product, double discountAmount, SpecialOfferType offerType, double discountValue)
{
    public readonly double DiscountAmount = discountAmount;
    public string Description => GetDiscountDescription();

    private string GetDiscountDescription() =>
        offerType switch
        {
            SpecialOfferType.PercentageDiscount => $"{discountValue}% off",
            SpecialOfferType.ThreeForTwo => "3 for 2",
            SpecialOfferType.TwoForAmount => $"2 for {discountValue:N2}",
            SpecialOfferType.FiveForAmount => $"5 for {discountValue:N2}",
            _ => string.Empty
        };
}