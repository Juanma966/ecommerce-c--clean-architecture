using MiApp.Domain.Entities;

namespace MiApp.Application.Contracts.Persistence;

public interface IClienteRepository
{
    Task<Cliente?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Cliente cliente, CancellationToken ct = default);
}
