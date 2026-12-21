using GymDemo01.Entities;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership> 
    {
        //Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default);
        Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership , bool>>? exp = null , CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
