

namespace e_comm.Models
{
    public class Order
    {
        public int Id {  get; set; }
        public DateTime CreatedAt { get; set; }

        public OrderStatus Status { get; set; }

        public decimal Total { get; set; }

        public string UserId { get; set; }
        public ApplicationUser? User {  get; set; }

        public ICollection<OrderItem> Items { get; set; }
            = new List<OrderItem>();
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? CouponCode { get; set; }
        public ShippingMethod ShippingMethod { get; set; }
        public decimal ShippingCost { get; set; }
        public Order(int id, DateTime createdAt, OrderStatus status, decimal total, string userId)
        {
            Id = id;
            CreatedAt = createdAt;
            Status = status;
            Total = total;
            UserId = userId;
        }
    }
}
