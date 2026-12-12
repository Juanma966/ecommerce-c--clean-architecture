using MediatR;

namespace MiApp.Application.Features.Pedidos.Queries.ObtenerPedidoPorId;

public class ObtenerPedidoPorIdQuery : IRequest<ObtenerPedidoPorIdResponse>
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
}
