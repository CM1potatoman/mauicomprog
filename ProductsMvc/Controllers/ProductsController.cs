using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using ProductsMvc.Models;
namespace ProductsMvc.Controllers;

public class ProductsController(ProductRepository repository) : Controller
{
    public IActionResult Index(int? id)
    {
        var products = repository.GetAll();
        var product = products.FirstOrDefault(p => p.ProductID == id);
        if (id.HasValue && product == null) return NotFound();
        return View(new ProductPage { Products = products,
            Form = product ?? new Product(), Editing = product != null });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Save(Product product, bool editing)
    {
        if (!ModelState.IsValid)
        {
            TempData["Message"] = "Enter valid product values.";
            return RedirectToAction(nameof(Index), new { id = editing ? product.ProductID : (int?)null });
        }
        try { repository.Save(product, editing); TempData["Message"] = editing ? "Product updated." : "Product added."; }
        catch (Exception ex) when (ex is SqliteException or InvalidOperationException)
        { TempData["Message"] = "Could not save. Check the product ID."; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int productID)
    {
        try { repository.Delete(productID); TempData["Message"] = "Product deleted."; }
        catch (Exception ex) when (ex is SqliteException or InvalidOperationException)
        { TempData["Message"] = "Could not delete product."; }
        return RedirectToAction(nameof(Index));
    }
}
