using System.ComponentModel.DataAnnotations;

namespace SalesInventoryMVC.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public string Address { get; set; }

        public string ContactNo { get; set; }

        public string EmailID { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string ZipCode { get; set; }

        public string Gender { get; set; }

        public string Remarks { get; set; }

        public byte[] Photo { get; set; }
    }
}