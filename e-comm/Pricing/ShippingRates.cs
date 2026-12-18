using e_comm.Models;

namespace e_comm.Pricing
{
    public static class ShippingRates
    {
        public const decimal FreeShippingThreshold = 50.00m;
        public const decimal StandardCost = 4.99m;
        public const decimal ExpressCost = 9.99m;

        public static decimal GetCost(ShippingMethod method, decimal amountAfterDiscount)
        {
            return method switch
            {
                ShippingMethod.Pickup => 0m,
                ShippingMethod.Standard => amountAfterDiscount >= FreeShippingThreshold ? 0m : StandardCost,
                ShippingMethod.Express => ExpressCost,
                _ => throw new ArgumentOutOfRangeException(nameof(method))
            };
        }
    }
}
