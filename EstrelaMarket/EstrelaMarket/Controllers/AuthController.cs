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
    private readonly BCryptService _hashService;
    private readonly DbMarketContext _context;

    public AuthController(DbMarketContext context)
    {
        _hashService = new BCryptService();
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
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
            ModelState.AddModelError("", "Invalid Credentials");
            return View(model);
        }

        if (!_hashService.HashMatch(model.Password, existingUser.PasswordHash))
        {
            ModelState.AddModelError("", "Invalid Credentials");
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

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDTO model)
    {
        if (!ModelState.IsValid) return View(model);

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Login == model.Username);

        if (existingUser != null)
        {
            ModelState.AddModelError("", "Existing User");
            return View(model);
        }

        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("", "Passwords Must Be Equal");
            return View(model);
        }

        var newUser = model.ToUser();



        _context.Users.Add(NewUser);

        var NewAccount = new Account
        {
            UserNavigation = NewUser,
            Balance = 0
        };

        _context.Accounts.Add(NewAccount);
        await _context.SaveChangesAsync();

        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, NewUser.Id.ToString()),
                new Claim(ClaimTypes.Name, NewUser.Name),
                new Claim("Document", NewUser.Document),
                new Claim("Email", NewUser.Email)
            };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Transactions");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
