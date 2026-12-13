using Mantra.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mantra.Controllers;

public class SalesController : Controller
{
    private readonly AppDbContext _db;
    public SalesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        // SQLite can't SUM/ORDER decimals in SQL, so we do the maths in memory.
        var sales = (await _db.Sales.ToListAsync()).OrderByDescending(s => s.CreatedAt).ToList();
        ViewBag.TodayTotal = sales.Where(s => s.CreatedAt.Date == DateTime.Today).Sum(s => s.Total);
        ViewBag.TodayCount = sales.Count(s => s.CreatedAt.Date == DateTime.Today);
        return View(sales);
    }
}
