using Microsoft.EntityFrameworkCore;

namespace SalesInventoryWeb.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        // Add other DbSets

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Seed sample data
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, ProductName = "Laptop", Quantity = 50, SellingPrice = 45000, PurchasePrice = 35000 },
                new Product { Id = 2, ProductName = "Mouse", Quantity = 200, SellingPrice = 250, PurchasePrice = 150 },
                new Product { Id = 3, ProductName = "Keyboard", Quantity = 150, SellingPrice = 800, PurchasePrice = 500 }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, CustomerName = "ABC Corp", Address = "Mumbai", Phone = "9876543210" },
                new Customer { Id = 2, CustomerName = "XYZ Ltd", Address = "Pune", Phone = "8765432109" }
            );

            modelBuilder.Entity<Sale>().HasData(
                new Sale { Id = 1, CustomerId = 1, SaleDate = DateTime.Parse("2026-01-15"), TotalAmount = 45000 },
                new Sale { Id = 2, CustomerId = 2, SaleDate = DateTime.Parse("2026-02-20"), TotalAmount = 25000 },
                new Sale { Id = 3, CustomerId = 1, SaleDate = DateTime.Parse("2026-03-10"), TotalAmount = 18000 }
            );
        }
    }
}