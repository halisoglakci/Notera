using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Notera.Web.Models;
using Notera.Web.Services;
using Notera.Web.ViewModels;

namespace Notera.Web.Controllers;

[ApiController]
[Route("api/auth")]
public class MobileAuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtService _jwtService;

    public MobileAuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        JwtService jwtService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
    }

    // 1. Mobil kullanıcı kaydı
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(
        RegisterViewModel model)
    {
        var user = new ApplicationUser
        {
            UserName = model.UserName,
            Email = model.Email
        };

        var result = await _userManager.CreateAsync(
            user, model.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                success = false,
                errors = result.Errors
                    .Select(e => e.Description)
            });
        }

        // Yeni kullanıcıya User rolü atanması
        var roleResult = await _userManager.AddToRoleAsync(
            user, "User");

        if (!roleResult.Succeeded)
        {
            var deleteResult =
                await _userManager.DeleteAsync(user);

            if (!deleteResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Başarısız kullanıcı kaydı geri alınamadı.");
            }

            return StatusCode(500, new
            {
                success = false,
                message = "Kullanıcı rolü atanamadı."
            });
        }

        return StatusCode(201, new
        {
            success = true,
            message = "Kullanıcı kaydı başarılı."
        });
    }

    // 2. Mobil kullanıcı girişi
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        LoginViewModel model)
    {
        var user = await _userManager.FindByEmailAsync(
            model.Email);

        if (user == null)
        {
            return Unauthorized(new
            {
                success = false,
                message = "E-posta veya şifre hatalı."
            });
        }

        var result =
            await _signInManager.CheckPasswordSignInAsync(
                user,
                model.Password,
                lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return Unauthorized(new
            {
                success = false,
                message = "Hesabınız geçici olarak kilitlendi."
            });
        }

        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                success = false,
                message = "E-posta veya şifre hatalı."
            });
        }

        // Kullanıcı rollerinin alınması
        var roles = await _userManager.GetRolesAsync(user);

        // JWT token üretilmesi
        var token = _jwtService.GenerateToken(user, roles);

        return Ok(new
        {
            success = true,
            token,
            user = new
            {
                id = user.Id,
                userName = user.UserName,
                email = user.Email,
                roles
            }
        });
    }

    // 3. Mevcut oturumun kontrol edilmesi
    [HttpGet("me")]
    [Authorize(
        AuthenticationSchemes =
            JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Me()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Unauthorized(new
            {
                success = false,
                message = "Kullanıcı bulunamadı."
            });
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            success = true,
            user = new
            {
                id = user.Id,
                userName = user.UserName,
                email = user.Email,
                roles
            }
        });
    }
}