using Microsoft.EntityFrameworkCore;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Infrastructure.Persistence.Contexts;

namespace MiApp.Infrastructure.Repositories;

public class PrendaRepository : IPrendaRepository
{
    private readonly ApplicationDbContext _context;

    public PrendaRepository(ApplicationDbContext context) => _context = context;

    public async Task<Prenda?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Prendas.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Prenda>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().ToList();
        return await _context.Prendas
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public async Task<Prenda?> GetByIdWithCategoryAsync(Guid id, CancellationToken ct = default)
        => await _context.Prendas
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Prenda>> GetAllWithCategoryAsync(CancellationToken ct = default)
        => await _context.Prendas
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.Nombre)
            .ToListAsync(ct);

    public async Task AddAsync(Prenda prenda, CancellationToken ct = default)
        => await _context.Prendas.AddAsync(prenda, ct);

    public void Remove(Prenda prenda)
        => _context.Prendas.Remove(prenda);
}
