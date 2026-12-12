namespace Yerbowo.Application.Functions.Cart.Query.GetCartItems;

public class GetCartItemsHandler(
    IHttpContextAccessor httpContextAccessor,
    IProductRepository productRepository) : IQueryHandler<GetCartItemsQuery, CartDto>
{
    private readonly ISession _session = httpContextAccessor.HttpContext.Session;

    public async Task<CartDto> Handle(GetCartItemsQuery request, CancellationToken cancellationToken)
    {
        var cartItems = CartSessionHelper.GetCartProducts(_session);
        var productIds = cartItems.Select(i => i.Product.Id).Distinct().ToList();
        var products = await productRepository.GetByIdsAsync(productIds);
        var productDict = products.ToDictionary(p => p.Id);

        return cartItems.ToDto(productDict);
    }
}