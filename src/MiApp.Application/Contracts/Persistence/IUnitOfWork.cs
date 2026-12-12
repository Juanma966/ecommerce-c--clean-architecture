namespace MiApp.Application.Contracts.Persistence;

/// <summary>
/// Commits every change tracked by the repositories in a single transaction.
/// Repositories only add/remove; handlers decide when to save.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
