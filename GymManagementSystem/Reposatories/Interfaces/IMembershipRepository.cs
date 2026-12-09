using GymManagementSystem.Entities;
using System.Linq.Expressions;
using System.Xml.Serialization;

namespace GymManagementSystem.Reposatories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
     Task<List<MemberShip>> GetAllMembershipWithMemberAndPLanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
    
    Task<DateTime?> GetLatestEndDateASync(int memberId, DateTime now, CancellationToken ct = default);
    } 
}

