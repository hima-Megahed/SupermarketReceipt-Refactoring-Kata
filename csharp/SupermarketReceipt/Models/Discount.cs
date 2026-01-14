namespace SupermarketReceipt.Models;


public record Discount(Product Product, string Description, double DiscountAmount);