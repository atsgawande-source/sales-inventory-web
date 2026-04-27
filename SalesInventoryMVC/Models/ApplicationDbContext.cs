using Microsoft.EntityFrameworkCore;

namespace SalesInventoryMVC.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<Sms> Sms { get; set; }
        public DbSet<LedgerBook> LedgerBooks { get; set; }
        public DbSet<SupplierLedgerBook> SupplierLedgerBooks { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
    }
}