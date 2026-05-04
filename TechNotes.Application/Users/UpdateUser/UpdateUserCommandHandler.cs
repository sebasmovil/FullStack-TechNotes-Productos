using MediatR;
using Microsoft.AspNetCore.Identity;
using TechNotes.Domain.Abstractions;
using TechNotes.Domain.User;

namespace TechNotes.Application.Users.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly UserManager<User> _userManager;

    public UpdateUserCommandHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(request.Id);
        if (user == null) return Result.Fail("Usuario no encontrado.");

        // 1. Actualizamos datos básicos
        user.UserName = request.UserName;
        user.Email = request.Email;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded) return Result.Fail("Error al actualizar datos básicos.");

        // 2. Actualizamos el Rol (Lógica de Identity)
        var rolesActuales = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, rolesActuales);
        await _userManager.AddToRoleAsync(user, request.Role);

        return Result.Ok();
    }
}