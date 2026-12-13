using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;
using Notera.Web.Models;

namespace Notera.Web.Controllers;

[ApiController]
[Route("api/favorites")]
[Authorize(AuthenticationSchemes = "Identity.Application," + JwtBearerDefaults.AuthenticationScheme)]
public class FavoriteController : ControllerBase
{
    private readonly AppDbContext _context;

    public FavoriteController(AppDbContext context)
    {
        _context = context;
    }

    // Giriş yapmış kullanıcının tüm favori şarkılarını getirir
    [HttpGet]
    public async Task<IActionResult> GetMyFavorites()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var favorites = await _context.Favorites
            .Where(f => f.UserId == userId)
            .Include(f => f.Song)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new
            {
                f.Id,
                f.SongId,
                Title = f.Song.Title,
                Artist = f.Song.Artist,
                Album = f.Song.Album,
                YoutubeUrl = f.Song.YoutubeUrl,
                f.CreatedAt
            })
            .ToListAsync();

        return Ok(favorites);
    }

    // Belirli bir şarkının kullanıcının favorilerinde olup olmadığını kontrol eder
    [HttpGet("check/{songId:int}")]
    public async Task<IActionResult> CheckFavorite(int songId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var isFavorite = await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.SongId == songId);

        return Ok(new { songId, isFavorite });
    }

    // Şarkıyı favorilere ekler
    [HttpPost("{songId:int}")]
    public async Task<IActionResult> AddFavorite(int songId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var songExists = await _context.Songs.AnyAsync(s => s.Id == songId);
        if (!songExists)
            return NotFound(new { message = "Şarkı bulunamadı." });

        var alreadyExists = await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.SongId == songId);

        if (alreadyExists)
            return Ok(new { message = "Şarkı zaten favorilerinizde.", isFavorite = true });

        var favorite = new Favorite
        {
            UserId = userId,
            SongId = songId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Favorilere eklendi.", isFavorite = true });
    }

    // Şarkıyı favorilerden çıkarır
    [HttpDelete("{songId:int}")]
    public async Task<IActionResult> RemoveFavorite(int songId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.SongId == songId);

        if (favorite == null)
            return NotFound(new { message = "Bu şarkı favorilerinizde bulunamadı." });

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Favorilerden çıkarıldı.", isFavorite = false });
    }
}