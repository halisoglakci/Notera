using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;
using Notera.Web.Models;
using Notera.Web.ViewModels;

namespace Notera.Web.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Songs")]
public class AdminSongController : Controller
{
    private readonly AppDbContext _context;

    public AdminSongController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Songs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            query = query.Where(s =>
                EF.Functions.ILike(s.Title, $"%{search}%") ||
                EF.Functions.ILike(s.Artist, $"%{search}%"));
        }

        ViewBag.Search = search;

        var songs = await query
            .OrderBy(s => s.Title)
            .ToListAsync();

        return View(songs);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View(new SongFormViewModel());
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SongFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var song = new Song
        {
            Title = model.Title.Trim(),
            Artist = model.Artist.Trim(),
            Album = model.Album?.Trim(),
            YoutubeUrl = model.YoutubeUrl?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Songs.Add(song);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Şarkı başarıyla eklendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song == null)
        {
            return NotFound();
        }

        var model = new SongFormViewModel
        {
            Title = song.Title,
            Artist = song.Artist,
            Album = song.Album,
            YoutubeUrl = song.YoutubeUrl
        };

        ViewBag.SongId = id;

        return View(model);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SongFormViewModel model)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewBag.SongId = id;
            return View(model);
        }

        song.Title = model.Title.Trim();
        song.Artist = model.Artist.Trim();
        song.Album = model.Album?.Trim();
        song.YoutubeUrl = model.YoutubeUrl?.Trim();

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Şarkı başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }


    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var song = await _context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (song == null)
            return NotFound();

        return View(song);
    }

    [HttpPost("Delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song == null)
            return NotFound();

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Şarkı başarıyla silindi.";

        return RedirectToAction(nameof(Index));
    }

}