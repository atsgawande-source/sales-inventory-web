using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesInventoryMVC.Models
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }

        public int ProductID { get; set; }

        public int Qty { get; set; }

        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
}