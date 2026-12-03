using Bajaj.corporate.Events.Dal;
using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Infrastructure;
public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly PoDbContext _dbContext;
    public CommonRepository(PoDbContext dbContext) => _dbContext = dbContext;
    public Task<List<T>> GetAllAsync() => _dbContext.Set<T>().AsNoTracking().ToListAsync();
    public async Task<T?> GetByIdAsync(int id) => await _dbContext.Set<T>().FindAsync(id);
    public async Task<int> AddAsync(T entity)
    {
        await _dbContext.Set<T>().AddAsync(entity);
        return await _dbContext.SaveChangesAsync();
    }
    public async Task<int> UpdateAsync(T entity)
    {
        _dbContext.Entry(entity).State = EntityState.Modified;
        return await _dbContext.SaveChangesAsync();
    }
    public async Task<int> DeleteAsync(T entity)
    {
        _dbContext.Set<T>().Remove(entity);
        return await _dbContext.SaveChangesAsync();
    }
    public Task<int> SaveChangesAsync() => _dbContext.SaveChangesAsync();
}
