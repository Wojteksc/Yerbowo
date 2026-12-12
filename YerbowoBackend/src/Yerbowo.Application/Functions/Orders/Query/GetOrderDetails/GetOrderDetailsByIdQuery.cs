namespace Yerbowo.Application.Functions.Orders.Query.GetOrderDetails;

public record GetOrderDetailsByIdQuery(Guid Id, Guid RequestingUserId) : IQuery<OrderDetailsDto?> { }