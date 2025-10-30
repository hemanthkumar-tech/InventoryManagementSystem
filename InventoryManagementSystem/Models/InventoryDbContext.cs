using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;


namespace InventoryManagementSystem.Models
{
    public class InventoryDbContext : DbContext
    {
       public InventoryDbContext() : base("InventoryDbConnection") { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}