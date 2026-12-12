using Microsoft.EntityFrameworkCore;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Infrastructure.Persistence.Contexts;

namespace MiApp.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;

    public PedidoRepository(ApplicationDbContext context) => _context = context;

    // Eager loading: order + details + garment of each detail
    public async Task<Pedido?> GetByIdWithDetallesAsync(Guid id, CancellationToken ct = default)
        => await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Prenda)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<bool> ExistsWithPrendaAsync(Guid prendaId, CancellationToken ct = default)
        => await _context.PedidoDetalles.AnyAsync(d => d.PrendaId == prendaId, ct);

    public async Task AddAsync(Pedido pedido, CancellationToken ct = default)
        => await _context.Pedidos.AddAsync(pedido, ct);
}
