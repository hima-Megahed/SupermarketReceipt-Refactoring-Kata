namespace SupermarketReceipt.Models;

public class ProductDiscount(
    double productUnitPrice,
    double productQuantity,
    SpecialOfferType offerType,
    double discountValue)
{
    public double DiscountAmountV2 => GetDiscountAmount();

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

    private double GetDiscountAmount() => offerType switch
    {
        SpecialOfferType.PercentageDiscount => GetPercentageDiscount(),
        SpecialOfferType.ThreeForTwo => GetThreeForTwoDiscount(),
        SpecialOfferType.TwoForAmount => GetItemsForAmount(),
        SpecialOfferType.FiveForAmount => GetItemsForAmount(),
        _ => 0
    };

    private double GetItemsForAmount()
    {
        if (offerType == SpecialOfferType.TwoForAmount && productQuantity < 2) return 0;
        if (offerType == SpecialOfferType.FiveForAmount && productQuantity < 5) return 0;

        var bundleSize = BundleSize();
        var quantityAsInt = (int)productQuantity;

        var bundles = quantityAsInt / bundleSize;
        var remainder = quantityAsInt % bundleSize;

        var normalTotal = productUnitPrice * productQuantity;
        var offerTotal = discountValue * bundles + productUnitPrice * remainder;

        return -(normalTotal - offerTotal);
    }

    private double GetThreeForTwoDiscount()
    {
        if (productQuantity <= 2) return 0;

        var bundleSize = BundleSize();
        var quantityAsInt = (int)productQuantity;

        var bundles = quantityAsInt / bundleSize;
        var remainder = quantityAsInt % bundleSize;

        var normalTotal = productUnitPrice * productQuantity;
        var offerTotal = productUnitPrice * (bundles * 2 + remainder);

        return -(normalTotal - offerTotal);
    }

    private double GetPercentageDiscount() =>
        -(productQuantity * productUnitPrice * discountValue / 100.0);

    private int BundleSize() => offerType switch
    {
        SpecialOfferType.ThreeForTwo => 3,
        SpecialOfferType.TwoForAmount => 2,
        SpecialOfferType.FiveForAmount => 5,
        _ => 1
    };
}