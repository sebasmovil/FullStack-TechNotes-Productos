using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechNotes.Domain.User;

// Usamos el alias para tu clase User personalizada


namespace TechNotes.Application.Users.GetUsers;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly UserManager<User> _userManager;

    public GetUsersQueryHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }
  public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken ct)
{
    // 1. Traemos los usuarios
    var users = await _userManager.Users.ToListAsync(ct);
    var userDtos = new List<UserDto>();

    foreach (var u in users)
    {
        string currentRole = "Sin Rol";
        try 
        {
            // Intentamos obtener el rol, pero si falla no rompemos toda la página
            var roles = await _userManager.GetRolesAsync(u);
            currentRole = roles.FirstOrDefault() ?? "Sin Rol";
        }
        catch { /* Ignoramos el error de rol individual por ahora */ }
        
        userDtos.Add(new UserDto
        {
            Id = u.Id,
            UserName = u.UserName ?? "Sin nombre",
            Email = u.Email ?? "Sin email",
            Role = currentRole,
            IsActive = true
        });
    }

    return userDtos;
}
    
}