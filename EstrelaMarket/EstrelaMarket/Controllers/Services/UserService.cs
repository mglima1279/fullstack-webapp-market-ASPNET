using EstrelaMarket.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EstrelaMarket.Controllers.Services;


public class UserService : ISearchService<User>
{
    private readonly DbMarketContext _context;

    public UserService(DbMarketContext context)
    {
        _context = context;
    }

    public async Task<List<User>> CustomSearchAsync(
        string? searchTerm, int limit = 20)
    {
        var term = searchTerm?.Trim() ?? string.Empty;
        var isNumeric = int.TryParse(term, out var searchId);

        var query = _context.Users.AsNoTracking().Include(u => u.Orders);

        return await SearchQuery.ExecuteAsync(
            query,
            term,

            string.IsNullOrEmpty(term) ? null : u =>
                u.Name.Contains(term) ||
                u.Login.Contains(term) ||
                (isNumeric && u.Id.ToString().StartsWith(term)),

            q => q
                .OrderBy(u => isNumeric && u.Id == searchId ? 0 : 1)
                .ThenByDescending(u=>u.IsActive)
                .ThenBy(u => u.Name.StartsWith(term) ? 0 : 1)
                .ThenBy(u => u.Login.StartsWith(term) ? 0 : 1)
                .ThenBy(u => u.Name),

            u => u,

            limit
        );
    }
}

