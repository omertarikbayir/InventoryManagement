using InventoryManagement.Core.Repositories;

namespace InventoryManagement.Core.UnitOfWork;

/// <summary>
/// Coordinates repositories and transactions following DDD principles.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<T> GetRepository<T>() where T : class;
    Task<int> SaveChangesAsync();
}
