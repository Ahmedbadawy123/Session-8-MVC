using GymSystemDemo.ViewModels.Session;
using GymSystemDemo.ViewModels.Trainer;

namespace GymSystemDemo.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
