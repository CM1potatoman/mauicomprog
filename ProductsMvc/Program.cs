using ProductsMvc.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton(new ProductRepository(
    Path.Combine(builder.Environment.ContentRootPath, "Data", "Products.db")));
var app = builder.Build();
app.MapControllerRoute("default", "{controller=Products}/{action=Index}/{id?}");
app.Run();
