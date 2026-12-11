using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;

    public HomeController(ILogger<HomeController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.EquipmentCount = await _context.Equipments.CountAsync();
        ViewBag.CategoryCount = await _context.Categories.CountAsync();
        ViewBag.BorrowerCount = await _context.Borrowers.CountAsync();
        ViewBag.ActiveBorrowings = await _context.BorrowRecords.CountAsync(r => !r.IsReturned);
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
