using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Reposatories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
        
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            {
                _dbContext = dbContext;
            }
        }

        public async Task<List<MemberShip>> GetAllMembershipWithMemberAndPLanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking().Include(M => M.Plan).Include(M => M.Member);
            if(predicate is not  null) query = query.Where(predicate);

            return await query.OrderBy(m=>m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateASync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.Where(m => m.MemberId == memberId && m.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}
