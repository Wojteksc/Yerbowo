namespace Yerbowo.Application.Functions.Products.Query.GetPagedProducts;

public class GetPagedProductsHandler(
	IProductRepository productRepository) : IQueryHandler<PageProductQuery, PagedProductCardDto>
{
    public async Task<PagedProductCardDto> Handle(PageProductQuery request, CancellationToken cancellationToken)
	{
		var products = await productRepository.BrowseAsync(
			request.PageNumber, request.PageSize, request.Category, request.Subcategory, request.Search?.Trim(), cancellationToken);

		return products.ToPagedDto();
	}
}
