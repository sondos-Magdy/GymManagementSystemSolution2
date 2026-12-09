using GymManagementSystem.Entities;
using GymManagementSystem.ViewModel.Plans;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<UpdatePLanViewModel?> GetPLanViewModelAsync(int PlanId , CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int Id , UpdatePLanViewModel model , CancellationToken ct = default);

        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
