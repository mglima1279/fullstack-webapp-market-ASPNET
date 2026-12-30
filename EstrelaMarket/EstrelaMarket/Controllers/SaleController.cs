using EstrelaMarket.Controllers.Extensions;
using EstrelaMarket.Controllers.Services;
using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EstrelaMarket.Controllers;

[Authorize]
public class SaleController : Controller
{
    private readonly DbMarketContext _context;
    private readonly ProductService _searchService;

    public SaleController(DbMarketContext context, ProductService searchService)
    {
        _context = context;
        _searchService = searchService;
    }

    // GET: Sale
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var model = new SaleViewModel
        {
            Search = search,
            SearchItems = string.IsNullOrWhiteSpace(search)
                ? []
                : (await _searchService.CustomSearchAsync(search,
                        p => CartItemDTO.FromProduct(p), onlyActive: true)).Items,
            Items = HttpContext.Session.GetObject<List<CartItemDTO>>("CartItems") ?? []
        };

        return View(model);
    }

    //POST: Sale/AddItem/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (product == null)
            return ErrorAndRedirect("Produto não encontrado.");

        var cartItems = HttpContext.Session.GetObject<List<CartItemDTO>>("CartItems") ?? [];
        var item = cartItems.FirstOrDefault(ci => ci.Id == id);

        if ((item?.Quantity ?? 0) >= product.StockQuantity)
            return ErrorAndRedirect($"Estoque insuficiente de {product.Name}.");

        if (item == null)
        {
            item = CartItemDTO.FromProduct(product);
            item.Quantity = 0;
            cartItems.Add(item);
        }

        item.Quantity++;
        HttpContext.Session.SetObject("CartItems", cartItems);

        return RedirectToAction("Index");
    }

    // POST: Sale/UpdateItem
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateItem(int id, int quantity)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (product == null)
            return ErrorAndRedirect("Produto não encontrado.");

        var cartItems = HttpContext.Session.GetObject<List<CartItemDTO>>("CartItems") ?? [];
        var item = cartItems.FirstOrDefault(ci => ci.Id == id);

        if (item == null)
            return ErrorAndRedirect($"{product.Name} não está no carrinho.");

        if (quantity > product.StockQuantity)
            return ErrorAndRedirect($"Estoque insuficiente de {product.Name}.");

        if (quantity <= 0)
        {
            cartItems.Remove(item);
            HttpContext.Session.SetObject("CartItems", cartItems);
            return RedirectToAction("Index");
        }

        item.Quantity = quantity;

        HttpContext.Session.SetObject("CartItems", cartItems);

        return RedirectToAction("Index");
    }

    //POST Sale/Finaliza
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Finalize()
    {
        var cartItems = HttpContext.Session.GetObject<List<CartItemDTO>>("CartItems") ?? [];

        if (cartItems.IsNullOrEmpty())
            return ErrorAndRedirect("Carrinho sem itens.");

        var productIds = cartItems.Select(ci => ci.Id).Distinct().ToList();

        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id) && p.IsActive)
            .ToDictionaryAsync(p => p.Id);

        // Validation
        foreach (var ci in cartItems)
        {
            if (!products.TryGetValue(ci.Id, out var product))
                return ErrorAndRedirect($"Produto {ci.Name} não encontrado.");

            if (ci.Quantity <= 0)
                return ErrorAndRedirect($"Quantidade inválida para {ci.Name}.");

            if (ci.Quantity > product.StockQuantity)
                return ErrorAndRedirect(
                    $"Estoque insuficiente para {ci.Name}. Disponível: {product.StockQuantity}.");

            product.StockQuantity -= ci.Quantity;
        }

        // Persistence
        var order = new Order
        {
            AuthorizedById = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        };

        foreach (var ci in cartItems)
        {
            var product = products[ci.Id];

            order.OrderItems.Add(new OrderItem
            {
                ProductId = ci.Id,
                Amount = ci.Quantity,
                UnitPrice = product.Price
            });
        }

        order.TotalAmount = order.OrderItems.Sum(
            oi => oi.Amount * oi.UnitPrice
        );

        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        HttpContext.Session.Remove("CartItems");

        return SuccessAndRedirect("Compra finalizada com sucesso");
    }

    // POST: Sale/RemoveItem
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveItem(int id)
    {
        var cartItems = HttpContext.Session.GetObject<List<CartItemDTO>>("CartItems") ?? [];
        var item = cartItems.FirstOrDefault(ci => ci.Id == id);

        if(item != null)
        {
            cartItems.Remove(item);
            HttpContext.Session.SetObject("CartItems", cartItems);
        }

        return RedirectToAction("Index");
    }

    // POST: Sale/Cancel
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel()
    {
        HttpContext.Session.Remove("CartItems");

        return RedirectToAction("Index");
    }

    private IActionResult ErrorAndRedirect(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction("Index");
    }

    private IActionResult SuccessAndRedirect(string message)
    {
        TempData["Success"] = message;
        return RedirectToAction("Index");
    }
}
