using GymDemo01.Entities;
using System.Linq.Expressions;

namespace GymSystemDemo.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity // Ay Table fy EL Database Hykon Inherit Mnha 
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default); // CheckEmailPhoneAsync
        Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? exp, CancellationToken ct = default);
    }
}
