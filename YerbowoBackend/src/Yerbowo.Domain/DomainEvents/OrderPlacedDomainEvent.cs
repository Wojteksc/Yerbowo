namespace Yerbowo.DomainEvents;

public class OrderPlacedDomainEvent : IDomainEvent
{
    public Guid OrderId { get; }
    public Guid UserId { get; }
    public Money TotalCost { get; }
    public string Currency { get; }

    public OrderPlacedDomainEvent(Guid orderId, Guid userId, Money totalCost)
    {
        OrderId = orderId;
        UserId = userId;
        TotalCost = totalCost;
        Currency = totalCost.Currency;
    }
}