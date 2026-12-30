namespace EstrelaMarket.Models;

public class UserViewModel
{
    public List<User> Users { get; set; } = [];
    public Pagination Pagination { get; set; } = new(1, 20, 0);
    public string? Search { get; set; }
}
