using GymDemo01.Contexts;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership> , IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        // Get Database Connection

        //public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        //{
        //    return await dbContext.Memberships.AnyAsync(expression, ct);
        //}
    }
}
