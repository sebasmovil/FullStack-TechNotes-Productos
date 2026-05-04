using System;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TechNotes.Domain.User;

namespace TechNotes.Application.Users.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>

{
    private readonly UserManager<User> _userManager;

    public DeleteUserCommandHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        
        if (user == null)
            return Result.Fail("Usuario no encontrado.");

        var result = await _userManager.DeleteAsync(user);

        return result.Succeeded 
            ? Result.Ok() 
            : Result.Fail("No se pudo eliminar el usuario.");
    }



}
