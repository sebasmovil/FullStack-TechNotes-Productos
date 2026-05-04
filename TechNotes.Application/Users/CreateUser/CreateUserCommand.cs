using System;
using MediatR;

namespace TechNotes.Application.Users.CreateUser;

public class CreateUserCommand : IRequest<Result<string>>
{
   public string FullName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Usuario"; // Valor por defecto
    public string Sector { get; set; } = string.Empty;
}
