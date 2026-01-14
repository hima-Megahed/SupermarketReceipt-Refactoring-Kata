namespace SupermarketReceipt.Models;

public enum SpecialOfferType
{
    ThreeForTwo,
    PercentageDiscount,
    TwoForAmount,
    FiveForAmount
}

public record Offer(Product Product, SpecialOfferType OfferType, double Argument);