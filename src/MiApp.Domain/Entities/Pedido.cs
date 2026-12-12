using MiApp.Domain.Enums;
using MiApp.Domain.Exceptions;

namespace MiApp.Domain.Entities;

public class Pedido : BaseEntity
{
    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;
    public DateTime Fecha { get; private set; }
    public EstadoPedido Estado { get; private set; }
    public decimal Total { get; private set; }

    // Items are only added through AgregarItem, so Total is always consistent
    private readonly List<PedidoDetalle> _detalles = new();
    public IReadOnlyCollection<PedidoDetalle> Detalles => _detalles.AsReadOnly();

    // For EF Core
    private Pedido() { }

    public static Pedido Create(Guid usuarioId)
    {
        if (usuarioId == Guid.Empty)
            throw new DomainRuleException("El pedido debe pertenecer a un usuario.");

        return new Pedido
        {
            UsuarioId = usuarioId,
            Fecha = DateTime.UtcNow,
            Estado = EstadoPedido.Pendiente,
            Total = 0
        };
    }

    public void AgregarItem(Prenda prenda, int cantidad)
    {
        if (Estado != EstadoPedido.Pendiente)
            throw new DomainRuleException("Solo se pueden agregar prendas a un pedido pendiente.");

        prenda.DescontarStock(cantidad); // business rule lives in the domain

        var detalle = PedidoDetalle.Create(Id, prenda.Id, prenda.Precio, cantidad);
        _detalles.Add(detalle);
        Total += detalle.Subtotal;
    }

    public void Confirmar()
    {
        if (Estado != EstadoPedido.Pendiente)
            throw new DomainRuleException("Solo se pueden confirmar pedidos pendientes.");
        if (_detalles.Count == 0)
            throw new DomainRuleException("El pedido debe contener al menos una prenda.");

        Estado = EstadoPedido.Confirmado;
    }

    public void Cancelar()
    {
        if (Estado is EstadoPedido.Enviado or EstadoPedido.Entregado)
            throw new DomainRuleException("No se puede cancelar un pedido enviado o entregado.");

        Estado = EstadoPedido.Cancelado;
    }
}
