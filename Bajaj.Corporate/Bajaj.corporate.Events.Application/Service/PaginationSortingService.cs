using Bajaj.corporate.Events.Application.Models;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class PaginationSortingService<T> where T : class
{
    private readonly IPaginationSortingRepository<T> _repository;
    public PaginationSortingService(IPaginationSortingRepository<T> repository) => _repository = repository;
    public Task<PagedResult<T>> GetPagedAsync(PaginationRequest request)
    {
        if (request.PageNumber < 1) throw new ArgumentException("PageNumber must be greater than zero.");
        if (request.PageSize < 1 || request.PageSize > 200) throw new ArgumentException("PageSize must be between 1 and 200.");
        if (!string.IsNullOrWhiteSpace(request.SortDirection) &&
            request.SortDirection is not ("asc" or "desc") &&
            !request.SortDirection.Equals("ASC", StringComparison.OrdinalIgnoreCase) &&
            !request.SortDirection.Equals("DESC", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("SortDirection must be 'asc' or 'desc'.");
        return _repository.GetPagedAsync(request);
    }
}
