
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;
using Notera.Web.Models;
using Notera.Web.ViewModels;

namespace Notera.Web.Controllers;

[ApiController]
[Route("api/mobile/admin/songs")]
[Authorize(
    AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
    Roles = "Admin")]
public class MobileAdminSongController : ControllerBase
{
    private readonly AppDbContext _context;

    public MobileAdminSongController(AppDbContext context)
    {
        _context = context;
    }

    // Şarkıları listeleme
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Song>>> GetSongs()
    {
        var songs = await _context.Songs
            .AsNoTracking()
            .OrderBy(s => s.Title)
            .ToListAsync();

        return Ok(songs);
    }

    // Belirli bir şarkıyı getirme
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Song>> GetSong(int id)
    {
        var song = await _context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (song == null)
        {
            return NotFound(new
            {
                message = "Şarkı bulunamadı."
            });
        }

        return Ok(song);
    }

    // Yeni şarkı ekleme
    [HttpPost]
    public async Task<ActionResult<Song>> CreateSong(
        [FromBody] SongFormViewModel model)
    {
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

        return CreatedAtAction(
            nameof(GetSong),
            new { id = song.Id },
            song);
    }

    // Mevcut şarkıyı güncelleme
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSong(
        int id,
        [FromBody] SongFormViewModel model)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song == null)
        {
            return NotFound(new
            {
                message = "Şarkı bulunamadı."
            });
        }

        song.Title = model.Title.Trim();
        song.Artist = model.Artist.Trim();
        song.Album = model.Album?.Trim();
        song.YoutubeUrl = model.YoutubeUrl?.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Şarkı silme
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSong(int id)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song == null)
        {
            return NotFound(new
            {
                message = "Şarkı bulunamadı."
            });
        }

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
