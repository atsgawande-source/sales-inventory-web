using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesInventoryMVC.Models
{
    public class Product
    {
        [Key]
        public int PID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; }

        [Required]
        public string ProductName { get; set; }

        public string Category { get; set; }

        public string SubCategory { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VAT { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = 0;

        public int ReorderPoint { get; set; }

        public int OpeningStock { get; set; }

        public string Features { get; set; }

        public virtual ICollection<ProductImage> ProductImages { get; set; }
    }

    public class ProductImage
    {
        [Key]
        public int Id { get; set; }

        public int ProductID { get; set; }

        public byte[] Photo { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
}