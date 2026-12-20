using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;
using Notera.Web.Models;
using Notera.Web.ViewModels;

namespace Notera.Web.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Instruments")]
public class AdminInstrumentController : Controller
{
    private readonly AppDbContext _context;

    public AdminInstrumentController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Instruments
            .AsNoTracking()
            .Include(i => i.Notes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(i =>
                EF.Functions.ILike(i.Name, $"%{search}%") ||
                (i.Description != null && EF.Functions.ILike(i.Description, $"%{search}%")));
        }

        ViewBag.Search = search;

        var instruments = await query
            .OrderBy(i => i.Name)
            .ToListAsync();

        return View(instruments);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new InstrumentFormViewModel());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InstrumentFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var instrument = new Instrument
        {
            Name = model.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim()
        };

        _context.Instruments.Add(instrument);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Enstrüman başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var instrument = await _context.Instruments.FindAsync(id);
        if (instrument == null)
        {
            return NotFound();
        }

        var model = new InstrumentFormViewModel
        {
            Name = instrument.Name,
            Description = instrument.Description,
            ImageUrl = instrument.ImageUrl
        };

        ViewBag.InstrumentId = id;
        return View(model);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InstrumentFormViewModel model)
    {
        var instrument = await _context.Instruments.FindAsync(id);
        if (instrument == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.InstrumentId = id;
            return View(model);
        }

        instrument.Name = model.Name.Trim();
        instrument.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        instrument.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Enstrüman başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var instrument = await _context.Instruments
            .AsNoTracking()
            .Include(i => i.Notes)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (instrument == null)
        {
            return NotFound();
        }

        return View(instrument);
    }

    [HttpPost("Delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var instrument = await _context.Instruments
            .Include(i => i.Notes)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (instrument == null)
        {
            return NotFound();
        }

        _context.Instruments.Remove(instrument);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Enstrüman başarıyla silindi.";
        return RedirectToAction(nameof(Index));
    }
}