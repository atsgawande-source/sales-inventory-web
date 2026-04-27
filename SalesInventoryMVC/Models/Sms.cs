using System;
using System.ComponentModel.DataAnnotations;

namespace SalesInventoryMVC.Models
{
    public class Sms
    {
        [Key]
        public int Id { get; set; }

        public string Message { get; set; }

        public DateTime Date { get; set; }
    }
}