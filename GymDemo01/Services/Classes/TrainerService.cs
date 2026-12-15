using AutoMapper;
using AutoMapper.Execution;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Trainer;

namespace GymSystemDemo.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepo;
        private readonly IMapper mapper;

        public TrainerService(ITrainerRepository TrainerRepo , IMapper mapper)
        {
            trainerRepo = TrainerRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);

            var trainerVM = mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
            return trainerVM;
        }

        public async Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id , ct); 
            if (trainer == null) return null;
           
            var trainerVM = mapper.Map<TrainerDetailsViewModel>(trainer);
            return trainerVM;
        }
      
        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await trainerRepo.CheckEmailPhoneAsync(M => M.Email == createTrainer.Email))
                return false;

            if (await trainerRepo.CheckEmailPhoneAsync(M => M.Phone == createTrainer.Phone))
                return false;

            var trainer = mapper.Map<Trainer>(createTrainer);
          
            var result = await trainerRepo.AddAsync(trainer, ct) > 0;
            return result;

        }
      
        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id, ct: ct);
            if (trainer == null) return false;

            if (await trainerRepo.CheckEmailPhoneAsync(M => M.Email == updateTrainer.Email && M.Id != id))
                return false;
            if (await trainerRepo.CheckEmailPhoneAsync(M => M.Phone == updateTrainer.Phone && M.Id != id))
                return false;

            mapper.Map(updateTrainer, trainer);

            return await trainerRepo.UpdateAsync(ct) > 0;
        }

        public async Task<UpdateTrainerViewModel> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(T => T.Id == id , ct : ct);

            if (trainer is null) return null;

            var trainerVM = mapper.Map<UpdateTrainerViewModel>(trainer);
            return trainerVM;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if (trainer is null) return false;


            if (await trainerRepo.HasSessionsAsync(id, ct))
                return false;

            return await trainerRepo.DeleteAsync(trainer, ct) > 0;
        }
    }
}
