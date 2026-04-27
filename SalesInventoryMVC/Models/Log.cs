using System;
using System.ComponentModel.DataAnnotations;

namespace SalesInventoryMVC.Models
{
    public class Log
    {
        [Key]
        public int Id { get; set; }

        public string UserID { get; set; }

        public DateTime Date { get; set; }

        public string Operation { get; set; }
    }
}