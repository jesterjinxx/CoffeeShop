using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Models
{
    public class Drink
    {
        public int Id { get; set; }

        [Required]
        [StringLength(75)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Price")]
        [Range(0, 100)]
        [DataType(DataType.Currency)]
        [Precision(8, 2)]
        public decimal Price { get; set; }

        [StringLength(100)]
        [Display(Name = "Flavor Notes")]
        public string? FlavorNotes { get; set; }

        [StringLength(100)]
        public string? MilkType { get; set; }

        [Display(Name = "Caffeine (mg)")]
        public int? CaffeineMg { get; set; }

        // Foreign Key
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Navigation Property
        public Category? Category { get; set; }
    }
}
