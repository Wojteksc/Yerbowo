namespace Yerbowo.Domain.Entities.Orders;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public Money Price { get; private set; }

    private OrderItem() { }

    private OrderItem(Guid id, Guid productId, int quantity, Money price)
    {
        Against.Default(id, nameof(id));
        Against.Default(productId, nameof(productId));
        Against.NegativeOrZero(quantity, nameof(quantity));

        Id = id;
        ProductId = productId;
        Quantity = quantity;
        Price = price;
    }

    public static OrderItem Create(Guid id, Guid productId, int quantity, Money price)
    {
        return new OrderItem(id, productId, quantity, price);
    }

    public void SetOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        Order = order;
        OrderId = order.Id;
    }

    public Money GetTotal() => Quantity * Price;
}