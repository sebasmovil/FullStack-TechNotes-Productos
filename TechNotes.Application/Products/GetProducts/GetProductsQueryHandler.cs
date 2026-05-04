using TechNotes.Application.Abstractions.RequestHandling;
using TechNotes.Domain.Abstractions;
using TechNotes.Domain.Products;

namespace TechNotes.Application.Products.GetProducts;

// ... usings
internal sealed class GetProductsQueryHandler : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var productos = await _productRepository.GetAllAsync(cancellationToken);

        // Mapeamos de la Entidad (Dominio) al Response (Application)
        var response = productos.Select(p => new ProductResponse(
            p.Id,
            p.Nombre,
            p.Serie,
            p.Categoria,
            p.Estado,
            p.ImagenUrl,
            p.Stock
        )).ToList();

        return Result.Ok<IReadOnlyList<ProductResponse>>(response);
    }
}