using EstrelaMarket.Controllers.Services;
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
    private readonly ProductService _searchService;

    public ProductController(DbMarketContext context, ProductService searchService)
    {
        _context = context;
        _searchService = searchService;
    }

    // GET: Product
    public async Task<IActionResult> Index(string? search, int page)
    {
        var result = await _searchService.CustomSearchAsync(search,
            p => new ProductDetailsDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                LastRestockedAt = p.LastRestockedAt,
                IsActive = p.IsActive,
                Sales = p.OrderItems.Sum(oi => oi.Amount)
            },
            page,
            onlyActive: !User.IsInRole("Admin"));

        var model = new ProductViewModel
        {
            Search = search,
            Products = result.Items,
            Pagination = result.Pagination
            
        };

        return View(model);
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

        if (!existingProduct.IsActive && !User.IsInRole("Admin"))
        {
            return NotFound();
        }

        int existingProductSales = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.ProductId == id)
            .SumAsync(oi => oi.Amount);

        var productDTO = new ProductDetailsDTO
        {
            Id = existingProduct.Id,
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
    public async Task<IActionResult> Register(ProductDTO model)
    {
        if (!ModelState.IsValid) return View(model);

        if (model.Price < 0 || model.StockQuantity < 0)
        {
            ModelState.AddModelError("", "Valores não podem ser negativos");
            return View(model);
        }

        var newProduct = model.toProduct();

        _context.Products.Add(newProduct);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", new { id = newProduct.Id });
    }

    // GET: Product/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        var existingProduct = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingProduct == null)
        {
            return NotFound();
        }

        var editProductDTO = new ProductDTO
        {
            Name = existingProduct.Name,
            Description = existingProduct.Description,
            Price = existingProduct.Price,
            StockQuantity = existingProduct.StockQuantity
        };

        return View(editProductDTO);
    }

    // POST: Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, ProductDTO model)
    {
        if (!ModelState.IsValid) return View(model);

        var existingProduct = await _context.Products
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingProduct == null) return NotFound();

        if (model.Price < 0 || model.StockQuantity < 0)
        {
            ModelState.AddModelError("", "Valores não podem ser negativos");
            return View(model);
        }

        existingProduct.Name = model.Name;
        existingProduct.Description = model.Description;
        existingProduct.Price = model.Price;
        existingProduct.LastRestockedAt = existingProduct.StockQuantity < model.StockQuantity ? DateOnly.FromDateTime(DateTime.UtcNow) : existingProduct.LastRestockedAt;
        existingProduct.StockQuantity = model.StockQuantity;

        await _context.SaveChangesAsync();

        return RedirectToAction("Details", new { id = existingProduct.Id });
    }

    // GET: Product/Deactivate/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var existingProduct = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingProduct == null) return NotFound();

        int existingProductSales = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.ProductId == id)
            .SumAsync(oi => oi.Amount);

        var productDTO = new ProductDetailsDTO
        {
            Id = existingProduct.Id,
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

    // POST: Product/Deactivate/5
    [HttpPost, ActionName("Deactivate")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateConfirmed(int id)
    {
        var existingProduct = await _context.Products
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingProduct == null) return NotFound();

        existingProduct.IsActive = false;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // GET: Product/Reactivate/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reactivate(int id)
    {
        var existingProduct = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingProduct == null) return NotFound();

        int existingProductSales = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.ProductId == id)
            .SumAsync(oi => oi.Amount);

        var productDTO = new ProductDetailsDTO
        {
            Id = existingProduct.Id,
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

    // POST: Product/Reactivate/5
    [HttpPost, ActionName("Reactivate")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReactivateConfirmed(int id)
    {
        var existingProduct = await _context.Products
            .FirstOrDefaultAsync(u => u.Id == id);

        if (existingProduct == null) return NotFound();

        existingProduct.IsActive = true;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}
