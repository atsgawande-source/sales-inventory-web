using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesInventoryMVC.Models
{
    public class LedgerBook
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public string Name { get; set; }

        public string LedgerNo { get; set; }

        public string Label { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Debit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Credit { get; set; }

        public string PartyID { get; set; }
    }

    public class SupplierLedgerBook
    {
        [Key]
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public string Name { get; set; }

        public string LedgerNo { get; set; }

        public string Label { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Debit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Credit { get; set; }

        public string PartyID { get; set; }
    }
}