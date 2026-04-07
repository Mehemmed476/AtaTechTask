using System.Linq.Expressions;
using Data.MsSQL.Contexts;
using Data.MsSQL.Repositories.Abstractions;
using Domain.Models.Common;
using Microsoft.EntityFrameworkCore;

namespace Data.MsSQL.Repositories.Implementations;

public class Repository<T>(AppDbContext dbContext) : IRepository<T>
    where T : BaseEntity
{
    public DbSet<T> Table => dbContext.Set<T>();
    
    public IQueryable<T> GetAllByCondition(Expression<Func<T, bool>> expression, params string[] includeProperties)
    {
        var query = Table.AsQueryable();

        if (includeProperties.Length > 0)
        {
            foreach (var includeProperty in includeProperties)
            { 
                query = query.Include(includeProperty);
            }
        }
        
        return query.Where(expression);
    }

    public async Task<T> GetSingleByConditionAsync(Expression<Func<T, bool>> expression, params string[] includeProperties)
    {
        var query = Table.AsQueryable();

        if (includeProperties.Length > 0)
        {
            foreach (var includeProperty in includeProperties)
            { 
                query = query.Include(includeProperty);
            }
        }
        
        return await query.SingleOrDefaultAsync(expression);
    }

    public async Task<T> GetByIdAsync(Guid id, params string[] includeProperties)
    {
        var query = Table.AsQueryable();

        if (includeProperties.Length > 0)
        {
            foreach (var includeProperty in includeProperties)
            { 
                query = query.Include(includeProperty);
            }
        }
        
        return await query.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<T> CreateAsync(T entity)
    {
        await Table.AddAsync(entity);
        return entity;
    }

    public T Update(T entity)
    {
        Table.Update(entity);
        return entity;
    }

    public void Delete(T entity)
    {
        Table.Remove(entity);
    }

    public async Task<int> SaveChangesAsync()
    {
        int rows = await dbContext.SaveChangesAsync();
        return rows;
    }
}