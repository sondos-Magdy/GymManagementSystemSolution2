
using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllAsync(
            Expression<Func<Plan, bool>> predicate,
            CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(
            int id,
            CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct);
    }
}
