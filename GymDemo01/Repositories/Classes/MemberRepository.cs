using GymDemo01.Contexts;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext dbContext;

        // Inject DbContext From The Container
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return dbContext.Members.AsNoTracking().Where(M => M.Id == memberId)
                                                   .Select(M => M.Photo).FirstOrDefaultAsync(ct);
        }


        //public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        //{
        //   dbContext.Members.Add(entity);
        //    // Save Changes To The Database
        //    return await SaveAsync(ct);
        //}
        //public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        //{
        //    return await dbContext.Members.AnyAsync(exp, ct); // To Call The DB
        //}

        //public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        //{
        //    dbContext.Members.Remove(member);
        //    return await SaveAsync(ct);
        //}

        //public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        //{
        //    return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        //}
        //public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        //{
        //    return await dbContext.Members.FindAsync(id, ct);
        //}
        //public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        //{
        //    return await dbContext.Members.FirstOrDefaultAsync(exp, ct);
        //}
        //public async Task<int> UpdateAsync(CancellationToken ct = default)
        //{
        //    return await SaveAsync(ct); 
        //}
        //// Method To Save Changes To The Database
        //private async Task<int> SaveAsync(CancellationToken ct = default) 
        //{
        //    try
        //    {
        //        return await dbContext.SaveChangesAsync(ct);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //        return 0;
        //    }
        //}
    }
}
