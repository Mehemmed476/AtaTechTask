using System.Linq.Expressions;
using Domain.Models.Common;
using Microsoft.EntityFrameworkCore;

namespace Data.MsSQL.Repositories.Abstractions;

public interface IRepository<T> where T : BaseEntity
{
    DbSet<T> Table { get; }
    
    IQueryable<T> GetAllByCondition(Expression<Func<T, bool>> expression,params string[] includeProperties);
    Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> expression, params string[] includeProperties);
    Task<T> GetByIdAsync(Guid id, params string[] includeProperties);
    
    
    Task<T> CreateAsync(T entity);
    T Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync();
}