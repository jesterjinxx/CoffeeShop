using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CoffeeShop.Data;
using CoffeeShop.Models;

namespace CoffeeShop.Pages.Drinks
{
    public class IndexModel : PageModel
    {
        private readonly CoffeeShop.Data.CoffeeShopContext _context;

        public IndexModel(CoffeeShop.Data.CoffeeShopContext context)
        {
            _context = context;
        }

        public IList<Drink> Drink { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Drink = await _context.Drink
                .Include(d => d.Category).ToListAsync();
        }
    }
}
