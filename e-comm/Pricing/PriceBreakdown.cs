namespace e_comm.Pricing
{
    public class PriceBreakdown
    {
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public string DiscountLabel { get; set; } = string.Empty;
        public string? CouponCode { get; set; }
        public string? CouponMessage { get; set; }
        public decimal ShippingCost { get; set; }

        public decimal Total => Subtotal - DiscountAmount + ShippingCost;
    }
}
