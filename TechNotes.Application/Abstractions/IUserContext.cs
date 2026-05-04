namespace TechNotes.Application.Abstractions;

public interface IUserContext
{
    string? UserId { get; }
    bool IsAuthenticated { get; }
}