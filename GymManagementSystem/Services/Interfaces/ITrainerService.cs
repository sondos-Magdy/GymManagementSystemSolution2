using GymManagementSystem.Views.Trainer;
using GymManagementSystem.ViewModel.Trainers;

namespace GymManagementSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default);

        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(
            int trainerId,
            CancellationToken ct = default);

        Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel model,
            CancellationToken ct = default);

        Task<TrainerToUpdateViewModel?> GetTrainerToEditAsync(
    int trainerId,
    CancellationToken ct = default);

        Task<bool> UpdateTrainerAsync(
            TrainerToUpdateViewModel model,
            CancellationToken ct = default);

        Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default);
    }
}
