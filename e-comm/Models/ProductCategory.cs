namespace e_comm.Models
{
    public class ProductCategory
    {
        public int ProductId {  get; set; }
        public Product? Product { get; set; }

        public int CategoryId {  get; set; }
        public Category? Category { get; set; }

        public bool IsPrimary {  get; set; }

        public ProductCategory(int productId, int categoryId, bool isPrimary)
        {
            ProductId = productId;
            CategoryId = categoryId;
            IsPrimary = isPrimary;
        }
    }
}
