namespace TechNotes.Application.Products.GetProducts;

// Usamos record porque es un objeto de solo lectura para transportar datos
public record ProductResponse(
    int Id,
    string Nombre,
    string Serie,
    string Categoria,
    string Estado,
    string ImagenUrl,
    int Stock);