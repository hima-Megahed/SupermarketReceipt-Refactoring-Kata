using System.Collections.Generic;

namespace SupermarketReceipt;

public enum ProductUnit
{
    Kilo,
    Each
}

public class Product(string name, ProductUnit unit)
{
    public string Name { get; } = name;
    public ProductUnit Unit { get; } = unit;
}

public record ProductQuantity(Product Product, double Quantity);

