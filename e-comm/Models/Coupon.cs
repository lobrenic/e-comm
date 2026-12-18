namespace e_comm.Models
{
    public class Coupon
    {
        public int Id {  get; set; }
        public string Code { get; set; } = string.Empty;
        public CouponType Type { get; set; }
        public decimal Value { get; set; }
        public decimal MinimumSubtotal { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public int? MaxUses { get; set; }
        public int TimesUsed { get; set; }
        public bool IsActive { get; set; }
        public string? GetProblem(decimal subtotal, DateTime utcNow)
        {
            if (!IsActive)
            {
                return "This coupon is not active.";
            }

            if (ExpiresAt != null && ExpiresAt < utcNow)
            {
                return "This coupon has expired.";
            }

            if (MaxUses != null && TimesUsed >= MaxUses)
            {
                return "This coupon has been used up.";
            }

            if (subtotal < MinimumSubtotal)
            {
                return $"This coupon requires a minimum order of {MinimumSubtotal:0.00}.";
            }

            return null;
        }
        public decimal CalculateDiscount(decimal subtotal)
        {
            var discount = Type == CouponType.Percent
                ? Math.Round(subtotal * Value / 100m, 2, MidpointRounding.AwayFromZero)
                : Value;

            return Math.Min(discount, subtotal);
        }

    }

}
