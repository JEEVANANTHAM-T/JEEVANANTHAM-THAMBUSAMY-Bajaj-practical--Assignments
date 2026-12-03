using Microsoft.EntityFrameworkCore;
using PO.Application.Constraints;
using PO.DAL;

namespace PO.Repository;


public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly PoDbContext _dbContext;

    public CommonRepository(PoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<T>> GetAllAsync()
    {
        //return _dbContext.Customers.ToListAsync();
        //return await _dbContext.Set<T>().ToListAsync();
        return await _dbContext.Set<T>().ToListAsync();
    }

    public async Task<T> GetDetailsAsync(int id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }

    public async Task InsertASync(T item)
    {
        await _dbContext.Set<T>().AddAsync(item);
    }
    public async Task UpdateAsync(T item)
    {
        _dbContext.Entry(item).State = EntityState.Modified;
    }

    public async Task DeleteAsync(T item)
    {
        _dbContext.Set<T>().Remove(item);
    }


    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }


}
