namespace Yerbowo.Application.Mappers;

public static class CartMappers
{
    public static CartDto ToDto(this List<CartItemDto> items, Dictionary<Guid, Product> productDict) => new()
    {
        Items = items.Select(item => item.ToDto(productDict.GetValueOrDefault(item.Product.Id))).ToList(),
        Sum = items.Sum(item => item.Product.Price * item.Quantity),
        TotalItems = items.Sum(item => item.Quantity)
    };

    public static CartItemDto ToDto(this CartItemDto item, Product? product) => new()
    {
        Product = product?.ToCartItemDto(),
        Quantity = item.Quantity
    };
}