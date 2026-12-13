using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;

namespace Notera.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Authorize]
[Route("Favorites")]
public class FavoriteMvcController : Controller
{
    private readonly AppDbContext _context;

    public FavoriteMvcController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Favorites
    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var favorites = await _context.Favorites
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .Include(f => f.Song)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return View("~/Views/Favorites/Index.cshtml", favorites);
    }
}