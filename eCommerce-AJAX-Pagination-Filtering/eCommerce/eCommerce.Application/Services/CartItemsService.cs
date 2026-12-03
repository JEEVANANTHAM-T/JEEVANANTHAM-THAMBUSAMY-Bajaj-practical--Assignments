
using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class CartItemsService
{
    private readonly ICommonRepository<CartItem> _cartItemRepository;

    public CartItemsService(
        ICommonRepository<CartItem> cartItemRepository)
    {
        _cartItemRepository = cartItemRepository;
    }

    public async Task<IEnumerable<CartItem>> GetCartItemsByCartId(int cartId)
    {
        var items = await _cartItemRepository.GetAllAsync();

        return items.Where(x => x.CartId == cartId);
    }

    public async Task<CartItem?> GetCartItemById(int cartItemId)
    {
        return await _cartItemRepository.GetByIdAsync(cartItemId);
    }

    public async Task<int> AddNewCartItem(CartItem cartItem)
    {
        return await _cartItemRepository.AddAsync(cartItem);
    }

    public async Task<int> UpdateCartItem(CartItem cartItem)
    {
        return await _cartItemRepository.UpdateAsync(cartItem);
    }

    public async Task<int> RemoveCartItem(int cartItemId)
    {
        return await _cartItemRepository.DeleteAsync(cartItemId);
    }
}
