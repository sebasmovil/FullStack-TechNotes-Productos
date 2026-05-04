using System;

namespace TechNotes.Domain.Tickects;

public interface ITicketRepository
{
    // El Handler busca este método para agregar el ticket
    void Add(Ticket ticket); 
    
    Task<List<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(int id);
    void Update(Ticket ticket);
    Task<bool> DeleteAsync(int id);
}
