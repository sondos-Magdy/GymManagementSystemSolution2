using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Interfaces;

namespace GymManagementSystem.Reposatories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbContext)
            : base(dbContext)
        {
        }
    }
}