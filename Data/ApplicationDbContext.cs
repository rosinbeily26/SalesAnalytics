using Microsoft.EntityFrameworkCore;
using SalesAnalytics.Data.Entities;

namespace SalesAnalytics.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Region> Regions => Set<Region>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<RefreshLog> RefreshLogs => Set<RefreshLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(e => e.ShippingCost)
                      .HasPrecision(18, 2);

                entity.Property(e => e.OrderCode)
                      .IsRequired();
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(e => e.UnitPrice)
                      .HasPrecision(18, 2);

                entity.Property(e => e.Discount)
                      .HasPrecision(5, 2);
            });

          

            modelBuilder.Entity<Product>()
                .HasIndex(x => x.ProductCode)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(x => x.CustomerCode)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(x => x.OrderCode)
                .IsUnique();

           

            modelBuilder.Entity<Category>()
                .Property(x => x.Name)
                .IsRequired();

            modelBuilder.Entity<Region>()
                .Property(x => x.Name)
                .IsRequired();
        }
    }
}
