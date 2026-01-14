using System.Collections.Generic;
using System.Linq;

namespace SupermarketReceipt.Models;

public record ReceiptItem(Product Product, double Quantity, double Price)
{
    public double TotalPrice => Quantity * Price;
}

public class Receipt
{
    private readonly List<Discount> _discounts = [];
    private readonly List<ReceiptItem> _receiptItems = [];

    public double GetTotalPrice() =>
        _receiptItems.Sum(item => item.TotalPrice) + _discounts.Sum(discount => discount.DiscountAmount);

    public void AddProduct(Product product, double quantity, double price) =>
        _receiptItems.Add(new ReceiptItem(product, quantity, price));

    public IReadOnlyList<ReceiptItem> GetItems() => _receiptItems.AsReadOnly();

    public void AddDiscount(Discount discount) => _discounts.Add(discount);

    public IReadOnlyList<Discount> GetDiscounts() => _discounts.AsReadOnly();
}