using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class BorrowRecordsController : Controller
{
    private readonly AppDbContext _context;

    public BorrowRecordsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var records = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .AsNoTracking()
            .OrderByDescending(r => r.BorrowDate)
            .ToListAsync();
        return View(records);
    }

    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("BorrowerId,EquipmentId,Quantity")] BorrowRecord record)
    {
        if (record.Quantity < 1)
        {
            ModelState.AddModelError(nameof(record.Quantity), "Quantity must be at least 1.");
        }

        var borrower = await _context.Borrowers.FindAsync(record.BorrowerId);
        if (borrower == null)
        {
            ModelState.AddModelError(nameof(record.BorrowerId), "Please select a borrower.");
        }

        var equipment = await _context.Equipments.FindAsync(record.EquipmentId);
        if (equipment == null)
        {
            ModelState.AddModelError(nameof(record.EquipmentId), "Please select an item.");
        }
        else if (!equipment.IsOperational)
        {
            ModelState.AddModelError(nameof(record.EquipmentId),
                "This equipment is under repair and cannot be borrowed.");
        }
        else if (equipment.AvailableStock < record.Quantity)
        {
            ModelState.AddModelError(nameof(record.Quantity),
                $"Insufficient stock: only {equipment.AvailableStock} available.");
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(record.BorrowerId, record.EquipmentId);
            return View(record);
        }

        record.BorrowDate = DateTime.Now;
        record.IsReturned = false;
        equipment!.AvailableStock -= record.Quantity;

        _context.BorrowRecords.Add(record);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Borrowed {record.Quantity} x {equipment!.ItemName} successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();

        if (record.IsReturned)
        {
            TempData["Error"] = "This item has already been returned.";
            return RedirectToAction(nameof(Index));
        }

        record.IsReturned = true;

        if (record.Equipment != null)
        {
            record.Equipment.AvailableStock =
                Math.Min(record.Equipment.AvailableStock + record.Quantity,
                    record.Equipment.TotalQuantity);
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = $"Returned {record.Quantity} x {record.Equipment?.ItemName ?? "item"} successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync(int? borrowerId = null, int? equipmentId = null)
    {
        ViewData["BorrowerId"] = new SelectList(
            await _context.Borrowers.AsNoTracking().OrderBy(b => b.FullName).ToListAsync(),
            "Id", "FullName", borrowerId);

        var equipmentItems = await _context.Equipments
            .AsNoTracking()
            .Where(e => e.IsOperational)
            .OrderBy(e => e.ItemName)
            .Select(e => new
            {
                e.Id,
                Label = $"{e.AssetTag} - {e.ItemName} (Stock: {e.AvailableStock})"
            })
            .ToListAsync();

        ViewData["EquipmentId"] = new SelectList(equipmentItems, "Id", "Label", equipmentId);
    }
}
