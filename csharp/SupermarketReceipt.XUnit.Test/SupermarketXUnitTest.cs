using SupermarketReceipt.Models;
using Assert = Xunit.Assert;

namespace SupermarketReceipt.XUnit.Test
{
    public class SupermarketXUnitTest
    {
        [Fact]
        public void ItemInCartShouldEqualTotalPrice()
        {
            // ARRANGE
            ISupermarketCatalog catalog = new SupermarketCatalog();
            var apples = new Product("apples", ProductUnit.Kilo);
            var applesCatalogItem = catalog.AddProduct(apples, 1.99);

            var cart = new ShoppingCart();
            cart.AddProduct(apples, 2.5);
            cart.AddProductV2(applesCatalogItem, 2.5);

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
            ISupermarketCatalog catalog = new SupermarketCatalog();
            var toothBrush = new Product("toothbrush", ProductUnit.Each);
            var toothBrushCatalogItem = catalog.AddProduct(toothBrush, 0.99);

            var cart = new ShoppingCart();
            cart.AddProduct(toothBrush, 6);
            cart.AddProductV2(toothBrushCatalogItem, 6);


            var teller = new Teller(catalog);
            teller.AddSpecialOffer(SpecialOfferType.ThreeForTwo, toothBrush, 0);
            // ACT
            var receipt = teller.ChecksOutArticlesFrom(cart);

            // ASSERT
            Assert.Equal(3.96, receipt.GetTotalPrice());
            Assert.NotEmpty(receipt.GetDiscounts());
            Assert.Single(receipt.GetItems());
            var receiptItem = receipt.GetItems()[0];
            Assert.Equal(toothBrush, receiptItem.Product);
            Assert.Equal(0.99, receiptItem.Price);
            Assert.Equal("3 for 2", receipt.GetDiscounts().First().Description);
        }

        [Fact]
        public void TenPercentDiscount()
        {
            // ARRANGE
            ISupermarketCatalog catalog = new SupermarketCatalog();
            var rice = new Product("rice", ProductUnit.Each);
            var riceCatalogItem = catalog.AddProduct(rice, 2.49);

            var cart = new ShoppingCart();
            cart.AddProduct(rice, 3);
            cart.AddProductV2(riceCatalogItem, 3);

            var teller = new Teller(catalog);
            teller.AddSpecialOffer(SpecialOfferType.PercentageDiscount, rice, 10.0);

            // ACT
            var receipt = teller.ChecksOutArticlesFrom(cart);

            // ASSERT
            Assert.Equal(6.723, Math.Round(receipt.GetTotalPrice(), 3));
            Assert.NotEmpty(receipt.GetDiscounts());
            Assert.Single(receipt.GetItems());
            var receiptItem = receipt.GetItems()[0];
            Assert.Equal(rice, receiptItem.Product);
            Assert.Equal("10% off", receipt.GetDiscounts().First().Description);
        }

        [Fact]
        public void TwentyPercentDiscount()
        {
            // ARRANGE
            ISupermarketCatalog catalog = new SupermarketCatalog();
            var apples = new Product("apples", ProductUnit.Kilo);
            var applesCatalogItem = catalog.AddProduct(apples, 1.99);

            var cart = new ShoppingCart();
            cart.AddProduct(apples, 2.5);
            cart.AddProductV2(applesCatalogItem, 2.5);

            var teller = new Teller(catalog);
            teller.AddSpecialOffer(SpecialOfferType.PercentageDiscount, apples, 20.0);

            // ACT
            var receipt = teller.ChecksOutArticlesFrom(cart);

            // ASSERT
            Assert.Equal(3.980, Math.Round(receipt.GetTotalPrice(), 3));
            Assert.NotEmpty(receipt.GetDiscounts());
            Assert.Single(receipt.GetItems());
            var receiptItem = receipt.GetItems()[0];
            Assert.Equal(apples, receiptItem.Product);
            Assert.Equal("20% off", receipt.GetDiscounts().First().Description);
        }

        [Fact]
        public void FiveItemsOfferInCartShouldEqualtoAmount()
        {
            // ARRANGE
            ISupermarketCatalog catalog = new SupermarketCatalog();
            var toothPaste = new Product("toothpaste", ProductUnit.Each);
            var toothPasteCatalogItem = catalog.AddProduct(toothPaste, 1.79);

            var cart = new ShoppingCart();
            cart.AddProduct(toothPaste, 11);
            cart.AddProductV2(toothPasteCatalogItem, 11);

            var teller = new Teller(catalog);
            teller.AddSpecialOffer(SpecialOfferType.FiveForAmount, toothPaste, 7.49);

            // ACT
            var receipt = teller.ChecksOutArticlesFrom(cart);

            // ASSERT
            Assert.Equal(16.770, Math.Round(receipt.GetTotalPrice(), 3));
            Assert.NotEmpty(receipt.GetDiscounts());
            Assert.Single(receipt.GetItems());
            var receiptItem = receipt.GetItems()[0];
            Assert.Equal(toothPaste, receiptItem.Product);
            Assert.Equal("5 for 7.49", receipt.GetDiscounts().First().Description);
        }

        [Fact]
        public void TwoItemsOfferInCartShouldEqualtoAmount()
        {
            // ARRANGE
            ISupermarketCatalog catalog = new SupermarketCatalog();
            var cherryTomato = new Product("cherryTomato", ProductUnit.Each);
            var cherryTomatoCatalogItem = catalog.AddProduct(cherryTomato, 0.69);

            var cart = new ShoppingCart();
            cart.AddProduct(cherryTomato, 5);
            cart.AddProduct(cherryTomato, 2);
            cart.AddProductV2(cherryTomatoCatalogItem, 5);
            cart.AddProductV2(cherryTomatoCatalogItem, 2);

            var teller = new Teller(catalog);
            teller.AddSpecialOffer(SpecialOfferType.TwoForAmount, cherryTomato, 0.99);

            // ACT
            var receipt = teller.ChecksOutArticlesFrom(cart);

            // ASSERT
            Assert.Equal(3.660, Math.Round(receipt.GetTotalPrice(), 3));
            Assert.NotEmpty(receipt.GetDiscounts());
            Assert.True(receipt.GetItems().Count == 2);
            var receiptItem = receipt.GetItems()[0];
            Assert.Equal(cherryTomato, receiptItem.Product);
            Assert.Equal("2 for 0.99", receipt.GetDiscounts().First().Description);
        }
    }
}