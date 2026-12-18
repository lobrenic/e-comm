using e_comm.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace e_comm.Data

{
    public class AppDbContext:IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ProductCategory>()
                .HasKey(pc => new {pc.ProductId, pc.CategoryId});

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.Total)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Order>().HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Product>()
                .Property(p => p.Stock)
                .IsConcurrencyToken();
            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasConversion<string>();
            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .IsConcurrencyToken();
            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.Property(c => c.Type).HasConversion<string>();
                entity.Property(c => c.Value).HasPrecision(18, 2);
                entity.Property(c => c.MinimumSubtotal).HasPrecision(18, 2);
                entity.Property(c => c.Code).HasMaxLength(50);
                entity.Property(c => c.TimesUsed).IsConcurrencyToken();
                entity.HasIndex(c => c.Code).IsUnique();
            });
            modelBuilder.Entity<Category>()
                .Property(c => c.PromoPercent)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.Subtotal).HasPrecision(18, 2);
                entity.Property(o => o.DiscountAmount).HasPrecision(18, 2);
                entity.Property(o => o.ShippingCost).HasPrecision(18, 2);
                entity.Property(o => o.ShippingMethod).HasConversion<string>();
            });
            SeedData(modelBuilder);
        }
        private static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category(1, "Electronics"),
                new Category(2, "Home"),
                new Category(3, "Sports") { PromoPercent=15m},
                new Category(4, "Gifts"));

            modelBuilder.Entity<Product>().HasData(
                new Product(1, "Wireless Headphones", "Over-ear Bluetooth headphones", 89.99m, 25),
                new Product(2, "Smartphone Stand", "Adjustable aluminum stand", 19.99m, 60),
                new Product(3, "USB-C Charger", "65W fast charger", 34.50m, 40),
                new Product(4, "Desk Lamp", "LED lamp with dimmer", 29.99m, 30),
                new Product(5, "Coffee Maker", "Drip coffee maker, 12 cups", 59.00m, 15),
                new Product(6, "Throw Blanket", "Soft fleece blanket", 24.90m, 50),
                new Product(7, "Yoga Mat", "Non-slip, 6mm", 22.00m, 45),
                new Product(8, "Dumbbell Set", "Two 5kg dumbbells", 39.99m, 20),
                new Product(9, "Water Bottle", "Insulated steel, 750ml", 17.50m, 80),
                new Product(10, "Fitness Tracker", "Heart rate and sleep tracking", 49.99m, 35),
                new Product(11, "Gift Box", "Assorted snacks gift box", 27.00m, 25),
                new Product(12, "Scented Candle", "Soy candle, vanilla", 12.99m, 70)
            );

            modelBuilder.Entity<ProductCategory>().HasData(
                new ProductCategory(1, 1, true),
                new ProductCategory(2, 1, true),
                new ProductCategory(3, 1, true),
                new ProductCategory(4, 2, true),
                new ProductCategory(5, 2, true),
                new ProductCategory(6, 2, true),
                new ProductCategory(6, 4, false),
                new ProductCategory(7, 3, true),
                new ProductCategory(8, 3, true),
                new ProductCategory(9, 3, true),
                new ProductCategory(10, 1, true),
                new ProductCategory(10, 3, false),
                new ProductCategory(11, 4, true),
                new ProductCategory(12, 2, true),
                new ProductCategory(12, 4, false)
            );

            modelBuilder.Entity<Coupon>().HasData(
                new Coupon { Id = 1, Code = "WELCOME10", Type = CouponType.Percent, Value = 10m, MinimumSubtotal = 0m, IsActive = true },
                new Coupon { Id = 2, Code = "SAVE5", Type = CouponType.FixedAmount, Value = 5m, MinimumSubtotal = 30m, IsActive = true },
                new Coupon { Id = 3, Code = "OLD2020", Type = CouponType.Percent, Value = 20m, MinimumSubtotal = 0m, ExpiresAt = new DateTime(2020, 1, 1), IsActive = true },
                new Coupon { Id = 4, Code = "ONCE", Type = CouponType.Percent, Value = 15m, MinimumSubtotal = 0m, MaxUses = 1, IsActive = true }
            );
        }
    }

}
