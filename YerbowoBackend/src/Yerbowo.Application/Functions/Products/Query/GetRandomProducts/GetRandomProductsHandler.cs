namespace Yerbowo.Application.Functions.Products.Query.GetRandomProducts;

public class GetRandomProductsHandler(
    IProductRepository productRepository) : IQueryHandler<GetRandomProductsQuery, RandomProductsDto>
{
    public async Task<RandomProductsDto> Handle(GetRandomProductsQuery request, CancellationToken cancellationToken)
    {
        const int ProductsTotal = 30, ProductsPerPage = 4;

        var products = await productRepository.BrowseRandomAsync(ProductsTotal);
        var productsList = products.ToList();

        var bestsellers = productsList
            .Where(p => p.State == ProductState.Bestseller)
            .OrderBy(p => Guid.NewGuid())
            .Take(ProductsPerPage);

        var news = productsList
            .Where(p => p.State == ProductState.New)
            .OrderByDescending(p => p.CreatedAt)
            .Take(ProductsPerPage);

        var promotions = productsList
            .Where(p => p.Price.Value != p.OldPrice.Value)
            .OrderBy(p => Guid.NewGuid())
            .Take(ProductsPerPage);

        return ProductMappers.ToRandomDto(bestsellers, news, promotions);
    }
}