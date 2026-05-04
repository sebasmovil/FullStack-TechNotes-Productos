using TechNotes.Domain.Abstractions; // Para usar Result si lo necesitas

namespace TechNotes.Domain.Products;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> DecrementStockAsync(int productId, int amount, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<Product> products);
    Task ClearAllAsync(); // Agrega esta línea
    
    Task UpdateAsync(Product product);

   void Add(Product product);
    void Update(Product product);
    void Delete(Product product);


}