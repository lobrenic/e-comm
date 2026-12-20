using e_comm.Models;
using e_comm.Pricing;

namespace e_comm.Tests
{
    public class PriceCalculatorTests
    {
        private static PriceBreakdown Calculate(
            PricedLine[] lines,
            Coupon? coupon = null,
            ShippingMethod shipping = ShippingMethod.Standard)
        {
            return PriceCalculator.Calculate(lines, coupon, shipping, TestData.Now);
        }

        [Fact]
        public void Calculate_YogaMat_AppliesCategoryPromo()
        {
            var lines = new[] { new PricedLine(TestData.YogaMat(), 1) };

            var result = Calculate(lines);

            Assert.Equal(22.00m, result.Subtotal);
            Assert.Equal(3.30m, result.DiscountAmount);
            Assert.Equal(4.99m, result.ShippingCost);
            Assert.Equal(23.69m, result.Total);
        }

        public static TheoryData<ShippingMethod, decimal> YogaMatTotals => new()
        {
            { ShippingMethod.Standard, 23.69m },
            { ShippingMethod.Express, 28.69m },
            { ShippingMethod.Pickup, 18.70m }
        };

        [Theory]
        [MemberData(nameof(YogaMatTotals))]
        public void Calculate_YogaMat_TotalDependsOnShippingMethod(ShippingMethod shipping, decimal expectedTotal)
        {
            var lines = new[] { new PricedLine(TestData.YogaMat(), 1) };

            var result = Calculate(lines, shipping: shipping);

            Assert.Equal(expectedTotal, result.Total);
        }

        [Fact]
        public void Calculate_FitnessTracker_PrimaryCategoryDecides_NoPromo()
        {
            var lines = new[] { new PricedLine(TestData.FitnessTracker(), 1) };

            var result = Calculate(lines);

            Assert.Equal(0m, result.DiscountAmount);
            Assert.Equal(4.99m, result.ShippingCost);
            Assert.Equal(54.98m, result.Total);
        }

        [Fact]
        public void Calculate_ThreeSmartphoneStands_AppliesQuantityDiscount()
        {
            var lines = new[] { new PricedLine(TestData.SmartphoneStand(), 3) };

            var result = Calculate(lines);

            Assert.Equal(59.97m, result.Subtotal);
            Assert.Equal(6.00m, result.DiscountAmount);
            Assert.Equal(0m, result.ShippingCost);
            Assert.Equal(53.97m, result.Total);
        }

        [Fact]
        public void Calculate_ThreeWaterBottles_BestPromoWins_NotTheSum()
        {
            var lines = new[] { new PricedLine(TestData.WaterBottle(), 3) };

            var result = Calculate(lines);

            Assert.Equal(7.88m, result.DiscountAmount);
            Assert.Equal(4.99m, result.ShippingCost);
            Assert.Equal(49.61m, result.Total);
        }

        [Fact]
        public void Calculate_CouponWorseThanPromo_PromoIsUsedAndMessageExplains()
        {
            var lines = new[] { new PricedLine(TestData.YogaMat(), 1) };

            var result = Calculate(lines, TestData.Welcome10());

            Assert.Equal(3.30m, result.DiscountAmount);
            Assert.Null(result.CouponCode);
            Assert.NotNull(result.CouponMessage);
            Assert.Equal(23.69m, result.Total);
        }

        [Fact]
        public void Calculate_LampAndBlanket_WithoutCoupon_ShippingIsFree()
        {
            var lines = new[]
            {
                new PricedLine(TestData.DeskLamp(), 1),
                new PricedLine(TestData.ThrowBlanket(), 1)
            };

            var result = Calculate(lines);

            Assert.Equal(54.89m, result.Subtotal);
            Assert.Equal(0m, result.ShippingCost);
            Assert.Equal(54.89m, result.Total);
        }

        [Fact]
        public void Calculate_LampAndBlanket_CouponPushesAmountBelowFreeShippingThreshold()
        {
            var lines = new[]
            {
                new PricedLine(TestData.DeskLamp(), 1),
                new PricedLine(TestData.ThrowBlanket(), 1)
            };

            var result = Calculate(lines, TestData.Welcome10());

            Assert.Equal("WELCOME10", result.CouponCode);
            Assert.Equal(5.49m, result.DiscountAmount);
            Assert.Equal(4.99m, result.ShippingCost);
            Assert.Equal(54.39m, result.Total);
        }

        [Fact]
        public void Calculate_FixedCoupon_AboveMinimum_IsApplied()
        {
            var lines = new[] { new PricedLine(TestData.CoffeeMaker(), 1) };

            var result = Calculate(lines, TestData.Save5());

            Assert.Equal(5.00m, result.DiscountAmount);
            Assert.Equal(0m, result.ShippingCost);
            Assert.Equal(54.00m, result.Total);
        }

        [Fact]
        public void Calculate_FixedCoupon_BelowMinimum_IsRejectedWithMessage()
        {
            var lines = new[] { new PricedLine(TestData.ScentedCandle(), 1) };

            var result = Calculate(lines, TestData.Save5());

            Assert.Contains("minimum", result.CouponMessage);
            Assert.Equal(0m, result.DiscountAmount);
            Assert.Null(result.CouponCode);
            Assert.Equal(17.98m, result.Total);
        }

        [Fact]
        public void Calculate_ExpiredCoupon_IsRejected()
        {
            var lines = new[] { new PricedLine(TestData.CoffeeMaker(), 1) };

            var result = Calculate(lines, TestData.Old2020());

            Assert.Contains("expired", result.CouponMessage);
            Assert.Equal(0m, result.DiscountAmount);
            Assert.Equal(59.00m, result.Total);
        }

        [Fact]
        public void Calculate_UsedUpCoupon_IsRejected()
        {
            var lines = new[] { new PricedLine(TestData.CoffeeMaker(), 1) };

            var result = Calculate(lines, TestData.Once(timesUsed: 1));

            Assert.Contains("used up", result.CouponMessage);
            Assert.Equal(0m, result.DiscountAmount);
        }

        [Fact]
        public void Calculate_SingleUseCoupon_FirstUse_IsApplied()
        {
            var lines = new[] { new PricedLine(TestData.CoffeeMaker(), 1) };

            var result = Calculate(lines, TestData.Once());

            Assert.Equal(8.85m, result.DiscountAmount);
            Assert.Equal(50.15m, result.Total);
        }

        [Fact]
        public void Calculate_FixedCouponLargerThanCart_DiscountIsCappedAtSubtotal()
        {
            var lines = new[] { new PricedLine(TestData.ScentedCandle(), 1) };

            var result = Calculate(lines, TestData.BigFixed());

            Assert.Equal(12.99m, result.DiscountAmount);
            Assert.True(result.Total >= 0m);
            Assert.Equal(4.99m, result.Total);
        }
    }
}