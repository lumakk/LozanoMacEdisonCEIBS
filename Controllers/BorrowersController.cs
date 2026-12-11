using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class BorrowersController : Controller
{
    private readonly AppDbContext _context;

    public BorrowersController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var borrowers = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .AsNoTracking()
            .OrderBy(b => b.FullName)
            .ToListAsync();
        return View(borrowers);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
                .ThenInclude(r => r.Equipment)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrower == null) return NotFound();
        return View(borrower);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,IdNumber")] Borrower borrower)
    {
        if (string.IsNullOrWhiteSpace(borrower.FullName))
            ModelState.AddModelError(nameof(borrower.FullName), "Full name is required.");
        if (string.IsNullOrWhiteSpace(borrower.IdNumber))
            ModelState.AddModelError(nameof(borrower.IdNumber), "ID number is required.");
        else if (await _context.Borrowers.AnyAsync(b => b.IdNumber == borrower.IdNumber))
            ModelState.AddModelError(nameof(borrower.IdNumber), "A borrower with this ID number already exists.");

        if (!ModelState.IsValid) return View(borrower);

        _context.Borrowers.Add(borrower);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Borrower created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var borrower = await _context.Borrowers.FindAsync(id);
        if (borrower == null) return NotFound();
        return View(borrower);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,IdNumber")] Borrower borrower)
    {
        if (id != borrower.Id) return NotFound();

        if (string.IsNullOrWhiteSpace(borrower.FullName))
            ModelState.AddModelError(nameof(borrower.FullName), "Full name is required.");
        if (string.IsNullOrWhiteSpace(borrower.IdNumber))
            ModelState.AddModelError(nameof(borrower.IdNumber), "ID number is required.");
        else if (await _context.Borrowers.AnyAsync(b => b.IdNumber == borrower.IdNumber && b.Id != id))
            ModelState.AddModelError(nameof(borrower.IdNumber), "A borrower with this ID number already exists.");

        if (!ModelState.IsValid) return View(borrower);

        _context.Update(borrower);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Borrower updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrower == null) return NotFound();
        return View(borrower);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var borrower = await _context.Borrowers
            .Include(b => b.BorrowRecords)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (borrower == null) return NotFound();

        if (borrower.BorrowRecords.Any())
        {
            TempData["Error"] = $"Cannot delete borrower \"{borrower.FullName}\" because they have borrowing records.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _context.Borrowers.Remove(borrower);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Borrower deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
