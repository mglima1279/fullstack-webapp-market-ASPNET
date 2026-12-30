using EstrelaMarket.Models;
using Microsoft.EntityFrameworkCore;

namespace EstrelaMarket.Controllers.Services;

public class UserService : ISearchService<User>
{
    private readonly DbMarketContext _context;

    public UserService(DbMarketContext context)
    {
        _context = context;
    }

    public Task<PagedResult<User>> CustomSearchAsync(
        string? searchTerm, int page = 1, int pageSize = 20)
    {
        var term = searchTerm?.Trim() ?? string.Empty;
        var isNumeric = int.TryParse(term, out var searchId);

        var query = _context.Users.AsNoTracking().Include(u => u.Orders);

        return SearchQuery.ExecuteAsync(
            query,
            term == string.Empty ? null : u =>
                u.Name.Contains(term) ||
                u.Login.Contains(term) ||
                (isNumeric && u.Id.ToString().StartsWith(term)),
            q => q
                .OrderBy(u => isNumeric && u.Id == searchId ? 0 : 1)
                .ThenByDescending(u => u.IsActive)
                .ThenBy(u => u.Name.StartsWith(term) ? 0 : 1)
                .ThenBy(u => u.Login.StartsWith(term) ? 0 : 1)
                .ThenBy(u => u.Name)
                .ThenBy(u => u.Id),
            u => u,
            page,
            pageSize);
    }
}