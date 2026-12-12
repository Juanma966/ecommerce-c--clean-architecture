using Microsoft.EntityFrameworkCore;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Infrastructure.Persistence.Contexts;

namespace MiApp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context) => _context = context;

    public async Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
        => await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct);

    public async Task<bool> ExistsByNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
        => await _context.Usuarios.AnyAsync(u => u.NombreUsuario == nombreUsuario, ct);

    public async Task AddAsync(Usuario usuario, CancellationToken ct = default)
        => await _context.Usuarios.AddAsync(usuario, ct);
}
