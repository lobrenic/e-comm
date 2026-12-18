namespace e_comm.Models
{
    public class Category
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public decimal PromoPercent { get; set; }
        public ICollection<ProductCategory> ProductCategories { get; set; }
            =new List<ProductCategory>();
        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
