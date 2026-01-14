namespace SupermarketReceipt.Models;

public enum ProductUnit
{
    Kilo,
    Each
}

public record Product(string Name, ProductUnit Unit);

public record ProductQuantity(Product Product, double Quantity);

