using Mantra.Data;
using Mantra.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=mantra.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Oversized Hoodie", Sku = "HD-001", Size = "L", Price = 499.99m, Stock = 12 },
            new Product { Name = "Graphic Tee", Sku = "TS-001", Size = "M", Price = 249.99m, Stock = 25 },
            new Product { Name = "Cargo Pants", Sku = "PT-001", Size = "32", Price = 549.99m, Stock = 10 },
            new Product { Name = "Bucket Hat", Sku = "HT-001", Size = "One Size", Price = 179.99m, Stock = 15 });
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Pos}/{action=Index}/{id?}");
app.Run();
