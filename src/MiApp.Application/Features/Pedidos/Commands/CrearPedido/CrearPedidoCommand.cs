using MediatR;

namespace MiApp.Application.Features.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommand : IRequest<CrearPedidoResponse>
{
    public Guid UsuarioId { get; set; }
    public List<CrearPedidoItemDto> Items { get; set; } = new();
}

public class CrearPedidoItemDto
{
    public Guid PrendaId { get; set; }
    public int Cantidad { get; set; }
}
