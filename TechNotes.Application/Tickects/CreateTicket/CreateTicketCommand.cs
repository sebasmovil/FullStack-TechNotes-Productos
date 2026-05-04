using TechNotes.Application.Abstractions.RequestHandling;

namespace TechNotes.Application.Tickects.CreateTicket;

// El ICommand debe devolver int
public sealed record CreateTicketCommand(
    string Title,
    string Description,
    string UserId,
    int? ProductId, // Cambiado a int?
    string? SignatureBase64
) : ICommand<int>;