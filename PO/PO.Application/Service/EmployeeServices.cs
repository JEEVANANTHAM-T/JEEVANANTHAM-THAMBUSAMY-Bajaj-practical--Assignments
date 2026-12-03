
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class EmployeeServices
{
    private readonly ICommonRepository<Employee> _employeeRepository;

    public EmployeeServices(ICommonRepository<Employee> employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<Employee>> GetAllEmployeesAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<Employee?> GetEmployeeDetailsAsync(int id)
    {
        return await _employeeRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterEmployeeAsync(Employee employee)
    {
        await _employeeRepository.InsertASync(employee);
        return await _employeeRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyEmployeeAsync(Employee employee)
    {
        await _employeeRepository.UpdateAsync(employee);
        return await _employeeRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteEmployeeAsync(Employee employee)
    {
        await _employeeRepository.DeleteAsync(employee);
        return await _employeeRepository.SaveChangesAsync();
    }
}
