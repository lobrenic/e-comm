using e_comm.Models;
using System.Reflection.Metadata.Ecma335;

namespace e_comm.Pricing
{
    public static class PriceCalculator
    {
        public static PriceBreakdown Calculate(
            IEnumerable<PricedLine> lines,
            Coupon? coupon,
            ShippingMethod shippingMethod,
            DateTime utcNow)
        {
            var lineList=lines.ToList();

            var subtotal = lineList.Sum(l => l.Product.Price * l.Quantity);
            var promoDiscount = lineList.Sum(l => PromoRules.GetLineDiscount(l.Product, l.Quantity));

            var result = new PriceBreakdown { Subtotal = subtotal };

            var couponDiscount = 0m;
            if (coupon != null)
            {
                var problem = coupon.GetProblem(subtotal, utcNow);
                if (problem == null)
                    couponDiscount = coupon.CalculateDiscount(subtotal);
                else
                    result.CouponMessage = problem;
            }
            if(coupon!=null && couponDiscount > promoDiscount)
            {
                result.DiscountAmount = couponDiscount;
                result.DiscountLabel = $"coupon {coupon.Code}";
                result.CouponCode = coupon.Code;
            }
            else
            {
                result.DiscountAmount = promoDiscount;
                result.DiscountLabel = promoDiscount > 0 ? "promotions" : string.Empty;

                if (coupon != null && result.CouponMessage == null)
                    result.CouponMessage = "A better promotion is already applied, so the coupon was not used.";

            }
            result.ShippingCost = ShippingRates.GetCost(shippingMethod, subtotal - result.DiscountAmount);
            return result;
        }
         
    
    }
}
