
using PO.Application.Constraints;
using PO.Entities;

namespace PO.Application.Service;

public class OrderServices
{
    private readonly ICommonRepository<Order> _orderRepository;

    public OrderServices(ICommonRepository<Order> orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    public async Task<Order?> GetOrderDetailsAsync(int id)
    {
        return await _orderRepository.GetDetailsAsync(id);
    }

    public async Task<int> RegisterOrderAsync(Order order)
    {
        await _orderRepository.InsertASync(order);
        return await _orderRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyOrderAsync(Order order)
    {
        await _orderRepository.UpdateAsync(order);
        return await _orderRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteOrderAsync(Order order)
    {
        await _orderRepository.DeleteAsync(order);
        return await _orderRepository.SaveChangesAsync();
    }
}
