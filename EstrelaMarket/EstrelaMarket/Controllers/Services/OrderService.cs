using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace EstrelaMarket.Controllers.Services;

public class OrderService : ISearchService
{
    private readonly DbMarketContext _context;
    public OrderService(DbMarketContext context)
    {
        _context = context;
    }
    public async Task<List<OrderDTO>> CustomSearchAsync(string? searchTerm, int limit = 20)
    {
        var term = searchTerm?.Trim() ?? string.Empty;
        var isNumeric = int.TryParse(term, out var searchId);

        var query = _context.Orders
            .AsNoTracking();

        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(u =>
                u.AuthorizingUser!.Name.Contains(term) ||
                u.AuthorizingUser.Login.Contains(term) ||
                (isNumeric && u.Id.ToString().StartsWith(term)))
                .OrderBy(u => isNumeric && u.Id == searchId ? 0 : 1)
                .ThenBy(u => isNumeric && u.Id.ToString().StartsWith(term) ? 0 : 1)
                .ThenBy(u => u.AuthorizingUser!.Name.StartsWith(term) ? 0 : 1)
                .ThenBy(u => u.AuthorizingUser!.Login.StartsWith(term) ? 0 : 1);
        }

        return await query
            .OrderBy(u => u.CreatedAt)
            .Select(u => new OrderDTO
            {
                Id = u.Id,
                CreatedAt = u.CreatedAt,
                AuthorizingUser = u.AuthorizingUser!,
                TotalAmount = u.TotalAmount,
                OrderItems = u.OrderItems.ToList()
            })
            .Take(limit)
            .ToListAsync();
    }
}
