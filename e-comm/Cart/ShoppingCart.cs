namespace e_comm.Cart
{
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal Total=>Items.Sum(i=>i.Total);
        public int ItemCount => Items.Sum(i => i.Quantity);

        public void AddItem(int productId,string name,decimal price, int quantity)
        {
            var existing=Items.FirstOrDefault(i=>i.ProductId==productId);
            if(existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                Items.Add(new CartItem
                {
                    ProductId = productId,
                    Name = name,
                    Price = price,
                    Quantity = quantity
                });
                
            }
        }
        public void RemoveItem(int productId)
        {
            Items.RemoveAll(i=>i.ProductId == productId);
        }

        public void UpdateQuantity(int productId,int quantity)
        {
            if (quantity < 0)
            {
                RemoveItem(productId);
                return;
            }
            var existing=Items.FirstOrDefault(i=>i.ProductId==productId);
            if(existing != null)
            {
                existing.Quantity = quantity;
            }
        }

    }
}
