
using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.ViewModel.Members;
using GymManagementSystem.Views.Member;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(
            IMemberRepository memberRepository,
            IMapper mapper , IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
           _membershipRepository = membershipRepository;
        }

        // Get All Members
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        // Get Member Details
        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
            int memberId,
            CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository
                .GetMemberWithCurrentOrUpcomingMembershipAsync(
                    memberId, now, ct);

            if (member is null)
                return null;

            var result = _mapper.Map<MemberDetailsViewModel>(member);

            var membership = member.MemberShips.FirstOrDefault();

            result.MembershipStatus = membership is null
                ? null
                : membership.StartDate > now
                    ? "Upcoming"
                    : "Active";

            return result;
        }

        // Create Member
        public async Task<bool> CreateMemberAsync(
            CreateMemberViewModel model,
            CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <=
                DateOnly.FromDateTime(DateTime.Now).AddYears(-16);

            if (!isOldEnough)
                return false;

            var emailExists = await _memberRepository.FirstOrDefaultAsync(
                m => m.Email == model.Email,
                ct: ct);

            if (emailExists is not null)
                return false;

            var phoneExists = await _memberRepository.FirstOrDefaultAsync(
                m => m.Phone == model.Phone,
                ct: ct);

            if (phoneExists is not null)
                return false;

            var member = _mapper.Map<Member>(model);

            await _memberRepository.AddAsync(member, ct);

            return true;
        }

        // Get Member For Update
        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(
            int id,
            CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(
                m => m.Id == id,
                tracking: true,
                ct: ct);

            if (member is null)
                return null;

            return new UpdateMemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City
            };
        }

        // Update Member
        public async Task<bool> UpdateMemberAsync(
            UpdateMemberViewModel model,
            CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(
                m => m.Id == model.Id,
                tracking: true,
                ct: ct);

            if (member is null)
                return false;

            var emailExists = await _memberRepository.FirstOrDefaultAsync(
                m => m.Email == model.Email && m.Id != model.Id,
                ct: ct);

            if (emailExists is not null)
                return false;

            var phoneExists = await _memberRepository.FirstOrDefaultAsync(
                m => m.Phone == model.Phone && m.Id != model.Id,
                ct: ct);

            if (phoneExists is not null)
                return false;

            // Update Contact Information
            member.Email = model.Email;
            member.Phone = model.Phone;

            // Update Address
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street;
            member.Address.City = model.City;

            var result = await _memberRepository.SaveChangesAsync(ct);

            return result > 0;
        }

        public async Task<bool?> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m=>m.Id == memberId, tracking: true, ct: ct);
            if (member is null) return false;
            var now = DateTime.Now;
            if(await _membershipRepository.AnyAsync(m=>m.MemberId == memberId && m.EndDate > now, ct))
                return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }
    }
}
