using MediatR;
using TechNotes.Application.Abstractions; // O donde tengas tu Result

namespace TechNotes.Application.Products.UpdateProduct;

public record UpdateProductCommand(
    int Id,
    string Nombre,
    string Serie,
    string Categoria,
    string Estado,
    string Description,
    int Stock) : IRequest<bool>; // Usamos bool para saber si grabó bien