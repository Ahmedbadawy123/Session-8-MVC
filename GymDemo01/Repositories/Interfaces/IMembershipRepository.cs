using GymDemo01.Entities;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership> 
    {
        //Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default);
    }
}
