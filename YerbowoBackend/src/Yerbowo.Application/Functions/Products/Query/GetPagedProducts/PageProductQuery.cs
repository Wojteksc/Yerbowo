namespace Yerbowo.Application.Functions.Products.Query.GetPagedProducts;

public record PageProductQuery : IQuery<PagedProductCardDto>, IValidatableObject
{
	[Range(1, int.MaxValue)]
	public int PageNumber { get; init; } = 1;
	[Range(1, 100)]
	public int PageSize { get; init; } = 20;
	public string? Category { get; init; }
	public string? Subcategory { get; init; }
	public string? Search { get; init; }

	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (((long)PageNumber - 1) * PageSize > int.MaxValue)
		{
			yield return new ValidationResult("Page offset exceeds the supported range.", [nameof(PageNumber)]);
		}

		if (string.IsNullOrWhiteSpace(Category) && string.IsNullOrWhiteSpace(Search))
		{
			yield return new ValidationResult("Provide a category or search term.", [nameof(Category)]);
		}
	}
}
