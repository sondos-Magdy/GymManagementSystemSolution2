using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Reposatories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(
            int memberId,
            DateTime now,
            CancellationToken ct = default)
        {
            return await _Set
                .AsNoTracking()
                .Include(m => m.MemberShips
                    .Where(mp => mp.EndDate > now)
                    .OrderBy(mp => mp.StartDate)
                    .Take(1))
                .ThenInclude(mp => mp.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }
    }
}