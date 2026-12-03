using Bajaj.corporate.Events.Application.Models;
namespace PO.Application.Contracts;
public interface IPaginationSortingRepository<T> where T : class
{
    Task<PagedResult<T>> GetPagedAsync(PaginationRequest request);
}
