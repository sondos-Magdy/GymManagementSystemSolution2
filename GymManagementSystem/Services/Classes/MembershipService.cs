
using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Membership;

namespace GymManagementSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMapper mapper,
            IPlanRepository planRepository,
            IMemberRepository memberRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(
            CancellationToken ct = default)
        {
            var memberships =
                await _membershipRepository.GetAllMembershipWithMemberAndPLanAsync(
                    ct: ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(
            CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(
                p => p.IsActive, ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<bool> CreateMembershipAsync(
            CreateMembershipViewModel model,
            CancellationToken ct = default)
        {
            // 1. Check Member
            var memberExists = await _memberRepository.AnyAsync(
                m => m.Id == model.MemberId, ct);

            if (!memberExists)
                return false;

            // 2. Get Plan
            var plan = await _planRepository.GetPlanByIdAsync(
                model.PlanId, ct);

            if (plan is null || !plan.IsActive)
                return false;

            // 3. Set Start Date
            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;

            if (startDate.Date < now.Date)
                return false;

            // 4. Create Membership
            var membership = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            // 5. Save Membership
            await _membershipRepository.AddAsync(membership, ct);

            return true;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > now, tracking: true, ct: ct);

            if (membership is null) return false;

            int affected;

            if (membership.StartDate > now)
            {
                affected = await _membershipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;

                affected = await _membershipRepository.SaveChangesAsync(ct);
            }

            return affected > 0;
        }
    }
}
