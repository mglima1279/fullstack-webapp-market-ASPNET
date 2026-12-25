using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EstrelaMarket.Models.DTOs;

public class ProductDTO
{
    [Required,
     MaxLength(45, ErrorMessage = "Limite de 45 carácteres excedido.")]
    public required string Name { get; set; }

    [DataType(DataType.MultilineText),
     MaxLength(500, ErrorMessage = "Limite de 500 carácteres excedido.")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "999999.99",
    ParseLimitsInInvariantCulture = true,
    ConvertValueInInvariantCulture = true,
    ErrorMessage = "O preço deve ser maior que zero e menor que 1 milhão.")]
    public required decimal Price { get; set; }

    [Required,
     Range(0,
        2147483647,
        ErrorMessage = "Valor não pode ser negativo")]
    public required int StockQuantity { get; set; }

    public Product toProduct()
    {
        var newProduct = new Product
        {
            Name = Name,
            Description = Description,
            Price = Price,
            StockQuantity = StockQuantity
        };

        return newProduct;
    }
}
