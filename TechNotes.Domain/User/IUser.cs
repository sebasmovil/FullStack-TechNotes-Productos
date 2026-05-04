namespace TechNotes.Domain.User;

public interface IUser
{
    string Id { get; set; } // Sin el ? para que coincida con Identity
    string? UserName { get; set; } // Usa UserName, NO 'User'
    string? Email { get; set; }
    List<TechNotes.Domain.Notes.Note> Notes { get; set; }
}