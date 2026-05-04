using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechNotes.Domain.Notes;
using TechNotes.Domain.Products;

using TechNotes.Domain.Abstractions;
using Microsoft.AspNetCore.Identity;
using TechNotes.Domain.Tickects;
using TechNotes.Domain.User;

namespace TechNotes.Infrastructure;

// Nota: IdentityDbContext ya trae una propiedad 'Users', por eso usamos 'new' para la interfaz
public class ApplicationDbContext : IdentityDbContext<User , IdentityRole, string>, IApplicationDbContext, IUnitOfWork
{

      public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    public DbSet<Note> Notes { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Ticket> Tickets { get; set; }

    // Esta es la forma correcta de exponer los usuarios sin errores de conversión
    public DbSet<TUser> GetUsers<TUser>() where TUser : class => Set<TUser>();
   
  
    
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Product>().Property(p => p.Nombre).HasMaxLength(100);
        modelBuilder.Entity<Product>().Property(p => p.Serie).HasMaxLength(50);
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18,2);
    }
}