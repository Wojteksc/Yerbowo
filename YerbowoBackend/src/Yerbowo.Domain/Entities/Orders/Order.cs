namespace Yerbowo.Domain.Entities.Orders;

public class Order : AgregateRoot
{
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public Guid AddressId { get; private set; }
    public Address Address { get; private set; }
    public OrderStatus OrderStatus { get; private set; }
    public Money TotalCost { get; private set; }
    public string Comment { get; private set; }
    private readonly List<OrderItem> _orderItems = [];
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    private Order() { }

    private Order(
        Guid id,
        Guid userId,
        Guid addressId,
        Money totalCost,
        string comment,
        List<OrderItem> orderItems)
    {
        Against.Default(id, nameof(id));
        Against.Default(userId, nameof(userId));
        Against.Default(addressId, nameof(addressId));
        Against.Null(orderItems, nameof(orderItems));

        Id = id;
        UserId = userId;
        AddressId = addressId;
        TotalCost = totalCost;
        Comment = comment;
        _orderItems.AddRange(orderItems);
        OrderStatus = OrderStatus.New;
    }

    public static Order Place(
        Guid id,
        Guid userId,
        Guid addressId,
        List<OrderItem> orderItems,
        string comment = "")
    {
        var totalCost = Money.Sum(orderItems.Select(x => x.GetTotal()));
        var order = new Order(id, userId, addressId, totalCost, comment, orderItems);
        order.RaiseDomainEvent(new OrderPlacedDomainEvent(id, userId, totalCost));
        return order;
    }

    public void AddItem(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        
        if (OrderStatus != OrderStatus.New)
            throw new InvalidOperationException("Cannot add items to order that is not in New status.");

        _orderItems.Add(item);
        RecalculateTotal();
    }

    public void RemoveItem(Guid productId)
    {
        if (OrderStatus != OrderStatus.New)
            throw new InvalidOperationException("Cannot remove items from order that is not in New status.");

        var item = _orderItems.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            _orderItems.Remove(item);
            RecalculateTotal();
        }
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        if (OrderStatus == OrderStatus.Canceled)
            throw new InvalidOperationException("Cannot change status of a canceled order.");

        OrderStatus = newStatus;
    }

    public void Cancel(string reason)
    {
        if (OrderStatus == OrderStatus.Canceled)
            throw new InvalidOperationException("Order is already canceled.");

        OrderStatus = OrderStatus.Canceled;
        RaiseDomainEvent(new OrderCanceledDomainEvent(Id, UserId, reason));
    }

    public Money GetTotal() => TotalCost;

    private void RecalculateTotal()
    {
        TotalCost = Money.Sum(_orderItems.Select(x => x.GetTotal()));
    }
}