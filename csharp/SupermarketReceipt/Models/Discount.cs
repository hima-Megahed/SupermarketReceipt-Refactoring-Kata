using System;

namespace SupermarketReceipt.Models;

public class Discount
{
    public Product Product;
    public double DiscountAmount;
    public SpecialOfferType OfferType;
    public string Description;
    public string Descriptionv1 => GetDiscountDescription();
    public double DiscountValue;

    public Discount(Product product, string description, double discountAmount)
    {
        Product = product;
        DiscountAmount = discountAmount;
        Description = description;
    }
    
    public Discount(Product product, string description, double discountAmount, SpecialOfferType offerType,  double discountValue)
    {
        DiscountValue = discountValue;
        Product = product;
        DiscountAmount = discountAmount;
        OfferType = offerType;
        Description = description;
    }
    
    private string GetDiscountDescription()
    {
        switch (OfferType)
        {
            case SpecialOfferType.ThreeForTwo:
                return string.Empty;
            case SpecialOfferType.TenPercentDiscount:
                return $"{DiscountValue}% off";
            case SpecialOfferType.TwoForAmount:
                return string.Empty;
            case SpecialOfferType.FiveForAmount:
                return string.Empty;
            default:
                return string.Empty;
        }
    }
}