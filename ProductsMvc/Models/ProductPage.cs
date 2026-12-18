namespace ProductsMvc.Models;
public class ProductPage
{
    public List<Product> Products { get; set; } = new();
    public Product Form { get; set; } = new();
    public bool Editing { get; set; }
}
