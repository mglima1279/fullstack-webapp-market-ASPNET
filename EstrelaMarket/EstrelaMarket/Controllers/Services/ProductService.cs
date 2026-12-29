using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace EstrelaMarket.Controllers.Services;

public class ProductService : IProductService
{
    private readonly DbMarketContext _context;
    public ProductService(DbMarketContext context)
    {
        _context = context;
    }

    public async Task<List<CartItemDTO>> SearchProductsAsync(string? searchTerm, int limit = 20)
    {
        var termo = searchTerm?.Trim() ?? string.Empty;
        var isNumeric = int.TryParse(termo, out var searchId);

        var query = _context.Products.AsNoTracking().Where(p => p.IsActive && p.StockQuantity>0);

        if (!string.IsNullOrEmpty(termo))
        {
            query = query.Where(p =>
                p.Name.Contains(termo) ||
                (isNumeric && p.Id.ToString().StartsWith(termo)));
        }

        return await query
            .OrderBy(p => isNumeric && p.Id == searchId ? 0 : 1)
            .ThenBy(p => isNumeric && p.Id.ToString().StartsWith(termo) ? 0 : 1)
            .ThenBy(p => p.Name.StartsWith(termo) ? 0 : 1)
            .ThenBy(p => p.Name)
            .Select(p => new CartItemDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            })
            .Take(limit)
            .ToListAsync();
    }
}
