namespace Yerbowo.Application.Functions.Products.Command.CreateProducts;

public class CreateProductHandler(
	IProductRepository productRepository,
    IStringLocalizer<SharedResource> localizer,
	IIdGenerator idGenerator) : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
	{
		if (await productRepository.ExistsAsync(request.Name.ToSlug()))
			throw new ProductNameIsAlreadyExistsException(localizer);

        var slug = request.Name.ToSlug();
		var product = request.ToEntity(idGenerator.Generate(), request.SubcategoryId, slug);

		await productRepository.AddAsync(product);

		return product.Id;
	}
}