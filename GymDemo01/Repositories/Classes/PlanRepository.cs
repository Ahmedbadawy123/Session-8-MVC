using GymDemo01.Contexts;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext;

        // Get Database Connection
        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan , bool >>? exp , CancellationToken ct = default)
        {
            return exp is null ?
            await dbContext.Plans.AsNoTracking().ToListAsync(ct)
            :
            await dbContext.Plans.AsNoTracking().Where(exp).ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id], cancellationToken:ct); // [id] -> To Return In Array
        }
        
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
      
        //Task<Plan> IPlanRepository.GetPlanByIdAsync(int id)
        //{
        //    return dbContext.Plans.FirstOrDefaultAsync(P => P.Id == id);
        //}
        public async Task<Plan> GetPlanByIdAsync(int id , CancellationToken ct = default)
        {
            return await dbContext.Plans.FirstOrDefaultAsync(P => P.Id == id , ct);
        }
    }
}
