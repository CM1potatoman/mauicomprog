using System.ComponentModel.DataAnnotations;
namespace ProductsMvc.Models;

public class Product
{
    [Range(1, int.MaxValue)]
    public int ProductID { get; set; }
    [Required, StringLength(50)]
    public string ProductName { get; set; } = "";
    [StringLength(50)]
    public string? Brand { get; set; }
    [Range(0, 1000000000)]
    public decimal Price { get; set; }
}
