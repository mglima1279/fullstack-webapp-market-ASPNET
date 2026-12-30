namespace EstrelaMarket.Controllers.Services;

public interface IHashService
{
    public bool HashMatch(string raw, string hash);

    public string HashString(string txt);
}
