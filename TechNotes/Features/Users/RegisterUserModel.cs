using System;
using System.ComponentModel.DataAnnotations;

namespace TechNotes.Features.Users;

public class RegisterUserModel
{   
    [Required(ErrorMessage = "Nombre de usuario requerido")]
    public string Username {get;set;} = string.Empty;

    [Required(ErrorMessage = "Email requerido")]
    [EmailAddress]
    public string Email {get;set;} = string.Empty;

     [Required(ErrorMessage = "password requerido")]
    public string Password {get;set;} = string.Empty;
    
    [Required(ErrorMessage ="Confirmar Clave")]
    [Compare("Password",ErrorMessage ="La clave no coincide")]
    public string ConfirmPassword{get;set;}= string.Empty;

}
