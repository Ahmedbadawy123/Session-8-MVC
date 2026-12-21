using GymDemo01.Entities;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        //Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        //Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        //Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        //Task<int> UpdateAsync(CancellationToken ct = default);
        //Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer , bool>> exp , CancellationToken ct = default);
        //Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int id, CancellationToken ct = default);
    }
}
