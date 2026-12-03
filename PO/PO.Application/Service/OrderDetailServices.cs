
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class OrderDetailServices
{
    private readonly ICommonRepository<OrderDetail> _orderDetailRepository;

    public OrderDetailServices(
        ICommonRepository<OrderDetail> orderDetailRepository)
    {
        _orderDetailRepository = orderDetailRepository;
    }

    public async Task<List<OrderDetail>> GetAllOrderDetailsAsync()
    {
        return await _orderDetailRepository.GetAllAsync();
    }

    public async Task<OrderDetail?> GetOrderDetailDetailsAsync(int id)
    {
        return await _orderDetailRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterOrderDetailAsync(OrderDetail orderDetail)
    {
        await _orderDetailRepository.InsertASync(orderDetail);
        return await _orderDetailRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyOrderDetailAsync(OrderDetail orderDetail)
    {
        await _orderDetailRepository.UpdateAsync(orderDetail);
        return await _orderDetailRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteOrderDetailAsync(OrderDetail orderDetail)
    {
        await _orderDetailRepository.DeleteAsync(orderDetail);
        return await _orderDetailRepository.SaveChangesAsync();
    }
}
