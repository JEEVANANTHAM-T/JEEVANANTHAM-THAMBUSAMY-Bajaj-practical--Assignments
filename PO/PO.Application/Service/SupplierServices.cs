
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class SupplierServices
{
    private readonly ICommonRepository<Supplier> _supplierRepository;

    public SupplierServices(ICommonRepository<Supplier> supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<List<Supplier>> GetAllSuppliersAsync()
    {
        return await _supplierRepository.GetAllAsync();
    }

    public async Task<Supplier?> GetSupplierDetailsAsync(int id)
    {
        return await _supplierRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterSupplierAsync(Supplier supplier)
    {
        await _supplierRepository.InsertASync(supplier);
        return await _supplierRepository.SaveChangesAsync();
    }

    public async Task<int> ModifySupplierAsync(Supplier supplier)
    {
        await _supplierRepository.UpdateAsync(supplier);
        return await _supplierRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteSupplierAsync(Supplier supplier)
    {
        await _supplierRepository.DeleteAsync(supplier);
        return await _supplierRepository.SaveChangesAsync();
    }
}
