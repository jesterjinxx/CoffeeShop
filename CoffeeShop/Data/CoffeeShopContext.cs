using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CoffeeShop.Models;

namespace CoffeeShop.Data
{
    public class CoffeeShopContext : DbContext
    {
        public CoffeeShopContext (DbContextOptions<CoffeeShopContext> options)
            : base(options)
        {
        }

        public DbSet<CoffeeShop.Models.Category> Category { get; set; } = default!;
        public DbSet<CoffeeShop.Models.Drink> Drink { get; set; } = default!;
    }
}
