using System;
using System.ComponentModel.DataAnnotations;

namespace TechNotes.Features.Users;

public class LoginUserModel
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
    public string? UserName { get; set; } // Cambiado a string?

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [DataType(DataType.Password)]
    public string? Password { get; set; } // Cambiado a string?
}