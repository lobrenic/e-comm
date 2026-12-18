using e_comm.Cart;
using e_comm.Pricing;

namespace e_comm.ViewModels
{
    public class CartViewModel
    {
        public ShoppingCart Cart { get; set; } = new();
        public PriceBreakdown Price { get; set; } = new();
        public string? CouponCode { get; set; }
    }
}
