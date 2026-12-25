using EstrelaMarket.Controllers.Services;

Console.WriteLine(new BCryptService().HashString("1234"));
Console.ReadKey();