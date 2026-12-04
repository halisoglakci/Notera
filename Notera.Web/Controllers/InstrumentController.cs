
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;
using Notera.Web.Models;

namespace Notera.Web.Controllers;

[ApiController]
[Route("api/instruments")]
public class InstrumentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public InstrumentsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/instruments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Instrument>>> GetInstruments()
    {
        return await _context.Instruments
            .AsNoTracking()
            .ToListAsync();
    }

    // GET: api/instruments/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Instrument>> GetInstrument(int id)
    {
        var instrument = await _context.Instruments.FindAsync(id);

        if (instrument == null)
            return NotFound();

        return instrument;
    }

    // POST: api/instruments
    [HttpPost]
    public async Task<ActionResult<Instrument>> CreateInstrument(
        Instrument instrument)
    {
        if (string.IsNullOrWhiteSpace(instrument.Name))
            return BadRequest("Enstrüman adı boş olamaz.");

        instrument.Id = 0;
        instrument.Name = instrument.Name.Trim();
        instrument.Notes = new List<Note>();

        _context.Instruments.Add(instrument);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetInstrument),
            new { id = instrument.Id },
            instrument);
    }

    // PUT: api/instruments/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInstrument(
        int id, Instrument updatedInstrument)
    {
        var instrument = await _context.Instruments.FindAsync(id);

        if (instrument == null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(updatedInstrument.Name))
            return BadRequest("Enstrüman adı boş olamaz.");

        instrument.Name = updatedInstrument.Name.Trim();
        instrument.Description = updatedInstrument.Description;
        instrument.ImageUrl = updatedInstrument.ImageUrl;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/instruments/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInstrument(int id)
    {
        var instrument = await _context.Instruments.FindAsync(id);

        if (instrument == null)
            return NotFound();

        // Bağlı nota kayıtlarının yanlışlıkla silinmesini önle
        var hasNotes = await _context.Notes
            .AnyAsync(n => n.InstrumentId == id);

        if (hasNotes)
            return Conflict("Bu enstrümana bağlı nota kayıtları bulunmaktadır.");

        _context.Instruments.Remove(instrument);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
