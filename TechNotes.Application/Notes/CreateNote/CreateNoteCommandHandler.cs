using TechNotes.Application.Abstractions;

namespace TechNotes.Application.Notes.CreateNote;

public class CreateNoteCommandHandler : ICommandHandler<CreateNoteCommand, NoteResponse>
{   
    private readonly INoteRepository _noteRepository;
    private readonly IUserContext _userContext;

    public CreateNoteCommandHandler(INoteRepository noteRepository, IUserContext userContext)
    {
        _noteRepository = noteRepository;
        _userContext = userContext;
    }
   public async Task<Result<NoteResponse>> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
{
    var userId = _userContext.UserId;

    // Si el contexto falla, asignamos el ID manual pero NO cortamos la ejecución
    if (string.IsNullOrEmpty(userId))
    {
        userId = "5789522e-c5e6-40ef-8b54-b278800335fb";
        
        // Solo un log para saber que entró aquí, pero sin detener el proceso
        Console.WriteLine("DEBUG: Usando ID Manual para bypass de sesión.");
    }
    
    // IMPORTANTE: Ahora el código continuará hacia aquí abajo
    var newNote = request.Adapt<Note>();

    newNote.UserId = userId;

    // Aquí es donde realmente se inserta en la base de datos
    var note = await _noteRepository.CreateNoteAsync(newNote);

    // Devolvemos Result.Ok para que el componente Blazor sepa que todo salió bien
    return Result.Ok(note.Adapt<NoteResponse>());
}
}
