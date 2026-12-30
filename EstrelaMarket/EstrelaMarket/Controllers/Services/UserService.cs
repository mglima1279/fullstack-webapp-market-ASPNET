using EstrelaMarket.Models;

namespace EstrelaMarket.Controllers.Services;

public class UserService : ISearchService<User>
{
    public Task<List<User>> CustomSearchAsync(string? searchTerm, int limit = 20)
    {
        throw new NotImplementedException();
    }
}
