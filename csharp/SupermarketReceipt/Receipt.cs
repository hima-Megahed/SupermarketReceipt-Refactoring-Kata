using System.Collections.Generic;
using System.Linq;

namespace SupermarketReceipt;

public record ReceiptItem(Product Product, double Quantity, double Price, double TotalPrice);

public class Receipt
{
    private readonly List<Discount> _discounts = new();
    private readonly List<ReceiptItem> _items = new();

    public double GetTotalPrice() =>
        _items.Sum(item => item.TotalPrice) + _discounts.Sum(discount => discount.DiscountAmount);
    
    public void AddProduct(Product product, double quantity, double price, double totalPrice) => 
        _items.Add(new ReceiptItem(product, quantity, price, totalPrice));

    public List<ReceiptItem> GetItems()
    {
        return new List<ReceiptItem>(_items);
    }

    public void AddDiscount(Discount discount)
    {
        _discounts.Add(discount);
    }

    public List<Discount> GetDiscounts()
    {
        return _discounts;
    }
}

