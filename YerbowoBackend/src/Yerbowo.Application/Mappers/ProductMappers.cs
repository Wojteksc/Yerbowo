namespace Yerbowo.Application.Mappers;

public static class ProductMappers
{
    public static ProductCardDto ToCardDto(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Slug = product.Slug,
        CategorySlug = product.Subcategory?.Category?.Slug,
        SubcategorySlug = product.Subcategory?.Slug,
        Price = product.Price.Value,
        OldPrice = product.OldPrice.Value,
        State = product.State,
        Image = product.Image,
        CreatedAt = product.CreatedAt ?? default
    };

    public static ProductDto ToDto(this Product product) => new()
    {
        Id = product.Id,
        Code = product.Code,
        Name = product.Name,
        Description = product.Description,
        Slug = product.Slug,
        Price = product.Price.Value,
        Stock = product.Stock,
        State = product.State,
        Image = product.Image,
        CreatedAt = product.CreatedAt ?? default
    };

    public static ProductDetailsDto ToDetailsDto(this Product product) => new()
    {
        Id = product.Id,
        Code = product.Code,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price.Value,
        OldPrice = product.OldPrice.Value,
        Stock = product.Stock,
        State = product.State,
        Image = product.Image,
        Category = product.Subcategory?.Category?.Name,
        Subcategory = product.Subcategory?.Name
    };

    public static CartProductItemDto ToCartItemDto(this Product product) => new()
    {
        Id = product.Id,
        Code = product.Code,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price.Value,
        OldPrice = product.OldPrice.Value,
        Stock = product.Stock,
        State = product.State,
        Image = product.Image,
        CategorySlug = product.Subcategory?.Category?.Slug,
        SubcategorySlug = product.Subcategory?.Slug,
        Slug = product.Slug
    };

    public static PagedProductCardDto ToPagedDto(this PagedList<Product> pagedList) => new()
    {
        PageNumber = pagedList.PageNumber,
        PageSize = pagedList.PageSize,
        TotalPages = pagedList.TotalPages,
        TotalCount = pagedList.TotalCount,
        Products = pagedList.Select(p => p.ToCardDto()).ToList()
    };

    public static RandomProductsDto ToRandomDto(
        IEnumerable<Product> bestsellers,
        IEnumerable<Product> news,
        IEnumerable<Product> promotions) => new()
    {
        Bestsellers = bestsellers.Select(p => p.ToCardDto()),
        News = news.Select(p => p.ToCardDto()),
        Promotions = promotions.Select(p => p.ToCardDto())
    };

    public static Product ToEntity(this CreateProductCommand command, Guid id, Guid subcategoryId, string slug)
    {
        var product = new Product(
            id,
            subcategoryId,
            command.Code,
            command.Name,
            command.Description,
            command.Price,
            0m,
            command.Stock,
            command.State,
            command.Image);
        product.SetSlug(slug);
        return product;
    }

    public static void UpdateFromCommand(this Product product, ChangeProductCommand command, string slug)
    {
        product.Update(
            command.Code,
            command.Name,
            command.Description,
            command.Price,
            command.Stock,
            command.State,
            command.Image,
            slug);
    }
}