using eCommerce.Application.Contracts;
using eCommerce.Dal;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public class CommonQueriesRepository : ICommonQueriesRepository
{
    private readonly ECommerceDbContext _eCommerceDbContext;

    public CommonQueriesRepository(ECommerceDbContext eCommerceDbContext)
    {
        _eCommerceDbContext = eCommerceDbContext;
    }


    public async Task<List<YourCartVm>> GetAllCartItemsAsync(int cartId)
    {
        var yourCartItems =
            from cart in _eCommerceDbContext.Carts

            join cartItem in _eCommerceDbContext.CartItems
            on cart.CartId equals cartItem.CartId

            join product in _eCommerceDbContext.Products
            on cartItem.ProductId equals product.ProductId

            join category in _eCommerceDbContext.Categorys
            on product.CategoryId equals category.CategoryId

            where cart.CartId == cartId

            select new YourCartVm
            {
                CartItemId = cartItem.CartItemId,
                CartId = cart.CartId,

                CategoryName = category.CategoryName,
                ProductName = product.ProductName,

                Picture = product.Picture,

                Price = product.UnitPrice,
                Discount = product.Discount,

                Quantity = cartItem.Quantity,
                Size = cartItem.Size
            };

        return await yourCartItems.ToListAsync();
    }

}
