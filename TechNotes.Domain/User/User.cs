using Microsoft.AspNetCore.Identity;
using TechNotes.Domain.Notes;
using TechNotes.Domain.User;


namespace TechNotes.Domain.User;
public class User : IdentityUser, IUser
{
    public List<Note> Notes { get; set; } = new List<Note>();
}
