using InventoryManagement.Core.Data;
using InventoryManagement.Core.Repositories;

namespace InventoryManagement.Core.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly InventoryDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(InventoryDbContext context)
    {
        _context = context;
    }

    public IRepository<T> GetRepository<T>() where T : class
    {
        if (!_repositories.ContainsKey(typeof(T)))
        {
            _repositories[typeof(T)] = new Repository<T>(_context);
        }
        return (IRepository<T>)_repositories[typeof(T)];
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
