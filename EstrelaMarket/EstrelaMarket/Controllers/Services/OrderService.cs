using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EstrelaMarket.Controllers.Services;


public class OrderService : ISearchService<OrderDTO>
{
    private readonly DbMarketContext _context;

    public OrderService(DbMarketContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDTO>> CustomSearchAsync(
        string? searchTerm, int limit = 20)
    {
        var term = searchTerm?.Trim() ?? string.Empty;
        var isNumeric = int.TryParse(term, out var searchId);

        var query = _context.Orders.AsNoTracking();

        return await SearchQuery.ExecuteAsync(
            query,
            term,

            string.IsNullOrEmpty(term) ? null : o =>
                o.AuthorizingUser!.Name.Contains(term) ||
                o.AuthorizingUser.Login.Contains(term) ||
                (isNumeric && o.Id.ToString().StartsWith(term)),

            q => q
                .OrderBy(o => isNumeric && o.Id == searchId ? 0 : 1)
                .ThenBy(o => isNumeric && o.Id.ToString().StartsWith(term) ? 0 : 1)
                .ThenBy(o => o.AuthorizingUser!.Name.StartsWith(term) ? 0 : 1)
                .ThenBy(o => o.AuthorizingUser!.Login.StartsWith(term) ? 0 : 1)
                .ThenByDescending(o => o.CreatedAt),

            o => new OrderDTO
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                AuthorizingUser = o.AuthorizingUser!,
                TotalAmount = o.TotalAmount,
                OrderItems = o.OrderItems.ToList()
            },

            limit
        );
    }
}
