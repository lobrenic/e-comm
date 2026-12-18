using e_comm.Cart;
using e_comm.Models;
using e_comm.Pricing;

namespace e_comm.ViewModels
{
    public class CheckoutViewModel
    {
        public ShoppingCart Cart { get; set; } = new();
        public PriceBreakdown Price { get; set; } = new();
        public ShippingMethod ShippingMethod { get; set; } = ShippingMethod.Standard;
    }
}
