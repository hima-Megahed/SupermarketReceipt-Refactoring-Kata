using System.Collections.Generic;

namespace SupermarketReceipt;

public enum ProductUnit
{
    Kilo,
    Each
}

public class Product
{
    public Product(string name, ProductUnit unit)
    {
        Name = name;
        Unit = unit;
    }

    public string Name { get; }
    public ProductUnit Unit { get; }
}

public record ProductQuantity(Product Product, double Quantity);

