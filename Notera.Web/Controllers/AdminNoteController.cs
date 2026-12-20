using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;
using Notera.Web.Models;
using Notera.Web.ViewModels;

namespace Notera.Web.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin/Notes")]
public class AdminNoteController : Controller
{
    private readonly AppDbContext _context;
    private static readonly string[] AllowedExtensions = { ".musicxml", ".xml" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public AdminNoteController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Notes
            .AsNoTracking()
            .Include(n => n.Song)
            .Include(n => n.Instrument)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(n =>
                (n.Song != null && EF.Functions.ILike(n.Song.Title, $"%{search}%")) ||
                (n.Instrument != null && EF.Functions.ILike(n.Instrument.Name, $"%{search}%")) ||
                EF.Functions.ILike(n.Key, $"%{search}%"));
        }

        ViewBag.Search = search;

        var notes = await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return View(notes);
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        var model = new NoteFormViewModel();
        await PopulateDropdownsAsync(model);
        return View(model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NoteFormViewModel model)
    {
        string? xmlContent = model.Content?.Trim();

        if (model.MusicXmlFile != null && model.MusicXmlFile.Length > 0)
        {
            var (isValid, content, errorMessage) = await ValidateAndReadMusicXmlAsync(model.MusicXmlFile);
            if (!isValid)
            {
                ModelState.AddModelError(nameof(model.MusicXmlFile), errorMessage!);
            }
            else
            {
                xmlContent = content;
            }
        }
        else if (string.IsNullOrWhiteSpace(xmlContent))
        {
            ModelState.AddModelError(nameof(model.MusicXmlFile), "Lütfen bir MusicXML dosyası yükleyin veya içerik girin.");
        }
        else if (!IsValidXml(xmlContent, out var xmlError))
        {
            ModelState.AddModelError(nameof(model.Content), xmlError!);
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        var note = new Note
        {
            SongId = model.SongId,
            InstrumentId = model.InstrumentId,
            Key = model.Key.Trim(),
            Content = xmlContent!,
            CreatedAt = DateTime.UtcNow
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Nota başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null)
        {
            return NotFound();
        }

        var model = new NoteFormViewModel
        {
            SongId = note.SongId,
            InstrumentId = note.InstrumentId,
            Key = note.Key,
            Content = note.Content
        };

        await PopulateDropdownsAsync(model);
        ViewBag.NoteId = id;
        return View(model);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NoteFormViewModel model)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null)
        {
            return NotFound();
        }

        string? xmlContent = model.Content?.Trim();

        if (model.MusicXmlFile != null && model.MusicXmlFile.Length > 0)
        {
            var (isValid, content, errorMessage) = await ValidateAndReadMusicXmlAsync(model.MusicXmlFile);
            if (!isValid)
            {
                ModelState.AddModelError(nameof(model.MusicXmlFile), errorMessage!);
            }
            else
            {
                xmlContent = content;
            }
        }
        else if (string.IsNullOrWhiteSpace(xmlContent))
        {
            xmlContent = note.Content;
        }
        else if (!IsValidXml(xmlContent, out var xmlError))
        {
            ModelState.AddModelError(nameof(model.Content), xmlError!);
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model);
            ViewBag.NoteId = id;
            return View(model);
        }

        note.SongId = model.SongId;
        note.InstrumentId = model.InstrumentId;
        note.Key = model.Key.Trim();
        note.Content = xmlContent!;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Nota başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _context.Notes
            .AsNoTracking()
            .Include(n => n.Song)
            .Include(n => n.Instrument)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (note == null)
        {
            return NotFound();
        }

        return View(note);
    }

    [HttpPost("Delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null)
        {
            return NotFound();
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Nota başarıyla silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(NoteFormViewModel model)
    {
        var songs = await _context.Songs
            .AsNoTracking()
            .OrderBy(s => s.Title)
            .Select(s => new { s.Id, Label = s.Title + " - " + s.Artist })
            .ToListAsync();

        var instruments = await _context.Instruments
            .AsNoTracking()
            .OrderBy(i => i.Name)
            .Select(i => new { i.Id, i.Name })
            .ToListAsync();

        model.Songs = new SelectList(songs, "Id", "Label", model.SongId);
        model.Instruments = new SelectList(instruments, "Id", "Name", model.InstrumentId);
    }

    private static async Task<(bool IsValid, string? Content, string? ErrorMessage)> ValidateAndReadMusicXmlAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return (false, null, "Sadece .musicxml veya .xml uzantılı dosyalar yüklenebilir.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return (false, null, "Dosya boyutu en fazla 5 MB olabilir.");
        }

        using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
        var content = await reader.ReadToEndAsync();

        if (!IsValidXml(content, out var xmlError))
        {
            return (false, null, xmlError);
        }

        return (true, content, null);
    }

    private static bool IsValidXml(string content, out string? errorMessage)
    {
        try
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Ignore,
                XmlResolver = null
            };
            using var sr = new StringReader(content);
            using var xr = XmlReader.Create(sr, settings);
            var doc = XDocument.Load(xr);

            var rootName = doc.Root?.Name.LocalName;
            if (rootName != "score-partwise" && rootName != "score-timewise")
            {
                errorMessage = "Geçerli bir MusicXML dosyası değil (kök etiket 'score-partwise' veya 'score-timewise' olmalıdır).";
                return false;
            }

            errorMessage = null;
            return true;
        }
        catch (Exception)
        {
            errorMessage = "Dosya geçerli bir XML/MusicXML formatında değil.";
            return false;
        }
    }
}