using MiApp.Domain.Entities;

namespace MiApp.Application.Contracts.Persistence;

public interface IPedidoRepository
{
    /// <summary>Read-only, with its details and each detail's garment loaded.</summary>
    Task<Pedido?> GetByIdWithDetallesAsync(Guid id, CancellationToken ct = default);

    Task<bool> ExistsWithPrendaAsync(Guid prendaId, CancellationToken ct = default);

    Task AddAsync(Pedido pedido, CancellationToken ct = default);
}
