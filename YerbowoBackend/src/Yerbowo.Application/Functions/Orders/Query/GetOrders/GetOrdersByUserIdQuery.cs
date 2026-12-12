namespace Yerbowo.Application.Functions.Orders.Query.GetOrders;

public record GetOrdersByUserIdQuery(Guid RequestingUserId) : IQuery<IEnumerable<OrderDto>> { }