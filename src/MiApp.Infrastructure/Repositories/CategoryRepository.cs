using Microsoft.EntityFrameworkCore;
using MiApp.Application.Contracts.Persistence;
using MiApp.Infrastructure.Persistence.Contexts;

namespace MiApp.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context) => _context = context;

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        => await _context.Categories.AnyAsync(c => c.Id == id, ct);
}
