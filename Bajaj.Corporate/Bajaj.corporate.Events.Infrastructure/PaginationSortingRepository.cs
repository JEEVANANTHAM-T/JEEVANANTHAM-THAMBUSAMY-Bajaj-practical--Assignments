using Bajaj.corporate.Events.Application.Models;
using Bajaj.corporate.Events.Dal;
using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Infrastructure;
public class PaginationSortingRepository<T> : IPaginationSortingRepository<T> where T : class
{
    private readonly PoDbContext _context;
    public PaginationSortingRepository(PoDbContext context) => _context = context;

    public async Task<PagedResult<T>> GetPagedAsync(PaginationRequest request)
    {
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 200);
        IQueryable<T> query = _context.Set<T>().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SortBy))
        {
            var property = typeof(T).GetProperties()
                .FirstOrDefault(p =>
                {
                    var propertyType = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                    var isScalar = propertyType.IsPrimitive || propertyType.IsEnum ||
                        propertyType == typeof(string) || propertyType == typeof(decimal) ||
                        propertyType == typeof(DateTime) || propertyType == typeof(DateTimeOffset) ||
                        propertyType == typeof(Guid);
                    return isScalar && string.Equals(p.Name, request.SortBy,
                        StringComparison.OrdinalIgnoreCase);
                });

            if (property == null)
                throw new ArgumentException($"Invalid or non-sortable field '{request.SortBy}' for {typeof(T).Name}.");

            query = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderByDescending(e => EF.Property<object>(e, property.Name))
                : query.OrderBy(e => EF.Property<object>(e, property.Name));
        }

        var total = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize)
            .Take(pageSize).ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = total
        };
    }
}
