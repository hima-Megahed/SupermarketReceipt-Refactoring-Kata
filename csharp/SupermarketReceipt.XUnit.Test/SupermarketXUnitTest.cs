using System.Collections.Generic;
using Xunit;
using Assert = Xunit.Assert;

namespace SupermarketReceipt.XUnit.Test
{
    public class SupermarketXUnitTest
    {
        [Fact]
        public void ItemInCartShouldEqualTotalPrice()
        {
            // ARRANGE
            SupermarketCatalog catalog = new FakeCatalog();
            var apples = new Product("apples", ProductUnit.Kilo);
            catalog.AddProduct(apples, 1.99);
            
            var cart = new ShoppingCart();
            cart.AddItemQuantity(apples, 2.5);

            var teller = new Teller(catalog);

            // ACT
            var receipt = teller.ChecksOutArticlesFrom(cart);

            // ASSERT
            Assert.Equal(4.975, receipt.GetTotalPrice());
            Assert.Equal(new List<Discount>(), receipt.GetDiscounts());
            Assert.Single(receipt.GetItems());
            var receiptItem = receipt.GetItems()[0];
            Assert.Equal(apples, receiptItem.Product);
            Assert.Equal(1.99, receiptItem.Price);
            Assert.Equal(2.5 * 1.99, receiptItem.TotalPrice);
            Assert.Equal(2.5, receiptItem.Quantity);
        }
        
        [Fact]
        public void ThreeItemsOfferInCartShouldEqualToTwoPrice()
        {
            // ARRANGE
            SupermarketCatalog catalog = new FakeCatalog();
            var toothbrush = new Product("toothbrush", ProductUnit.Each);
            catalog.AddProduct(toothbrush, 0.99);
            
            var cart = new ShoppingCart();
            cart.AddItemQuantity(toothbrush, 6);

            var teller = new Teller(catalog);
            teller.AddSpecialOffer(SpecialOfferType.ThreeForTwo, toothbrush, 0);
            // ACT
            var receipt = teller.ChecksOutArticlesFrom(cart);

            // ASSERT
            Assert.Equal(3.96, receipt.GetTotalPrice());
            Assert.NotEmpty(receipt.GetDiscounts());
            Assert.Single(receipt.GetItems());
            var receiptItem = receipt.GetItems()[0];
            Assert.Equal(toothbrush, receiptItem.Product);
            Assert.Equal(0.99, receiptItem.Price);
        }
    }
}