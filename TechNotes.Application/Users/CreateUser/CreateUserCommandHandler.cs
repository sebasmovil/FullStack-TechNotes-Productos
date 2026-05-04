using MediatR;
using Microsoft.AspNetCore.Identity;
using TechNotes.Domain.Abstractions;
using TechNotes.Domain.User;


namespace TechNotes.Application.Users.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<string>>
{
    private readonly UserManager<User> _userManager;
    // Necesitamos el RoleManager para asegurar que los roles existan (opcional pero recomendado)
    // Por ahora solo usaremos el UserManager que ya tiene métodos para asignar roles.

    public CreateUserCommandHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<string>> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var user = new User 
        {
            UserName = request.UserName,
            Email = request.Email,
            EmailConfirmed = true // Marcamos como confirmado para evitar bloqueos
        };

        // 1. Crear el usuario con su contraseña
        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded) 
        {
            // Identity nos da una lista de por qué falló (ej: contraseña muy corta)
            // Tomamos el primer error para informar al frontend
            var error = result.Errors.FirstOrDefault()?.Description ?? "Error al crear usuario";
            return Result.Fail<string>(error);
        }

        // 2. ASIGNAR EL ROL (Crítico para tu sistema de stock)
        if (!string.IsNullOrEmpty(request.Role))
        {
            // AddToRoleAsync se encarga de vincular el usuario con el rol en AspNetUserRoles
            await _userManager.AddToRoleAsync(user, request.Role);
        }

        return Result.Ok(user.Id);
    }
}