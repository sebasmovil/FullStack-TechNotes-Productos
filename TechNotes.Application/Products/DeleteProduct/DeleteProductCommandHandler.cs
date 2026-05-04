using System;
using TechNotes.Domain.Products;


namespace TechNotes.Application.Products.DeleteProduct;

internal sealed class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand>
{
    // 1. Declaramos las variables privadas
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    // 2. Creamos el constructor para que .NET nos inyecte las dependencias
    public DeleteProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }
public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
{
    // 1. Buscamos el producto en la DB
    var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);

    if (product is null)
    {
        // Usamos Fail(string) según tu clase Result
        return Result.Fail("El producto no existe."); 
    }

    // 2. Lo marcamos para borrar en el repositorio
    _productRepository.Delete(product);

    // 3. PERSISTENCIA: Esto es lo que faltaba para que se borre de verdad
    await _unitOfWork.SaveChangesAsync(cancellationToken);

    // Usamos Ok() según tu clase Result
    return Result.Ok();
}
}