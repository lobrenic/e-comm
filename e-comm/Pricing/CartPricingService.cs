using e_comm.Cart;
using e_comm.Data;
using e_comm.Models;
using Microsoft.EntityFrameworkCore;

namespace e_comm.Pricing
{
    
        public record CartPricingResult(Dictionary<int, Product> Products, Coupon? Coupon, PriceBreakdown Price);

        public class CartPricingService
        {
            private readonly AppDbContext _context;
            public CartPricingService(AppDbContext context)
            {
                _context = context;
            }

            public async Task<CartPricingResult> PriceAsync(
                ShoppingCart cart,
                string? couponCode,
                ShippingMethod shippingMethod)
            {
                var productIds=cart.Items.Select(i=>i.ProductId)
                    .ToList();

                var products = await _context.Products
                    .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category)
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                Coupon? coupon = null;
                if (!string.IsNullOrWhiteSpace(couponCode))
                    coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == couponCode);
                var lines=cart.Items
                    .Where(i=>products.ContainsKey(i.ProductId))
                    .Select(i=> new PricedLine(products[i.ProductId],i.Quantity))
                    .ToList();

                var price = PriceCalculator.Calculate(lines, coupon, shippingMethod, DateTime.UtcNow);
                if (!string.IsNullOrWhiteSpace(couponCode) && coupon == null)
                    price.CouponMessage = "Coupon not found.";
                return new CartPricingResult(products, coupon, price);
            }
        }
    
}
