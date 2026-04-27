using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesInventoryMVC.Models
{
    public class Sale
    {
        [Key]
        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public int CustomerID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public virtual ICollection<SaleDetail> SaleDetails { get; set; }
    }

    public class SaleDetail
    {
        [Key]
        public int Id { get; set; }

        public string InvoiceNo { get; set; }

        public int ProductID { get; set; }

        public int Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [ForeignKey("InvoiceNo")]
        public virtual Sale Sale { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
}