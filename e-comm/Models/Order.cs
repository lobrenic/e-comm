

namespace e_comm.Models
{
    public class Order
    {
        public int Id {  get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "New";

        public decimal Total { get; set; }

        public ICollection<OrderItem> Items { get; set; }
            = new List<OrderItem>();

        public Order(int id,decimal total)
        {
            Id = id;
            Total = total;
        }
    }
}
