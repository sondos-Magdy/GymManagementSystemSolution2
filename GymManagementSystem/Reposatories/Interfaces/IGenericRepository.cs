
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<IEnumerable<TEntity>> GetAllAsync(
            CancellationToken ct = default);

        Task<bool> AnyAsync(
    Expression<Func<TEntity, bool>> predicate,
    CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default);

        Task AddAsync(
            TEntity entity,
            CancellationToken ct = default);

        Task<int> SaveChangesAsync(
            CancellationToken ct = default);

        Task<int> DeleteAsync(
            TEntity entity,
            CancellationToken ct = default);
    }
}
