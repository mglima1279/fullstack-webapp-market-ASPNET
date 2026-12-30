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

    public Task<PagedResult<T>> CustomSearchAsync<T>(
    string? searchTerm,
    Expression<Func<Product, T>> selector,
    int page = 1,
    int pageSize = 20,
    bool onlyActive = false)
    {
        var term = searchTerm?.Trim() ?? string.Empty;
        var isNumeric = int.TryParse(term, out var searchId);

        var query = _context.Products.AsNoTracking();

        if (onlyActive)
            query = query.Where(p => p.IsActive);

        return SearchQuery.ExecuteAsync(
            query,
            term == string.Empty ? null : p =>
                p.Name.Contains(term) || (isNumeric && p.Id.ToString().StartsWith(term)),
            q => q
                .OrderByDescending(p => p.IsActive)
                .ThenBy(p => isNumeric && p.Id == searchId ? 0 : 1)
                .ThenBy(p => p.Name.StartsWith(term) ? 0 : 1)
                .ThenBy(p => p.Name)
                .ThenBy(p => p.Id),
            selector,
            page,
            pageSize);
    }
}