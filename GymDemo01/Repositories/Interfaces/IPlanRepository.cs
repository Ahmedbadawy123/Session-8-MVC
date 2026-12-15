using GymDemo01.Entities;

namespace GymSystemDemo.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        // CancellationToken -> When The Request is Ended Make Cacel
        Task<Plan?> GetByIdAsync(int id , CancellationToken ct = default);
        Task<Plan> GetPlanByIdAsync(int id);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
