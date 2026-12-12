using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Pedidos.Queries.ObtenerPedidoPorId;

public class ObtenerPedidoPorIdQueryHandler : IRequestHandler<ObtenerPedidoPorIdQuery, ObtenerPedidoPorIdResponse>
{
    private readonly IPedidoRepository _pedidos;

    public ObtenerPedidoPorIdQueryHandler(IPedidoRepository pedidos)
    {
        _pedidos = pedidos;
    }

    public async Task<ObtenerPedidoPorIdResponse> Handle(ObtenerPedidoPorIdQuery request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidos.GetByIdWithDetallesAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Pedido), request.Id);

        if (pedido.UsuarioId != request.UsuarioId)
            throw new DomainRuleException("No tienes permisos para ver este pedido.");

        return new ObtenerPedidoPorIdResponse
        {
            Id = pedido.Id,
            Fecha = pedido.Fecha,
            Estado = pedido.Estado.ToString(),
            Total = pedido.Total,
            Items = pedido.Detalles.Select(d => new PedidoItemDto
            {
                PrendaId = d.PrendaId,
                NombrePrenda = d.Prenda.Nombre,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Subtotal
            }).ToList()
        };
    }
}
