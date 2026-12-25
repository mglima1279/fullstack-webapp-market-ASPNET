using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EstrelaMarket.Controllers;

[Authorize]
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
                .OrderByDescending(p=>p.IsActive)
                .ThenBy(p=>p.Name)
                .ToListAsync();
        }
        else
        {
            products = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p=>p.Name)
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

        int existingProductSales = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.ProductId == id)
            .SumAsync(oi => oi.Amount);

        var productDTO = new ProductDetailsDTO
        {
            Name = existingProduct.Name,
            Description = existingProduct.Description,
            Price = existingProduct.Price,
            StockQuantity = existingProduct.StockQuantity,
            LastRestockedAt = existingProduct.LastRestockedAt,
            IsActive = existingProduct.IsActive,
            Sales = existingProductSales
        };

        return View(productDTO);
    }

    // GET: Product/Create
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register()
    {
        return View();
    }

    // POST: Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Register(RegisterProductDTO model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.Price < 0 || model.StockQuantity < 0)
        {
            ModelState.AddModelError("", "Valores não podem ser negativos");
            return ValidationProblem(ModelState);
        }

        var newProduct = model.toProduct();

        _context.Add(newProduct);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", new { id = newProduct.Id });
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
