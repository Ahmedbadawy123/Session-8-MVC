using AutoMapper;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Session;
using GymSystemDemo.ViewModels.Trainer;

namespace GymSystemDemo.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IGenericRepository<Session> sessionRepo;
        private readonly IGenericRepository<Trainer> trainerRepo;
        private readonly IMapper mapper;

        public SessionService(
            IGenericRepository<Session> sessionRepo,
            IGenericRepository<Trainer> trainerRepo,
            IMapper mapper)
        {
            this.sessionRepo = sessionRepo;
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await sessionRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return null;

            return mapper.Map<SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return null;

            if (session.StartDate <= DateTime.Now) return null;

            return mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (createSession.StartDate <= DateTime.Now) return false;
            if (createSession.EndDate <= createSession.StartDate) return false;

            var trainer = await trainerRepo.GetByIdAsync(createSession.TrainerId, ct);
            if (trainer is null) return false;

            var session = mapper.Map<Session>(createSession);
            session.CreatedAt = DateTime.Now;

            return await sessionRepo.AddAsync(session, ct) > 0;
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return false;

            if (session.StartDate <= DateTime.Now) return false;
            if (updateSession.StartDate <= DateTime.Now) return false;
            if (updateSession.EndDate <= updateSession.StartDate) return false;

            var trainer = await trainerRepo.GetByIdAsync(updateSession.TrainerId, ct);
            if (trainer is null) return false;

            mapper.Map(updateSession, session);
            session.UpdatedAt = DateTime.Now;

            return await sessionRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return false;

            // Rule: Only sessions that are NOT ongoing can be deleted
            bool isOngoing = DateTime.Now >= session.StartDate && DateTime.Now <= session.EndDate;
            if (isOngoing) return false;

            return await sessionRepo.DeleteAsync(session, ct) > 0;
        }
    }
}

