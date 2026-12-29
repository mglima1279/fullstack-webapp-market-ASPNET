using EstrelaMarket.Controllers.Extensions;
using EstrelaMarket.Controllers.Services;
using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EstrelaMarket.Controllers;

[Authorize]
public class SaleController : Controller
{
    private readonly DbMarketContext _context;
    private readonly IProductService _productService;

    public SaleController(DbMarketContext context, IProductService productService)
    {
        _context = context;
        _productService = productService;
    }

    // GET: Sale
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var model = new SaleViewModel();

        if (!string.IsNullOrWhiteSpace(search))
        {
            model.Search = search;

            model.SearchItems = await _productService.SearchProductsAsync(search);
        }

        model.Items = HttpContext.Session.GetObject<List<CartItemDTO>>("CartItems")
            ?? new(); //new empty list

        model.Total = HttpContext.Session.GetObject<decimal>("CartTotal");

        return View(model);
    }
}
