
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.ViewModel.Members;
using GymManagementSystem.Views.Member;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
            int memberId,
            CancellationToken ct = default);

        Task<bool> CreateMemberAsync(
            CreateMemberViewModel model,
            CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(
            int id,
            CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(
            UpdateMemberViewModel model,
            CancellationToken ct = default);

        Task<bool?> RemoveMemberAsync(int memberId , CancellationToken ct = default); 

       
    }
}
