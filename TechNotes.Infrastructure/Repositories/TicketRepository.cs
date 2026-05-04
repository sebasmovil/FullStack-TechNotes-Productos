using TechNotes.Domain.Tickects; // Asegúrate de que coincida con tu carpeta en Domain
using TechNotes.Infrastructure.Persistence; // O donde tengas tu ApplicationDbContext

namespace TechNotes.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly ApplicationDbContext _context;

    public TicketRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(Ticket ticket)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Ticket>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Ticket?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public void Update(Ticket ticket)
    {
        throw new NotImplementedException();
    }

    // Aquí implementa los métodos que te pida la interfaz. 
    // Por ahora, para que compile, puedes dejarlos así:
    /*
    public async Task AddAsync(Ticket ticket) 
    {
        await _context.Set<Ticket>().AddAsync(ticket);
    }
    */
}