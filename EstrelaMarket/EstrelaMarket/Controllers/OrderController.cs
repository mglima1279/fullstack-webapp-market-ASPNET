using EstrelaMarket.Controllers.Services;
using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstrelaMarket.Controllers;

[Authorize]
public class OrderController : Controller
{
    private readonly DbMarketContext _context;
    private readonly IOrderService _orderService;

    public OrderController(DbMarketContext context, IOrderService orderService)
    {
        _context = context;
        _orderService = orderService;
    }

    // GET: Order
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var model = new OrderViewModel
        {
            Search = search,

            Items = await _orderService.SearchOrdersAsync(search)
        };

        return View(model);
    }

    // GET: Order/{id}
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var existingOrder = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Include(o => o.AuthorizingUser)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Select(o => new OrderDTO
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                AuthorizingUser = o.AuthorizingUser!,
                TotalAmount = o.TotalAmount,
                OrderItems = o.OrderItems.ToList()
            })
            .FirstOrDefaultAsync();

        if (existingOrder == null)
            return NotFound();

        return View(existingOrder);
    }
}
