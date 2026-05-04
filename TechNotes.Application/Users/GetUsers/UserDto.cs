using System;

namespace TechNotes.Application.Users.GetUsers;

public class UserDto
{
   public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Técnico"; // Podés hardcodearlo o traerlo de Identity
    public bool IsActive { get; set; } = true;
}
