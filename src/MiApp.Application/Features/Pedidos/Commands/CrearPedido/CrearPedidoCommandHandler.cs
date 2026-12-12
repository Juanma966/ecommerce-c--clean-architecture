using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommandHandler : IRequestHandler<CrearPedidoCommand, CrearPedidoResponse>
{
    private readonly IUserRepository _usuarios;
    private readonly IPrendaRepository _prendas;
    private readonly IPedidoRepository _pedidos;
    private readonly IUnitOfWork _unitOfWork;

    public CrearPedidoCommandHandler(
        IUserRepository usuarios,
        IPrendaRepository prendas,
        IPedidoRepository pedidos,
        IUnitOfWork unitOfWork)
    {
        _usuarios = usuarios;
        _prendas = prendas;
        _pedidos = pedidos;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearPedidoResponse> Handle(CrearPedidoCommand request, CancellationToken cancellationToken)
    {
        _ = await _usuarios.GetByIdAsync(request.UsuarioId, cancellationToken)
            ?? throw new NotFoundException(nameof(Usuario), request.UsuarioId);

        // Tracked: stock changes are saved together with the order
        var prendas = await _prendas.GetByIdsAsync(request.Items.Select(i => i.PrendaId), cancellationToken);

        var pedido = Pedido.Create(request.UsuarioId);

        foreach (var item in request.Items)
        {
            var prenda = prendas.FirstOrDefault(p => p.Id == item.PrendaId)
                ?? throw new NotFoundException(nameof(Prenda), item.PrendaId);

            // Stock check, detail creation and total live in the domain
            pedido.AgregarItem(prenda, item.Cantidad);
        }

        await _pedidos.AddAsync(pedido, cancellationToken);

        // One SaveChanges = order + details + stock updates in a single transaction
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CrearPedidoResponse
        {
            Exito = true,
            Mensaje = $"Pedido #{pedido.Id} creado correctamente.",
            PedidoId = pedido.Id,
            Total = pedido.Total
        };
    }
}
