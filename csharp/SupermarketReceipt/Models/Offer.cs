namespace SupermarketReceipt.Models;

public enum SpecialOfferType
{
    ThreeForTwo,
    TenPercentDiscount,
    TwoForAmount,
    FiveForAmount
}

public record Offer(SpecialOfferType OfferType, double Argument);