namespace SupermarketReceipt.Models;


//public record Discount(Product Product, string Description, double DiscountAmount);

public class Discount
{
    public Product Product;
    public double DiscountAmount;
    public SpecialOfferType OfferType;
    public string Description;

    public Discount(Product product, string description, double discountAmount)
    {
        Product = product;
        DiscountAmount = discountAmount;
        Description = description;
    }
}