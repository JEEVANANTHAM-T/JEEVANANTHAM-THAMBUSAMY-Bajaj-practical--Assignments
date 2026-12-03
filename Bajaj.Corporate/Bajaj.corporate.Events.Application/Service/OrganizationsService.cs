using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class OrganizationsService
{
    private readonly ICommonRepository<Organization> _repository;
    public OrganizationsService(ICommonRepository<Organization> repository) => _repository = repository;
    public Task<List<Organization>> GetAllOrganizationsAsync() => _repository.GetAllAsync();
    public Task<Organization?> GetOrganizationDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterOrganizationAsync(Organization entity) => _repository.AddAsync(entity);

    public Task<int> ModifyOrganizationAsync(Organization entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteOrganizationAsync(Organization entity) => _repository.DeleteAsync(entity);
}
