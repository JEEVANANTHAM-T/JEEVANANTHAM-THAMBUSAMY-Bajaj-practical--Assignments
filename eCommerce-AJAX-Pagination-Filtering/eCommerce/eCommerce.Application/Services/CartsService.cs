using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CartsService
{
    private readonly ICommonRepository<Cart> _cartRepository;

    public CartsService(ICommonRepository<Cart> cartRepository)
    {
        _cartRepository = cartRepository;
    }
    public async Task<Cart> GetCartAsync(int cartId)
    {
        return await _cartRepository.GetByIdAsync(cartId);
    }
    public async Task<int> RegisterCategoryAsync(Cart cart)
    {
       return await _cartRepository.AddAsync(cart);
       
    }
}
