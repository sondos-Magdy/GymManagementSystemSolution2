using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetAllAsync(
            CancellationToken ct = default);

        Task<Trainer?> FirstOrDefaultAsync(
            Expression<Func<Trainer, bool>> predicate,
            bool tracking = false,
            CancellationToken ct = default);

        Task AddAsync(
            Trainer trainer,
            CancellationToken ct = default);
    }
}
