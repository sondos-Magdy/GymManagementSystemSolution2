using AutoMapper;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Classes;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Trainers;
using GymManagementSystem.Views.Trainer;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(
            ITrainerRepository trainerRepository,
            IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(
            int trainerId,
            CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(
                t => t.Id == trainerId, ct: ct);

            if (trainer is null)
                return null;

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel model,
            CancellationToken ct = default)
        {
            var exists = await _trainerRepository.FirstOrDefaultAsync(
                t => t.Email == model.Email || t.Phone == model.Phone,
                ct: ct);

            if (exists is not null)
                return false;

            var trainer = _mapper.Map<Trainer>(model);

            try
            {
                await _trainerRepository.AddAsync(trainer, ct);
            }
            catch (DbUpdateException)
            {
                return false;
            }

            return true;
        }

            public async Task<TrainerToUpdateViewModel?> GetTrainerToEditAsync(
    int trainerId,
    CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(
                t => t.Id == trainerId,
                ct: ct);

            if (trainer is null)
                return null;

            return _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }
        public async Task<bool> UpdateTrainerAsync(
            TrainerToUpdateViewModel model,
            CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(
                t => t.Id == model.Id,
                tracking: true,
                ct: ct);

            if (trainer is null)
                return false;

            var exists = await _trainerRepository.FirstOrDefaultAsync(
                t => (t.Email == model.Email || t.Phone == model.Phone)
                     && t.Id != model.Id,
                ct: ct);

            if (exists is not null)
                return false;

            _mapper.Map(model, trainer);

            var result = await _trainerRepository.SaveChangesAsync(ct);

            return result > 0;
        }
        public async Task<bool> DeleteTrainerAsync(
    int trainerId,
    CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(
                t => t.Id == trainerId,
                tracking: true,
                ct: ct);

            if (trainer is null)
                return false;

            try
            {
                var result = await _trainerRepository.DeleteAsync(trainer, ct);
                return result > 0;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }
    }
    
}
    
    

