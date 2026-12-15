using GymSystemDemo.ViewModels.Trainer;

namespace GymSystemDemo.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default);
        Task<UpdateTrainerViewModel> GetTrainerToUpdateAsync(int id , CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);

    }
}
