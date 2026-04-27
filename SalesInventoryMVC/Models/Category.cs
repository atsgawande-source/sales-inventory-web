using System.ComponentModel.DataAnnotations;

namespace SalesInventoryMVC.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CategoryName { get; set; }
    }

    public class SubCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SubCategoryName { get; set; }

        public string CategoryName { get; set; }
    }
}