using MiApp.Domain.Exceptions;

namespace MiApp.Domain.Entities;

public class PedidoDetalle : BaseEntity
{
    public Guid PedidoId { get; private set; }
    public Pedido Pedido { get; private set; } = null!;
    public Guid PrendaId { get; private set; }
    public Prenda Prenda { get; private set; } = null!;
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }

    // Calculated in C#, not persisted
    public decimal Subtotal => PrecioUnitario * Cantidad;

    // For EF Core
    private PedidoDetalle() { }

    // Created only through Pedido.AgregarItem
    internal static PedidoDetalle Create(Guid pedidoId, Guid prendaId, decimal precioUnitario, int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainRuleException("La cantidad debe ser mayor a cero.");

        return new PedidoDetalle
        {
            PedidoId = pedidoId,
            PrendaId = prendaId,
            PrecioUnitario = precioUnitario,
            Cantidad = cantidad
        };
    }
}
