using PO.Application.Constraints;
using PO.Entities;
namespace PO.Application.Service;

public class CustomerServices
{
    private readonly ICommonRepository<Customer> _customerRepository;

    public CustomerServices(ICommonRepository<Customer> customerRepository)
    {
        _customerRepository = customerRepository;
    }
    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _customerRepository.GetAllAsync();
    }
    public async Task<Customer> GetCustomerDetailsAsync(int customerId)
    {
        return await _customerRepository.GetDetailsAsync(customerId);
    }
    public async Task<int> RegisterCustomerAsync(Customer customer)
    {
        await _customerRepository.InsertASync(customer);
        return await _customerRepository.SaveChangesAsync();
    }
    public async Task<int> ModifyCustomerAsync(Customer customer)
    {
        await _customerRepository.UpdateAsync(customer);
        return await _customerRepository.SaveChangesAsync();
    }
    public async Task<int> DeleteCustomerAsync(Customer customer)
    {
        await _customerRepository.DeleteAsync(customer);
        return await _customerRepository.SaveChangesAsync();
    }
}
