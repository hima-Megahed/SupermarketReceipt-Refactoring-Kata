namespace SupermarketReceipt.Models;

public class Discount
{
    public string Description;
    public double DiscountAmount;
    public double DiscountValue;
    public SpecialOfferType OfferType;
    public Product Product;

    public Discount(Product product, string description, double discountAmount)
    {
        Product = product;
        DiscountAmount = discountAmount;
        Description = description;
    }

    public Discount(Product product, double discountAmount, SpecialOfferType offerType, double discountValue)
    {
        DiscountValue = discountValue;
        Product = product;
        DiscountAmount = discountAmount;
        OfferType = offerType;
    }

    public string Descriptionv1 => GetDiscountDescription();

    private string GetDiscountDescription() =>
        OfferType switch
        {
            SpecialOfferType.PercentageDiscount => $"{DiscountValue}% off",
            SpecialOfferType.ThreeForTwo => "3 for 2",
            SpecialOfferType.TwoForAmount => $"2 for {DiscountValue:N2}",
            SpecialOfferType.FiveForAmount => $"5 for {DiscountValue:N2}",
            _ => string.Empty
        };
}