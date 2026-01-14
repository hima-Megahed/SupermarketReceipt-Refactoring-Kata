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

    public override bool Equals(object obj)
    {
        var product = obj as Product;
        return product != null &&
               Name == product.Name &&
               Unit == product.Unit;
    }

    public override int GetHashCode()
    {
        var hashCode = -1996304355;
        hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Name);
        hashCode = hashCode * -1521134295 + Unit.GetHashCode();
        return hashCode;
    }
}

public class ProductQuantity(Product product, double weight)
{
    public Product Product { get; } = product;
    public double Quantity { get; } = weight;
}

