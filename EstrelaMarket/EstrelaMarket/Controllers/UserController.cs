using EstrelaMarket.Controllers.Services;
using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EstrelaMarket.Controllers;

[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly DbMarketContext _context;
    private readonly IHashService _hashService;
    private readonly ISearchService<User> _searchService;

    public UserController(DbMarketContext context, IHashService hashService, ISearchService<User> searchService)
    {
        _context = context;
        _hashService = hashService;
        _searchService  = searchService;
    }

    // GET: User
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _searchService.CustomSearchAsync(search, page);

        var model = new UserViewModel
        {
            Search = search,
            Users = result.Items,
            Pagination = result.Pagination
        };

        return View(model);
    }

    // GET: User/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var existingUser = await _context.Users
            .AsNoTracking()
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u=>u.Id == id);

        if(existingUser == null)
        {
            return NotFound();
        }

        return View(existingUser);
    }

    // GET: User/Register
    public IActionResult Register()
    {
        return View();
    }

    // POST: User/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterUserDTO model)
    {
        if (!ModelState.IsValid) return View(model);

        var existingUser = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == model.Username);

        if (existingUser != null)
        {
            ModelState.AddModelError("", "Este login já existe");
            return View(model);
        }

        var newUser = model.ToUser();

        newUser.PasswordHash = _hashService.HashString(model.Password);

        _context.Users.Add(newUser);

        await _context.SaveChangesAsync();

        return RedirectToAction("Details", new { id = newUser.Id });
    }

    // GET: User/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var existingUser = await _context.Users
            .AsNoTracking()
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingUser == null)
        {
            return NotFound();
        }

        var editUserDTO = new EditUserDTO
        {
            Name = existingUser.Name,
            Username = existingUser.Login,
            IsAdmin = existingUser.IsAdmin
        };

        return View(editUserDTO);
    }

    // POST: User/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditUserDTO model)
    {
        if (!ModelState.IsValid) return View(model);

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingUser == null) return NotFound();

        var loggedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (existingUser.IsOwner && loggedUserId != id.ToString())
            return Forbid();

        if (await _context.Users.AnyAsync(u => u.Login == model.Username && u.Id != id))
        {
            ModelState.AddModelError("", "Este login já existe");
            return View(model);
        }

        existingUser.Name = model.Name;
        existingUser.Login = model.Username;
        existingUser.IsAdmin = existingUser.IsOwner ? true : model.IsAdmin;
        existingUser.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

        if (!string.IsNullOrEmpty(model.Password))
        {
            existingUser.PasswordHash = _hashService.HashString(model.Password);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    // GET: User/Deactivate/5
    public async Task<IActionResult> Deactivate(int id)
    {
        var existingUser = await _context.Users
            .AsNoTracking()
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingUser == null) return NotFound();

        if (existingUser.IsOwner ||
            User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString()) return Forbid();

        return View(existingUser);
    }

    // POST: User/Deactivate/5
    [HttpPost, ActionName("Deactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateConfirmed(int id)
    {
        var existingUser = await _context.Users
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingUser == null) return NotFound();

        if (existingUser.IsOwner ||
            User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString()) return Forbid();

        existingUser.IsActive = false;
        existingUser.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // GET: User/Reactivate/5
    public async Task<IActionResult> Reactivate(int id)
    {
        var existingUser = await _context.Users
            .AsNoTracking()
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingUser == null) return NotFound();

        if (existingUser.IsOwner ||
            User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString()) return Forbid();

        return View(existingUser);
    }

    // POST: User/Reactivate/5
    [HttpPost, ActionName("Reactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReactivateConfirmed(int id)
    {
        var existingUser = await _context.Users
            .Include(u => u.Orders)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingUser == null) return NotFound();

        if (existingUser.IsOwner ||
            User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString()) return Forbid();

        existingUser.IsActive = true;
        existingUser.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}
