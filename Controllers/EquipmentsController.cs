using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class EquipmentsController : Controller
{
    private readonly AppDbContext _context;

    public EquipmentsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchString, int? categoryId)
    {
        var query = _context.Equipments
            .Include(e => e.Category)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var term = searchString.Trim();
            query = query.Where(e =>
                e.ItemName.ToLower().Contains(term.ToLower()) ||
                e.AssetTag.ToLower().Contains(term.ToLower()));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(e => e.CategoryId == categoryId.Value);
        }

        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentCategory"] = categoryId;
        ViewData["Categories"] = new SelectList(
            await _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", categoryId);

        var equipments = await query.OrderBy(e => e.ItemName).ToListAsync();
        return View(equipments);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var equipment = await _context.Equipments
            .Include(e => e.Category)
            .Include(e => e.BorrowRecords)
                .ThenInclude(r => r.Borrower)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null) return NotFound();
        return View(equipment);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,AvailableStock,DateAcquired,IsOperational")]
        Equipment equipment)
    {
        await ValidateEquipmentAsync(equipment, excludeId: null);

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(equipment.CategoryId);
            return View(equipment);
        }

        _context.Equipments.Add(equipment);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Equipment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null) return NotFound();

        await LoadCategoriesAsync(equipment.CategoryId);
        return View(equipment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,AvailableStock,DateAcquired,IsOperational")]
        Equipment equipment)
    {
        if (id != equipment.Id) return NotFound();

        await ValidateEquipmentAsync(equipment, excludeId: id);

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(equipment.CategoryId);
            return View(equipment);
        }

        _context.Update(equipment);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Equipment updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var equipment = await _context.Equipments
            .Include(e => e.Category)
            .Include(e => e.BorrowRecords)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null) return NotFound();
        return View(equipment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.BorrowRecords)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null) return NotFound();

        if (equipment.BorrowRecords.Any())
        {
            TempData["Error"] = $"Cannot delete equipment \"{equipment.ItemName}\" ({equipment.AssetTag}) because it has borrowing records.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Equipment deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateEquipmentAsync(Equipment equipment, int? excludeId)
    {
        if (string.IsNullOrWhiteSpace(equipment.AssetTag))
            ModelState.AddModelError(nameof(equipment.AssetTag), "Asset tag is required.");
        else if (await _context.Equipments.AnyAsync(e =>
                     e.AssetTag.ToLower() == equipment.AssetTag.ToLower() && e.Id != excludeId))
            ModelState.AddModelError(nameof(equipment.AssetTag),
                $"Asset tag \"{equipment.AssetTag}\" is already in use. Please enter a unique asset tag.");

        if (string.IsNullOrWhiteSpace(equipment.ItemName))
            ModelState.AddModelError(nameof(equipment.ItemName), "Item name is required.");
        if (string.IsNullOrWhiteSpace(equipment.Brand))
            ModelState.AddModelError(nameof(equipment.Brand), "Brand is required.");

        if (!await _context.Categories.AnyAsync(c => c.Id == equipment.CategoryId))
            ModelState.AddModelError(nameof(equipment.CategoryId), "Please select a valid category.");

        if (equipment.TotalQuantity < 1)
            ModelState.AddModelError(nameof(equipment.TotalQuantity), "Total quantity must be at least 1.");
        if (equipment.AvailableStock < 0)
            ModelState.AddModelError(nameof(equipment.AvailableStock), "Available stock cannot be negative.");
        else if (equipment.TotalQuantity >= 1 && equipment.AvailableStock > equipment.TotalQuantity)
            ModelState.AddModelError(nameof(equipment.AvailableStock),
                "Available stock cannot exceed total quantity.");
    }

    private async Task LoadCategoriesAsync(int? selectedId = null)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
        ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", selectedId);
    }
}
