namespace Yerbowo.DomainEvents;

public class OrderCanceledDomainEvent : IDomainEvent
{
    public Guid OrderId { get; }
    public Guid UserId { get; }
    public string Reason { get; }

    public OrderCanceledDomainEvent(Guid orderId, Guid userId, string reason)
    {
        OrderId = orderId;
        UserId = userId;
        Reason = reason;
    }
}