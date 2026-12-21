using GymDemo01.Entities;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan , bool>>? exp ,CancellationToken ct = default);
        // CancellationToken -> When The Request is Ended Make Cacel
        Task<Plan?> GetByIdAsync(int id , CancellationToken ct = default);
        Task<Plan> GetPlanByIdAsync(int id, CancellationToken ct);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
