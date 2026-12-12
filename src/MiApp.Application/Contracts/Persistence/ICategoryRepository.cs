namespace MiApp.Application.Contracts.Persistence;

public interface ICategoryRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
}
