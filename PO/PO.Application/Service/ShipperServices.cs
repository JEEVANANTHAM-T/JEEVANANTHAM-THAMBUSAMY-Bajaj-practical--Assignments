
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class ShipperServices
{
    private readonly ICommonRepository<Shipper> _shipperRepository;

    public ShipperServices(ICommonRepository<Shipper> shipperRepository)
    {
        _shipperRepository = shipperRepository;
    }

    public async Task<List<Shipper>> GetAllShippersAsync()
    {
        return await _shipperRepository.GetAllAsync();
    }

    public async Task<Shipper?> GetShipperDetailsAsync(int id)
    {
        return await _shipperRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterShipperAsync(Shipper shipper)
    {
        await _shipperRepository.InsertASync(shipper);
        return await _shipperRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyShipperAsync(Shipper shipper)
    {
        await _shipperRepository.UpdateAsync(shipper);
        return await _shipperRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteShipperAsync(Shipper shipper)
    {
        await _shipperRepository.DeleteAsync(shipper);
        return await _shipperRepository.SaveChangesAsync();
    }
}
