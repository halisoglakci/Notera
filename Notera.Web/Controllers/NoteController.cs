using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;
using Notera.Web.Models;
using System.Xml;
using System.Xml.Linq;

using Microsoft.AspNetCore.Authorization;

namespace Notera.Web.Controllers;

[ApiController]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Bütün notaları listeleme
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetNotes()
    {
        return await _context.Notes
            .AsNoTracking()
            .ToListAsync();
    }

    // 2. ID ile nota getirme
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Note>> GetNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);

        if (note == null)
            return NotFound();

        return note;
    }

    // 3. Şarkıya ait notaları listeleme
    [HttpGet("song/{songId:int}")]
    public async Task<IActionResult> GetNotesBySong(int songId)
    {
        if (!await _context.Songs.AnyAsync(s => s.Id == songId))
            return NotFound("Şarkı bulunamadı.");

        var notes = await _context.Notes
            .AsNoTracking()
            .Where(n => n.SongId == songId)
            .Select(n => new
            {
                n.Id,
                n.SongId,
                n.InstrumentId,
                InstrumentName = n.Instrument!.Name,
                ImageUrl = n.Instrument!.ImageUrl,
                n.Key
            })
            .ToListAsync();

        return Ok(notes);
    }

    // 4. Şarkı ve enstrümana göre nota getirme
    [HttpGet("song/{songId:int}/instrument/{instrumentId:int}")]
    public async Task<ActionResult<Note>> GetNoteByInstrument(
        int songId, int instrumentId)
    {
        var note = await _context.Notes
            .AsNoTracking()
            .FirstOrDefaultAsync(n =>
                n.SongId == songId &&
                n.InstrumentId == instrumentId);

        if (note == null)
            return NotFound("Nota bulunamadı.");

        return note;
    }

    // 5. Yeni nota ekleme
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<Note>> CreateNote(
        Note note,
        [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
    {
        if (!await _context.Songs.AnyAsync(s => s.Id == note.SongId))
            return BadRequest("Geçersiz şarkı ID.");

        if (!await _context.Instruments.AnyAsync(
            i => i.Id == note.InstrumentId))
            return BadRequest("Geçersiz enstrüman ID.");

        if (!IsValidMusicXml(note.Content))
            return BadRequest("Geçerli bir MusicXML içeriği giriniz.");

        var exists = await _context.Notes.AnyAsync(n =>
            n.SongId == note.SongId &&
            n.InstrumentId == note.InstrumentId);

        if (exists)
            return Conflict("Bu şarkı ve enstrüman için nota zaten mevcut.");

        note.Id = 0;
        note.Song = null;
        note.Instrument = null;
        note.CreatedAt = DateTime.UtcNow;

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetNote),
            new { id = note.Id },
            note);
    }

    // 6. Nota güncelleme
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateNote(
        int id,
        Note updatedNote,
        [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
    {
        var note = await _context.Notes.FindAsync(id);

        if (note == null)
            return NotFound();

        if (!await _context.Songs.AnyAsync(
            s => s.Id == updatedNote.SongId))
            return BadRequest("Geçersiz şarkı ID.");

        if (!await _context.Instruments.AnyAsync(
            i => i.Id == updatedNote.InstrumentId))
            return BadRequest("Geçersiz enstrüman ID.");

        if (!IsValidMusicXml(updatedNote.Content))
            return BadRequest("Geçerli bir MusicXML içeriği giriniz.");

        var exists = await _context.Notes.AnyAsync(n =>
            n.Id != id &&
            n.SongId == updatedNote.SongId &&
            n.InstrumentId == updatedNote.InstrumentId);

        if (exists)
            return Conflict("Bu şarkı ve enstrüman için nota zaten mevcut.");

        note.SongId = updatedNote.SongId;
        note.InstrumentId = updatedNote.InstrumentId;
        note.Content = updatedNote.Content;
        note.Key = updatedNote.Key;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // 7. Nota silme
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNote(
        int id,
        [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
    {
        var note = await _context.Notes.FindAsync(id);

        if (note == null)
            return NotFound();

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // MusicXML temel format kontrolü
    private static bool IsValidMusicXml(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        try
        {
            using var textReader = new StringReader(content);

            using var reader = XmlReader.Create(
                textReader,
                new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Ignore,
                    XmlResolver = null
                });

            var document = XDocument.Load(reader);

            return document.Root?.Name.LocalName == "score-partwise";
        }
        catch (XmlException)
        {
            return false;
        }
    }
}