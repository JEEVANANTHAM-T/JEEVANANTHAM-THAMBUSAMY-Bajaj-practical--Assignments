using Bajaj.corporate.Events.Domain;
using PO.Application.Contracts;
namespace Bajaj.corporate.Events.Application.Service;
public class EmployeesService
{
    private readonly ICommonRepository<Employee> _repository;
    public EmployeesService(ICommonRepository<Employee> repository) => _repository = repository;
    public Task<List<Employee>> GetAllEmployeesAsync() => _repository.GetAllAsync();
    public Task<Employee?> GetEmployeeDetailsAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> RegisterEmployeeAsync(Employee entity) => _repository.AddAsync(entity);

    public Task<int> ModifyEmployeeAsync(Employee entity) => _repository.UpdateAsync(entity);
    public Task<int> DeleteEmployeeAsync(Employee entity) => _repository.DeleteAsync(entity);
}
