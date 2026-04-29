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
    public class DetailsModel : PageModel
    {
        private readonly CoffeeShop.Data.CoffeeShopContext _context;

        public DetailsModel(CoffeeShop.Data.CoffeeShopContext context)
        {
            _context = context;
        }

        public Drink Drink { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var drink = await _context.Drink.FirstOrDefaultAsync(m => m.Id == id);

            if (drink is not null)
            {
                Drink = drink;

                return Page();
            }

            return NotFound();
        }
    }
}
