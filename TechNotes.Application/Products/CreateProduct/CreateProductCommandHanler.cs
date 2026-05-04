
using TechNotes.Application.Abstractions; 
using TechNotes.Domain.Abstractions;
using TechNotes.Domain.Products;
using TechNotes.Application.Abstractions.RequestHandling; // Asegúrate de tener este para ICommandHandler

namespace TechNotes.Application.Products.CreateProduct;

// 1. Cambiamos la interfaz a <CreateProductCommand, int>
 sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    // 2. Cambiamos el retorno a Task<Result<int>>
    public async Task<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        { 
            // 3. ELIMINAMOS Id = Guid.NewGuid()
            // Al ser int, SQL Server lo genera solo. No pongas nada aquí.
            Nombre = request.Nombre,
            Serie = request.Serie,
            Categoria = request.Categoria,
            Estado = request.Estado,
            ImagenUrl = request.ImagenUrl ?? string.Empty,
            Stock = request.Stock
        };

        _context.Products.Add(product);
        
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Cambiamos Result.Ok<Guid> por Result.Ok<int>
        // product.Id ahora es un int autoincremental
        return Result.Ok<int>(product.Id);
    }
}