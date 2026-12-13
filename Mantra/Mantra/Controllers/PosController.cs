using Mantra.Data;
using Mantra.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mantra.Controllers;

public class PosController : Controller
{
    private readonly AppDbContext _db;
    public PosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var products = await _db.Products.Where(p => p.Stock > 0).OrderBy(p => p.Name).ToListAsync();
        return View(products);
    }

    [HttpPost]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest req)
    {
        if (req.Items.Count == 0) return BadRequest("Cart is empty.");

        var ids = req.Items.Select(i => i.ProductId).ToList();
        var products = await _db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

        var sale = new Sale { PaymentMethod = req.PaymentMethod };
        foreach (var line in req.Items)
        {
            if (line.Quantity <= 0 || !products.TryGetValue(line.ProductId, out var p))
                return BadRequest("Invalid item in cart.");
            if (p.Stock < line.Quantity)
                return BadRequest($"Not enough stock for {p.Name} (only {p.Stock} left).");

            p.Stock -= line.Quantity;
            sale.Items.Add(new SaleItem
            {
                ProductId = p.Id,
                ProductName = $"{p.Name} ({p.Size})",
                UnitPrice = p.Price,
                Quantity = line.Quantity
            });
        }
        sale.Total = sale.Items.Sum(i => i.UnitPrice * i.Quantity);

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();
        return Json(new { saleId = sale.Id });
    }

    public async Task<IActionResult> Receipt(int id)
    {
        var sale = await _db.Sales.Include(s => s.Items).FirstOrDefaultAsync(s => s.Id == id);
        if (sale == null) return NotFound();
        return View(sale);
    }
}
