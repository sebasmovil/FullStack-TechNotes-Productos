using System.Runtime;
using Microsoft.EntityFrameworkCore;
using TechNotes.Domain.Products;
using TechNotes.Infrastructure;

namespace TechNotes.Infrastructure.Repositories;

public class ProductRepository : IProductRepository 
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .AsNoTracking() // Mejora performance para solo lectura
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
    public async Task ClearAllAsync()
    {
        // Esta es la forma más segura de vaciar la tabla en EF Core
        var allProducts = await _context.Products.ToListAsync();
        _context.Products.RemoveRange(allProducts);
        
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Product> products)
    {
        // Entity Framework es muy eficiente con AddRange para inserciones masivas
        await _context.Set<Product>().AddRangeAsync(products);
        await _context.SaveChangesAsync();
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

    }

    public async Task<bool> DecrementStockAsync(int productId, int amount ,CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
        .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);
        if(product == null) return false;
        if(product.Stock < amount  ) return false;

        product.Stock -= amount;

        if(product.Stock <= 0)
        {
            product.Stock=0;
            product.Estado="Agotado";
        }
        _context.Products.Update(product);
       return true;
    }

    public void Delete(Product product)
{
    _context.Products.Remove(product);
    // Nota: El SaveChanges se debe llamar en el Handler mediante UnitOfWork
}

    public async Task UpdateAsync(Product product)
    {
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
    // Lógica para descontar stock automáticamente

}