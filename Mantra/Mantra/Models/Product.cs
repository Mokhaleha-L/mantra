using System.ComponentModel.DataAnnotations;

namespace Mantra.Models;

public class Product
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    [Required] public string Sku { get; set; } = "";
    [Required] public string Size { get; set; } = "";
    [Range(0.01, 1000000)] public decimal Price { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
}
