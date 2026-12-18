using e_comm.Models;

namespace e_comm.Pricing
{
    public static class PromoRules
    {
        public const int QuantityThreshold = 3;
        public const decimal QuantityDiscountPercent = 10m;

        public static decimal GetLineDiscount(Product product,int quantity)
        {
            var lineTotal = product.Price * quantity;

            var quantityPercent = quantity >= QuantityThreshold ? QuantityDiscountPercent : 0m;

            var categoryPercent = product.ProductCategories
                .Where(pc => pc.IsPrimary)
                .Select(pc => pc.Category?.PromoPercent ?? 0m)
                .DefaultIfEmpty(0m)
                .Max();

            var bestPercent = Math.Max(quantityPercent, categoryPercent);
            return Math.Round(lineTotal * bestPercent / 100m, 2, MidpointRounding.AwayFromZero);
        }
    }
}
