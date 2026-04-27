using System.ComponentModel.DataAnnotations;

namespace SalesInventoryWeb.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        // Add other fields as needed
    }

    public class Customer
    {
        public int Id { get; set; }
        [Required]
        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        // Add more fields
    }

    public class Sale
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        // Items
    }
}