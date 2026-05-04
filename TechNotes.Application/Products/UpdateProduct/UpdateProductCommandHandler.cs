using MediatR;
using TechNotes.Domain.Products;

namespace TechNotes.Application.Products.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public UpdateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var producto = await _repository.GetByIdAsync(request.Id);
        if (producto == null) return false;

        // Actualizamos las propiedades
        producto.Nombre = request.Nombre;
        producto.Serie = request.Serie;
        producto.Categoria = request.Categoria;
        producto.Estado = request.Estado;
        producto.Description = request.Description;
        producto.Stock = request.Stock;

        // Guardamos en la DB
        await _repository.UpdateAsync(producto);
        return true;
    }
}