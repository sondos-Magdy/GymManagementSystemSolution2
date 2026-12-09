using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Classes;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        // Member specific function

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(
            int memberId,
            DateTime now,
            CancellationToken ct = default);
    }
}