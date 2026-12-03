using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class RolesService
{
    private readonly ICommonRepository<Role> _repository;
    public RolesService(ICommonRepository<Role> repository) => _repository = repository;
    public Task<List<Role>> GetAllRolesAsync() => _repository.GetAllAsync();
    public Task<Role?> GetRoleDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterRoleAsync(Role entity) => _repository.AddAsync(entity);

    public Task<int> ModifyRoleAsync(Role entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteRoleAsync(Role entity) => _repository.DeleteAsync(entity);
}
