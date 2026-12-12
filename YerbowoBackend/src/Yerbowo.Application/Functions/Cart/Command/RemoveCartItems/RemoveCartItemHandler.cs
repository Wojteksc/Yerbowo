namespace Yerbowo.Application.Functions.Cart.Command.RemoveCartItems;

public class RemoveCartItemHandler(
    IHttpContextAccessor httpContextAccessor,
    IProductRepository productRepository,
    IStringLocalizer<SharedResource> localizer) : ICommandHandler<RemoveCartItemCommand, CartDto>
{
    private readonly ISession _session = httpContextAccessor.HttpContext.Session;

    public async Task<CartDto> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
    {
        var products = CartSessionHelper.GetCartProducts(_session);
        var product = products.SingleOrDefault(x => x.Product.Id == request.ProductId) 
            ?? throw new ProductNotFoundException(localizer);
        
        products.Remove(product);
        _session.SetObjectAsJson(SessionKeys.CartSession, products);

        var productIds = products.Select(i => i.Product.Id).Distinct().ToList();
        var productsDict = (await productRepository.GetByIdsAsync(productIds)).ToDictionary(p => p.Id);
        return products.ToDto(productsDict);
    }
}