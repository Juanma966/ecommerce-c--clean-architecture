using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Ropa.Commands.EliminarPrenda;

public class EliminarPrendaCommandHandler : IRequestHandler<EliminarPrendaCommand, EliminarPrendaResponse>
{
    private readonly IPrendaRepository _prendas;
    private readonly IPedidoRepository _pedidos;
    private readonly IUnitOfWork _unitOfWork;

    public EliminarPrendaCommandHandler(IPrendaRepository prendas, IPedidoRepository pedidos, IUnitOfWork unitOfWork)
    {
        _prendas = prendas;
        _pedidos = pedidos;
        _unitOfWork = unitOfWork;
    }

    public async Task<EliminarPrendaResponse> Handle(EliminarPrendaCommand request, CancellationToken cancellationToken)
    {
        var prenda = await _prendas.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Prenda), request.Id);

        // Order details keep a reference to the garment (FK Restrict)
        if (await _pedidos.ExistsWithPrendaAsync(request.Id, cancellationToken))
            throw new DomainRuleException("No se puede eliminar una prenda que forma parte de pedidos.");

        _prendas.Remove(prenda);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new EliminarPrendaResponse
        {
            Exito = true,
            Mensaje = $"Prenda con ID {request.Id} eliminada correctamente."
        };
    }
}
