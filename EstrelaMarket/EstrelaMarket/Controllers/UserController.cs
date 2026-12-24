using EstrelaMarket.Controllers.Services;
using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstrelaMarket.Controllers;

[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly DbMarketContext _context;
    private readonly BCryptService _hashService;

    public UserController(DbMarketContext context)
    {
        _context = context;
        _hashService = new BCryptService();
    }

    // GET: UserController
    public async Task<ActionResult> Index()
    {
        var users = await _context.Users
            .AsNoTracking()
            .Include(u=>u.Orders)
            .ToListAsync();

        return View(users);
    }

    // GET: UserController/Details/5
    public async Task<ActionResult> Details(int id)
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

    // GET: UserController/Register
    public ActionResult Register()
    {
        return View();
    }

    // POST: UserController/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Register(RegisterDTO model)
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

        newUser.PasswordHash = _hashService.HashString(model.Password);

        _context.Users.Add(newUser);

        await _context.SaveChangesAsync();

        return
    }

    // GET: UserController/Edit/5
    public ActionResult Edit(int id)
    {
        return View();
    }

    // POST: UserController/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int id, IFormCollection collection)
    {
        try
        {
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return View();
        }
    }

    // GET: UserController/Delete/5
    public ActionResult Delete(int id)
    {
        return View();
    }

    // POST: UserController/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Delete(int id, IFormCollection collection)
    {
        try
        {
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return View();
        }
    }
}
