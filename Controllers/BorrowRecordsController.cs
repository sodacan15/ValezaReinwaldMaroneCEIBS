using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class BorrowRecordsController : Controller
{
    private readonly InventoryDbContext _context;

    public BorrowRecordsController(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var borrowRecords = _context.BorrowRecords
            .Include(b => b.Borrower)
            .Include(b => b.Equipment)
            .OrderByDescending(b => b.BorrowDate);

        return View(await borrowRecords.ToListAsync());
    }

    public async Task<IActionResult> Create(int? equipmentId)
    {
        var borrowers = await _context.Borrowers.Select(b => new { b.Id, Display = b.FullName + " (" + b.IdNumber + ")" }).ToListAsync();
        var equipments = await _context.Equipments.Select(e => new { e.Id, Display = e.AssetTag + " - " + e.ItemName }).ToListAsync();
        ViewBag.BorrowerId = new SelectList(borrowers, "Id", "Display");
        ViewBag.EquipmentId = new SelectList(equipments, "Id", "Display", equipmentId);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,BorrowerId,EquipmentId,Quantity")] BorrowRecord borrowRecord)
    {
        var equipment = await _context.Equipments.FindAsync(borrowRecord.EquipmentId);

        if (equipment == null)
        {
            ModelState.AddModelError("EquipmentId", "Choose an equipment.");
        }
        else if (!equipment.IsOperational)
        {
            ModelState.AddModelError(string.Empty, $"{equipment.ItemName} is under repair and can't be borrowed.");
        }
        else if (equipment.AvailableStock < borrowRecord.Quantity)
        {
            // the server check always decides, even if the form was filled in loosely
            ModelState.AddModelError(string.Empty, $"Only {equipment.AvailableStock} units of {equipment.ItemName} are available. Lower the quantity and try again.");
        }

        if (ModelState.IsValid && equipment != null)
        {
            borrowRecord.BorrowDate = DateTime.Today;
            equipment.AvailableStock -= borrowRecord.Quantity;
            _context.Add(borrowRecord);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        var borrowers = await _context.Borrowers.Select(b => new { b.Id, Display = b.FullName + " (" + b.IdNumber + ")" }).ToListAsync();
        var equipments = await _context.Equipments.Select(e => new { e.Id, Display = e.AssetTag + " - " + e.ItemName }).ToListAsync();
        ViewBag.BorrowerId = new SelectList(borrowers, "Id", "Display", borrowRecord.BorrowerId);
        ViewBag.EquipmentId = new SelectList(equipments, "Id", "Display", borrowRecord.EquipmentId);
        return View(borrowRecord);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        var borrowRecord = await _context.BorrowRecords.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.Id == id);

        if (borrowRecord != null && !borrowRecord.IsReturned)
        {
            borrowRecord.IsReturned = true;
            borrowRecord.Equipment!.AvailableStock += borrowRecord.Quantity;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
