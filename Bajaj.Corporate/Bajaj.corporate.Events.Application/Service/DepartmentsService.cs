using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class DepartmentsService
{
    private readonly ICommonRepository<Department> _repository;
    public DepartmentsService(ICommonRepository<Department> repository) => _repository = repository;
    public Task<List<Department>> GetAllDepartmentsAsync() => _repository.GetAllAsync();
    public Task<Department?> GetDepartmentDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterDepartmentAsync(Department entity) => _repository.AddAsync(entity);

    public Task<int> ModifyDepartmentAsync(Department entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteDepartmentAsync(Department entity) => _repository.DeleteAsync(entity);
}
