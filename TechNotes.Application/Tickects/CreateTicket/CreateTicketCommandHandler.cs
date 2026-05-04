using TechNotes.Application.Abstractions.RequestHandling;
using TechNotes.Domain.Abstractions;
using TechNotes.Domain.Tickects;
using TechNotes.Domain.Products;

namespace TechNotes.Application.Tickects.CreateTicket;

// 1. Cambiamos Guid por int en la interfaz del Handler
public sealed class CreateTicketCommandHandler : ICommandHandler<CreateTicketCommand, int>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTicketCommandHandler(
        ITicketRepository ticketRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _ticketRepository = ticketRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    // 2. Cambiamos Task<Result<Guid>> por Task<Result<int>>
   public async Task<Result<int>> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
{
    // 1. Si es un pedido de insumo, descontamos stock PRIMERO
    if (request.ProductId.HasValue)
    {
        // Usamos el método que ya definiste en tu IProductRepository
        var success = await _productRepository.DecrementStockAsync(request.ProductId.Value, 1, cancellationToken);
        
        if (!success)
        {
            return Result.Fail<int>("No hay stock disponible o el producto no existe.");
        }
    }

    // 2. Creamos la entidad Ticket
    var ticket = new Ticket
    {
        Title = request.Title,
        Description = request.Description,
        UserId = request.UserId,
        SignatureBase64 = request.SignatureBase64,
        IsInsumoRequest = request.ProductId.HasValue,
        Status = "Pendiente"
    };

    try 
    {
        _ticketRepository.Add(ticket);
        
        // 3. Persistencia atómica (Unit of Work guarda el Ticket y el Stock juntos)
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Ok(ticket.Id);
    }
    catch (Exception ex)
    {
        return Result.Fail<int>($"Error al guardar: {ex.Message}");
    }
}
}