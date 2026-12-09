using GymManagementSystem.Context;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
        where TEntity : class
    {
        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<TEntity> _Set;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _Set = _dbContext.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(
            CancellationToken ct = default)
        {
            return await _Set
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(
            Expression<Func<TEntity, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking
                ? _Set
                : _Set.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task AddAsync(
            TEntity entity,
            CancellationToken ct = default)
        {
            await _Set.AddAsync(entity, ct);
            await SaveChangesAsync(ct);
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(
            TEntity entity,
            CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken ct = default)
        {
            return await _Set.AnyAsync(predicate, ct);
        }
    }
}