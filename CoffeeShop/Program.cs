using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CoffeeShop.Data;
using CoffeeShop.Models;
namespace CoffeeShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<CoffeeShopContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("CoffeeShopContext") ?? throw new InvalidOperationException("Connection string 'CoffeeShopContext' not found.")));

            // Add services to the container.
            builder.Services.AddRazorPages();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<CoffeeShopContext>();


                if (!context.Category.Any())
                {
                    context.Category.AddRange(
                        new Category { Name = "Espresso Drinks" },
                        new Category { Name = "Cold Drinks" },
                        new Category { Name = "Tea" }
                    );

                    context.SaveChanges();
                }

                if (!context.Drink.Any())
                {
                    context.Drink.AddRange(
                        new Drink
                        {
                            Name = "Vanilla Latte",
                            Price = 4.75M,
                            FlavorNotes = "Sweet, creamy, vanilla",
                            MilkType = "Whole Milk",
                            CaffeineMg = 150,
                            CategoryId = 1
                        },
                        new Drink
                        {
                            Name = "Iced Americano",
                            Price = 3.50M,
                            FlavorNotes = "Bold, clean, bitter",
                            MilkType = "None",
                            CaffeineMg = 150,
                            CategoryId = 2
                        },
                        new Drink
                        {
                            Name = "Chai Latte",
                            Price = 4.25M,
                            FlavorNotes = "Spiced, sweet, warming",
                            MilkType = "Oat Milk",
                            CaffeineMg = 70,
                            CategoryId = 3
                        }
                    );

                    context.SaveChanges();
                }
            }
            app.Run();
        }
    }
}
