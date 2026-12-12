using MiApp.Domain.Entities;

namespace MiApp.Application.Contracts.Persistence;

public interface IPrendaRepository
{
    /// <summary>Tracked entity, for commands that modify it.</summary>
    Task<Prenda?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Tracked entities, for commands that modify them.</summary>
    Task<IReadOnlyList<Prenda>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

    /// <summary>Read-only, with its category loaded.</summary>
    Task<Prenda?> GetByIdWithCategoryAsync(Guid id, CancellationToken ct = default);

    /// <summary>Read-only, with categories loaded.</summary>
    Task<IReadOnlyList<Prenda>> GetAllWithCategoryAsync(CancellationToken ct = default);

    Task AddAsync(Prenda prenda, CancellationToken ct = default);
    void Remove(Prenda prenda);
}
