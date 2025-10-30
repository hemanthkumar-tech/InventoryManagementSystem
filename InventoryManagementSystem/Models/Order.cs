using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagementSystem.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; } 
        public int Quantity { get; set; }
         public decimal TotalAmount { get; set; }
         public virtual Product Product { get; set; }   
        
    }
}