using e_comm.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace e_comm.Tests
{
    internal static class TestData
    {
        public static readonly DateTime Now = new(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);

        private static readonly Category Electronics = new(1, "Electronics");
        private static readonly Category Home = new(2, "Home");
        private static readonly Category Sports = new(3, "Sports") { PromoPercent = 15m };
        private static readonly Category Gifts = new(4, "Gifts");

        private static Product MakeProduct(
            int id,
            string name,
            decimal price,
            params(Category Category, bool IsPrimary)[] categories)
        {
            var product = new Product(id, name, "Test product", price, 100);

            foreach(var (category,isPrimary) in categories)
            {
                product.ProductCategories.Add(new ProductCategory(id, category.Id, isPrimary)
                {
                    Product = product,
                    Category = category
                });
                    
            }
            return product;
        }

        public static Product YogaMat() => MakeProduct(7, "Yoga Mat", 22.00m, (Sports, true));

        public static Product FitnessTracker() =>
            MakeProduct(10, "Fitness Tracker", 49.99m, (Electronics, true), (Sports, false));

        public static Product SmartphoneStand() =>
            MakeProduct(2, "Smartphone Stand", 19.99m, (Electronics, true));

        public static Product WaterBottle() => MakeProduct(9, "Water Bottle", 17.50m, (Sports, true));

        public static Product DeskLamp() => MakeProduct(4, "Desk Lamp", 29.99m, (Home, true));

        public static Product ThrowBlanket() =>
            MakeProduct(6, "Throw Blanket", 24.90m, (Home, true), (Gifts, false));

        public static Product CoffeeMaker() => MakeProduct(5, "Coffee Maker", 59.00m, (Home, true));

        public static Product ScentedCandle() =>
            MakeProduct(12, "Scented Candle", 12.99m, (Home, true), (Gifts, false));

        public static Coupon Welcome10() => new()
        {
            Id = 1,
            Code = "WELCOME10",
            Type = CouponType.Percent,
            Value = 10m,
            MinimumSubtotal = 0m,
            IsActive = true
        };

        public static Coupon Save5() => new()
        {
            Id = 2,
            Code = "SAVE5",
            Type = CouponType.FixedAmount,
            Value = 5m,
            MinimumSubtotal = 30m,
            IsActive = true
        };

        public static Coupon Old2020() => new()
        {
            Id = 3,
            Code = "OLD2020",
            Type = CouponType.Percent,
            Value = 20m,
            MinimumSubtotal = 0m,
            ExpiresAt = new DateTime(2020, 1, 1),
            IsActive = true
        };

        public static Coupon Once(int timesUsed = 0) => new()
        {
            Id = 4,
            Code = "ONCE",
            Type = CouponType.Percent,
            Value = 15m,
            MinimumSubtotal = 0m,
            MaxUses = 1,
            TimesUsed = timesUsed,
            IsActive = true
        };

        public static Coupon BigFixed() => new()
        {
            Id = 5,
            Code = "BIG",
            Type = CouponType.FixedAmount,
            Value = 50m,
            MinimumSubtotal = 0m,
            IsActive = true
        };
    }
}
