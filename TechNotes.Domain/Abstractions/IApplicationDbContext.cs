using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using TechNotes.Domain.Products;

namespace TechNotes.Domain.Abstractions;

public interface IApplicationDbContext
{
    // Cambiamos a IdentityUser para que Domain no necesite conocer a Infrastructure
   // DbSet<IdentityUser> Users { get; } 
   DbSet<TUser> GetUsers<TUser>() where TUser : class;
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}