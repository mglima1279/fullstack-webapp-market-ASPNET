using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EstrelaMarket.Controllers.Services;

public class ProductService
{
    private readonly DbMarketContext _context;

    public ProductService(DbMarketContext context)
    {
        _context = context;
    }

    public async Task<List<T>> CustomSearchAsync<T>(
        string? searchTerm,
        Expression<Func<Product, T>> selector,
        int limit = 20)
    {
        var term = searchTerm?.Trim() ?? string.Empty;

        var isNumeric = int.TryParse(term, out var searchId);

        var query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(p =>
                p.Name.Contains(term) ||
                (isNumeric && p.Id.ToString().StartsWith(term)));
        }

        return await query
            .OrderBy(p => isNumeric && p.Id == searchId ? 0 : 1)
            .ThenBy(p => p.Name.StartsWith(term) ? 0 : 1)
            .ThenBy(p => p.Name)
            .Select(selector)
            .Take(limit)
            .ToListAsync();
    }
}