using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesInventoryMVC.Models
{
    public class Purchase
    {
        [Key]
        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public int SupplierID { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; }
    }

    public class PurchaseDetail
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
        public virtual Purchase Purchase { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
}