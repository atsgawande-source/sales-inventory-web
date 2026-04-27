using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesInventoryWeb.Models;

namespace SalesInventoryWeb.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var totalSales = await _context.Sales.SumAsync(s => s.TotalAmount);
        var totalPurchase = 0; // Placeholder, need Purchase model
        var stockValue = await _context.Products.SumAsync(p => p.Quantity * p.SellingPrice);
        var profit = totalSales - totalPurchase;

        ViewBag.TotalSales = totalSales;
        ViewBag.TotalPurchase = totalPurchase;
        ViewBag.StockValue = stockValue;
        ViewBag.Profit = profit;

        // Sample chart data
        ViewBag.ChartLabels = new[] { "Jan", "Feb", "Mar", "Apr", "May" };
        ViewBag.ChartData = new[] { 1000, 1500, 1200, 1800, 2000 };

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
