using System.ComponentModel.DataAnnotations;

namespace EstrelaMarket.Models.DTOs;

public class CartItemDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    static public CartItemDTO FromProduct(Product product)
    {
        var cartItemDTO = new CartItemDTO
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };

        return cartItemDTO;
    }
}
