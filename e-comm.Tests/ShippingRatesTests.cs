using e_comm.Models;
using e_comm.Pricing;

namespace e_comm.Tests
{
    public class ShippingRatesTests
    {
        public static TheoryData<decimal, decimal> StandardBoundaries => new()
        {
            { 0m, 4.99m },
            { 49.99m, 4.99m },
            { 50.00m, 0m },
            { 50.01m, 0m }
        };

        [Theory]
        [MemberData(nameof(StandardBoundaries))]
        public void GetCost_Standard_FreeFromThreshold(decimal amount, decimal expected)
        {
            Assert.Equal(expected, ShippingRates.GetCost(ShippingMethod.Standard, amount));
        }

        public static TheoryData<decimal> Amounts => new() { 0m, 10m, 49.99m, 50m, 500m };

        [Theory]
        [MemberData(nameof(Amounts))]
        public void GetCost_Pickup_IsAlwaysFree(decimal amount)
        {
            Assert.Equal(0m, ShippingRates.GetCost(ShippingMethod.Pickup, amount));
        }

        [Theory]
        [MemberData(nameof(Amounts))]
        public void GetCost_Express_IsAlwaysTheSamePrice(decimal amount)
        {
            Assert.Equal(9.99m, ShippingRates.GetCost(ShippingMethod.Express, amount));
        }

        [Fact]
        public void GetCost_UnknownMethod_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => ShippingRates.GetCost((ShippingMethod)99, 10m));
        }
    }
}