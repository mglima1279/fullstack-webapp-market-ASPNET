using System.ComponentModel.DataAnnotations;

namespace EstrelaMarket.Models.DTOs;

public class EditUserDTO
{
    [Required, MaxLength(45, ErrorMessage = "Limite de 45 caracteres excedido.")]
    public required string Name { get; set; }

    [Required, MaxLength(255, ErrorMessage = "Limite de 255 caracteres excedido.")]
    public required string Username { get; set; }

    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "As senhas devem ser iguais.")]
    public string? ConfirmPassword { get; set; }

    public bool IsAdmin { get; set; }
}