using MiApp.Domain.Entities;

namespace MiApp.Application.Contracts.Persistence;

public interface IUserRepository
{
    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);
    Task<bool> ExistsByNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default);
    Task AddAsync(Usuario usuario, CancellationToken ct = default);
}
