namespace Yerbowo.Application.Functions.Products.Command.ChangeProducts;

public class ChangeProductHandler(
	IProductRepository productRepository,
    IStringLocalizer<SharedResource> localizer) : ICommandHandler<ChangeProductCommand>
{
    public async Task Handle(ChangeProductCommand request, CancellationToken cancellationToken)
	{
		var productDb = await productRepository.GetAsync(request.Id) 
			?? throw new ProductNotFoundException(localizer);
        
		if (request.State == ProductState.Promotion
			&& request.Price >= productDb.Price.Value
			&& productDb.OldPrice != Money.Zero)
			throw new PromotionalProductPriceMustBeLowerException(localizer);

		var newSlug = request.Name.ToSlug();
		if (newSlug != productDb.Slug && await productRepository.ExistsAsync(newSlug))
            throw new ProductNameIsAlreadyExistsException(localizer);

		productDb.SetOldPrice(productDb.Price);
        productDb.UpdateFromCommand(request, newSlug);

		await productRepository.UpdateAsync(productDb);	
	}
}