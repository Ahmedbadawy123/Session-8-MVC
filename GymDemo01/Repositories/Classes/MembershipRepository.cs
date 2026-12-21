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

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? exp = null, CancellationToken ct = default)
        {
            // exp is Null -> There Is No Search 
            return exp is null ?
                await dbContext.Memberships.Include(M => M.Member).Include(p => p.Plan).ToListAsync(ct)
                :
                await dbContext.Memberships.Include(M => M.Member).Include(p => p.Plan).Where(exp).ToListAsync(ct);

        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.Memberships.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M => (DateTime?) M.EndDate , ct);
        }

        // Get Database Connection

        //public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        //{
        //    return await dbContext.Memberships.AnyAsync(expression, ct);
        //}
    }
}
