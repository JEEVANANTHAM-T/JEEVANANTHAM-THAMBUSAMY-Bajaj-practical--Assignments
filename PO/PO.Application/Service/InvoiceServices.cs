
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class InvoiceServices
{
    private readonly ICommonRepository<Invoice> _invoiceRepository;

    public InvoiceServices(ICommonRepository<Invoice> invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        return await _invoiceRepository.GetAllAsync();
    }

    public async Task<Invoice?> GetInvoiceDetailsAsync(int id)
    {
        return await _invoiceRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterInvoiceAsync(Invoice invoice)
    {
        await _invoiceRepository.InsertASync(invoice);
        return await _invoiceRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyInvoiceAsync(Invoice invoice)
    {
        await _invoiceRepository.UpdateAsync(invoice);
        return await _invoiceRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteInvoiceAsync(Invoice invoice)
    {
        await _invoiceRepository.DeleteAsync(invoice);
        return await _invoiceRepository.SaveChangesAsync();
    }
}
