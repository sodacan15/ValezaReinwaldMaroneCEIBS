using InventoryMvcApp.Data;
using InventoryMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Controllers;

public class EquipmentsController : Controller
{
    private readonly InventoryDbContext _context;

    public EquipmentsController(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchString, int? categoryId)
    {
        var equipments = _context.Equipments.Include(e => e.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            equipments = equipments.Where(e => e.ItemName.Contains(searchString) || e.AssetTag.Contains(searchString));
        }

        if (categoryId != null)
        {
            equipments = equipments.Where(e => e.CategoryId == categoryId);
        }

        ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", categoryId);
        ViewBag.SearchString = searchString;
        ViewBag.CategoryId = categoryId;

        return View(await equipments.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,AvailableStock,DateAcquired,IsOperational")] Equipment equipment)
    {
        if (await _context.Equipments.AnyAsync(e => e.AssetTag == equipment.AssetTag))
        {
            ModelState.AddModelError("AssetTag", "That asset tag is already in use.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(equipment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", equipment.CategoryId);
        return View(equipment);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments.FindAsync(id);

        if (equipment == null)
        {
            return NotFound();
        }

        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", equipment.CategoryId);
        return View(equipment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,AssetTag,ItemName,Brand,CategoryId,UnitCost,TotalQuantity,AvailableStock,DateAcquired,IsOperational")] Equipment equipment)
    {
        if (id != equipment.Id)
        {
            return NotFound();
        }

        if (await _context.Equipments.AnyAsync(e => e.AssetTag == equipment.AssetTag && e.Id != equipment.Id))
        {
            ModelState.AddModelError("AssetTag", "That asset tag is already in use.");
        }

        if (ModelState.IsValid)
        {
            _context.Update(equipment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", equipment.CategoryId);
        return View(equipment);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound();
        }

        return View(equipment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);

        if (equipment != null)
        {
            _context.Equipments.Remove(equipment);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
