using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Plans;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService( IPlanRepository planRepository , IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var Plans = await _planRepository.GetAllAsync();
            return Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,
            }) .OrderBy(p=>p.DurationDays);
        }

        public async Task<UpdatePLanViewModel?> GetPLanViewModelAsync(int PlanId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(PlanId, ct);

            if (plan is null || !plan.IsActive) return null;

            if (await _membershipRepository.AnyAsync(m => m.PlanId == PlanId && m.EndDate > DateTime.Now , ct))
                return null ;

            return new UpdatePLanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };

        }

      

       

        public async Task<bool> UpdatePlanAsync(int Id, UpdatePLanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(Id, ct);

            if (plan is null || !plan.IsActive) return false;

            if (await _membershipRepository.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct))
                return false;

            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) >0;

        }
        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct)>0;
        }

    }
}
