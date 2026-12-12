namespace Yerbowo.Application.Mappers;

public static class OrderMappers
{
    public static OrderDto ToDto(this Order order, Dictionary<Guid, Product> productDict) => new()
    {
        Id = order.Id,
        Total = order.TotalCost.Value,
        Date = order.CreatedAt?.ToString(),
        Status = order.OrderStatus.GetDescription(),
        ProductImages = order.OrderItems
            .Select(item => item.ToProductImageDto(productDict.GetValueOrDefault(item.ProductId)))
            .ToList()
    };

    public static OrderDetailsDto ToDetailsDto(this Order order, Dictionary<Guid, Product> productDict) => new()
    {
        Id = order.Id,
        TotalCost = order.TotalCost.Value,
        Address = order.Address?.ToDto(),
        OrderItems = order.OrderItems
            .Select(item => item.ToItemDto(productDict.GetValueOrDefault(item.ProductId)))
            .ToList()
    };

    public static OrderItemDto ToItemDto(this OrderItem item, Product? product) => new()
    {
        ProductName = product?.Name,
        ProductImage = product?.Image,
        ProductCategorySlug = product?.Subcategory?.Category?.Slug,
        ProductSubcategorySlug = product?.Subcategory?.Slug,
        ProductSlug = product?.Slug,
        Quantity = item.Quantity,
        Price = item.Price.Value,
        Sum = item.GetTotal().Value
    };

    public static OrderProductImageDto ToProductImageDto(this OrderItem item, Product? product) => new()
    {
        Quantity = item.Quantity,
        Name = product?.Image
    };
}