using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notera.Web.Data;

namespace Notera.Web.Controllers;

[Authorize(Roles = "Admin")]
[Route("Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewBag.SongCount = await _context.Songs.CountAsync();
        ViewBag.InstrumentCount = await _context.Instruments.CountAsync();
        ViewBag.NoteCount = await _context.Notes.CountAsync();

        return View();
    }
}