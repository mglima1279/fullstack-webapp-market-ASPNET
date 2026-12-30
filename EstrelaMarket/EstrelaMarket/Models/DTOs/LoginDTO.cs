using System.ComponentModel.DataAnnotations;

namespace EstrelaMarket.Models.DTOs;

public class LoginDTO
{
    [Required, MaxLength(255, ErrorMessage = "Limite de 255 carácteres excedido.")]
    public required string Username { get; set; }

    [Required, DataType(DataType.Password)]
    public required string Password { get; set; }
}
