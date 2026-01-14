namespace SupermarketReceipt.Models;

public enum SpecialOfferType
{
    ThreeForTwo,
    PercentageDiscount,
    TwoForAmount,
    FiveForAmount
}

public record Offer(SpecialOfferType OfferType, double Argument);