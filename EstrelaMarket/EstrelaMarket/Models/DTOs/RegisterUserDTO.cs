using System.ComponentModel.DataAnnotations;

namespace EstrelaMarket.Models.DTOs;

public class RegisterUserDTO
{
    [Required, MaxLength(45, ErrorMessage = "Limite de 45 carácteres excedido.")]
    public required string Name { get; set; }

    [Required, MaxLength(255, ErrorMessage = "Limite de 255 carácteres excedido.")]
    public required string Username { get; set; }

    [Required, DataType(DataType.Password)]
    public required string Password { get; set; }

    [Required, DataType(DataType.Password)]

    [Compare(nameof(Password), ErrorMessage = "As senhas devem ser iguais.")]
    public required string ConfirmPassword { get; set; }

    [Required]
    public required bool IsAdmin { get; set; }

    public User ToUser()
    {
        var newUser = new User()
        {
            Name = this.Name,
            Login = this.Username,
            IsAdmin = this.IsAdmin,
        };

        return newUser;
    }
}
