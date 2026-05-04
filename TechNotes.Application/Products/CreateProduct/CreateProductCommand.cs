using TechNotes.Application.Abstractions.RequestHandling;

namespace TechNotes.Application.Products.CreateProduct;

public record CreateProductCommand(
    string Nombre,
    string Serie,
    string Categoria,
    string Estado,
    string ImagenUrl,
    int Stock
    
    ) : ICommand<int>; 
    // Usamos Guid o int dependiendo de cómo definiste tu interfaz ICommand