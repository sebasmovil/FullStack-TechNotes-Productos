namespace TechNotes.Application.Notes.GetNotes;

public class GetNotesQuery : IQuery<List<NoteResponse>>
{
    public string UserId { get; }

    public GetNotesQuery(string userId)
    {
        UserId = userId;
    }
}