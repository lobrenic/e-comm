

namespace e_comm.Models
{
    public class Order
    {
        public int Id {  get; set; }
        public DateTime CreatedAt { get; set; }

        public string Status { get; set; }

        public decimal Total { get; set; }

        public string UserId { get; set; }
        public ApplicationUser? User {  get; set; }

        public ICollection<OrderItem> Items { get; set; }
            = new List<OrderItem>();

        public Order(int id, DateTime createdAt, string status, decimal total, string userId)
        {
            Id = id;
            CreatedAt = createdAt;
            Status = status;
            Total = total;
            UserId = userId;
        }
    }
}
