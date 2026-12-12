namespace Yerbowo.Application.Functions.Orders.Query.GetOrderDetails;

public class GetOrderDetailsByIdHandler(
	IOrderRepository orderRepository,
    IProductRepository productRepository) : IQueryHandler<GetOrderDetailsByIdQuery, OrderDetailsDto?>
{
    public async Task<OrderDetailsDto?> Handle(GetOrderDetailsByIdQuery request, CancellationToken cancellationToken)
	{
		var order = await orderRepository.GetAsync(request.Id);
        if (order is null || order.UserId != request.RequestingUserId)
            return null;

        var productIds = order.OrderItems.Select(i => i.ProductId).Distinct().ToList();
        var products = await productRepository.GetByIdsAsync(productIds);
        var productDict = products.ToDictionary(p => p.Id);

        return order.ToDetailsDto(productDict);
	}
}