namespace PO.Application.Constraints;

public interface ICommonRepository<T>
{
    Task<List<T>> GetAllAsync();

    Task<T> GetDetailsAsync(int id);

    Task InsertASync(T item);

    Task UpdateAsync(T item);

    Task DeleteAsync(T item);

    Task<int> SaveChangesAsync();
}
