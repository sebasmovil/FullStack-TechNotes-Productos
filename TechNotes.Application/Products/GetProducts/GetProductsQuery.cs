using TechNotes.Application.Abstractions.RequestHandling;

namespace TechNotes.Application.Products.GetProducts;

public record GetProductsQuery() : IQuery<IReadOnlyList<ProductResponse>>;