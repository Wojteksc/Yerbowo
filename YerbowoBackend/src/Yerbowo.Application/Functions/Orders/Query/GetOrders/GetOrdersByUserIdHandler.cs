namespace Yerbowo.Application.Functions.Orders.Query.GetOrders;

public class GetOrdersByUserIdHandler(
	IOrderRepository orderRepository,
    IProductRepository productRepository) : IQueryHandler<GetOrdersByUserIdQuery, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersByUserIdQuery request, CancellationToken cancellationToken)
	{
		var orders = await orderRepository.GetByUserAsync(request.RequestingUserId);
        var allProductIds = orders.SelectMany(o => o.OrderItems.Select(i => i.ProductId)).Distinct().ToList();
        var products = await productRepository.GetByIdsAsync(allProductIds);
        var productDict = products.ToDictionary(p => p.Id);

        return orders.Select(o => o.ToDto(productDict));
	}
}