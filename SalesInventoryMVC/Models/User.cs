using System.ComponentModel.DataAnnotations;

namespace SalesInventoryMVC.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string UserID { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string UserType { get; set; }

        public bool Active { get; set; } = true;
    }
}