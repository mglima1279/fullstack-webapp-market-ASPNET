using EstrelaMarket.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EstrelaMarket.Controllers;

public class ProductController : Controller
{
    private readonly DbMarketContext _context;

    public ProductController(DbMarketContext context)
    {
        _context = context;
    }

    // GET: Product
    public async Task<IActionResult> Index()
    {
        var products = new List<Product>();

        if (User.IsInRole("Admin"))
        {
            products = await _context.Products
                .AsNoTracking()
                .OrderBy(p=>p.IsActive)
                .ToListAsync();
        }
        else
        {
            products = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .ToListAsync();
        }

        return View(products);
    }

    // GET: Product/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        var existingProduct = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p=>p.Id == id);

        if(existingProduct == null)
        {
            return NotFound();
        }

        return View(existingProduct);
    }

    // GET: Product/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Register()
    {
        throw new NotImplementedException();
    }

    // POST: Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register(Object model)
    {
        throw new NotImplementedException();
    }

    // GET: Product/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        throw new NotImplementedException();
    }

    // POST: Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Object model)
    {
        throw new NotImplementedException();
    }

    // GET: Product/Deactivate/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        throw new NotImplementedException();
    }

    // POST: Product/Deactivate/5
    [HttpPost, ActionName("Deactivate")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateConfirmed(int id)
    {
        throw new NotImplementedException();
    }

    // GET: Product/Reactivate/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reactivate(int id)
    {
        throw new NotImplementedException();
    }

    // POST: Product/Reactivate/5
    [HttpPost, ActionName("Reactivate")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReactivateConfirmed(int id)
    {
        throw new NotImplementedException();
    }
}
