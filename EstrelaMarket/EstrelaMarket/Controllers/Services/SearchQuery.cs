using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EstrelaMarket.Controllers.Services;

public static class SearchQuery
{
    public static async Task<List<TResult>> ExecuteAsync<TEntity, TResult>(
        IQueryable<TEntity> query,
        string? searchTerm,
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
        Expression<Func<TEntity, TResult>> selector,
        int limit = 20)
    {
        var term = searchTerm?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(term) && filter != null)
            query = query.Where(filter);

        return await orderBy(query)
            .Select(selector)
            .Take(limit)
            .ToListAsync();
    }
}
