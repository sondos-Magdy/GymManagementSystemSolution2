
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        public PlanRepository(GymDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(
            Expression<Func<Plan, bool>>? predicate = null,
            CancellationToken ct = default)
        {
            IQueryable<Plan> query = _Set.AsNoTracking();

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return await _Set.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
