namespace e_comm.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description {  get; set; }
        public decimal Price { get; set;  }
        public int Stock {  get; set; }
        public ICollection<ProductCategory> ProductCategories { get; set; } 
            = new List<ProductCategory>();
        

        public Product(int id, string name, string description, decimal price, int stock)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
        }

    }
}
