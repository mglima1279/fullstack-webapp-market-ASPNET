using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using EstrelaMarket.Controllers.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace EstrelaMarket.Controllers;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IHashService _hashService;
    private readonly DbMarketContext _context;

    public AuthController(DbMarketContext context, IHashService hashService)
    {
        _hashService = hashService;
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Sale");
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDTO model)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Login == model.Username);

        if (existingUser == null)
        {
            ModelState.AddModelError("", "Usuário ou senha inválidos.");
            return View(model);
        }

        if (!_hashService.HashMatch(model.Password, existingUser.PasswordHash))
        {
            ModelState.AddModelError("", "Usuário ou senha inválidos.");
            return View(model);
        }

        if (!existingUser.IsActive)
        {
            ModelState.AddModelError("", "Usuário ou senha inválidos.");
            return View(model);
        }

        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString()),
                new Claim(ClaimTypes.Name, existingUser.Name),
                new Claim(ClaimTypes.Role, existingUser.IsAdmin ? "Admin" : "")
            };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Sale");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Remove("CartItems");
        return RedirectToAction("Login");
    }
}
