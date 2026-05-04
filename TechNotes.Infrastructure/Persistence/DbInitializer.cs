using System;
using Microsoft.AspNetCore.Identity;

namespace TechNotes.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedRolesAndAdminAsync(RoleManager<IdentityRole> roleManager)
    {
        // Definimos los roles de ims-stock
        string[] roles = { "Admin", "Tecnico", "Usuario" };

        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
}