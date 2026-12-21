using AutoMapper.Execution;
using GymDemo01.Contexts;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace GymSystemDemo.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }
        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FindAsync(id , ct);
        }
        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.Add(trainer);
            return await SaveAsync(ct);
        }
        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.AnyAsync(exp , ct);
        }
        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Trainers.FirstOrDefaultAsync(exp ,ct);
        }       
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbContext.Trainers.Remove(trainer);
            return await SaveAsync(ct);
        }
        public async Task<bool> HasSessionsAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Sessions.AnyAsync(S => S.Id == id , ct);
        }
       
        // For Save Changes
        private async Task<int> SaveAsync(CancellationToken ct = default)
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

    }
}
