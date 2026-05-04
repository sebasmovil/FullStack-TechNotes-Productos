using System;
using MediatR;
using TechNotes.Domain.Abstractions;

namespace TechNotes.Application.Users.UpdateUser;

// CAMBIAMOS DeleteUserCommand por UpdateUserCommand
public class UpdateUserCommand : IRequest<Result>
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}