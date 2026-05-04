using System;
using Microsoft.EntityFrameworkCore;

using TechNotes.Domain.Notes;
using TechNotes.Infrastructure;

namespace TechNotes.Infrastructure.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly ApplicationDbContext _context;

    public NoteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Note>> GetAllNotesAsync()
    {
        return await _context.Notes.ToListAsync();
    }

    public async Task<Note> CreateNoteAsync(Note note)
    {
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<Note?> GetNoteByIdAsync(int id)
    {
       return await _context.Notes.FindAsync(id);
    }

public async Task<Note?> UpdateNoteAsync(Note note)
{
    // Buscamos la nota directamente desde el contexto para que EF la rastree
    var noteToUpdate = await _context.Notes.FindAsync(note.Id);

    if (noteToUpdate is null)
    {
        return null;
    }

    // Actualizamos solo los valores que cambiaron
    noteToUpdate.Title = note.Title;
    noteToUpdate.Content = note.Content;
    noteToUpdate.PublishedAt = note.PublishedAt;
    noteToUpdate.IsPublished = note.IsPublished;
    
    // Recomendación: Usa UtcNow para evitar líos de zona horaria en el servidor
    noteToUpdate.UpdatedAt = DateTime.UtcNow;

    // No es necesario llamar a _context.Notes.Update() 
    // EF ya sabe que noteToUpdate cambió porque la obtuvo mediante FindAsync
    await _context.SaveChangesAsync();

    return noteToUpdate;
}
    

    public async Task<bool> DeleteNoteAsync(int id)
    {
        var noteToDelete = await GetNoteByIdAsync(id);
        if(noteToDelete is null)
        {
            return false;
        }
        _context.Notes.Remove(noteToDelete);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Note>> GetNotesByUserIdAsync(string userId)
    {
        return await _context.Notes
        .Where(n => n.UserId == userId)
        .ToListAsync();
    }
}
