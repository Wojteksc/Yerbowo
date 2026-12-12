namespace Yerbowo.Unit.Tests.Domain.Orders;

using FluentAssertions;
using Xunit;
using Yerbowo.DomainEvents;
using Yerbowo.Domain.Entities.Orders;
using Yerbowo.Domain.Entities.Products;
using Yerbowo.Domain.ValueObjects;
using Yerbowo.Unit.Tests.Common;

public class OrderTest
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _addressId = Guid.NewGuid();
    private readonly Guid _productId1 = Guid.NewGuid();
    private readonly Guid _productId2 = Guid.NewGuid();

    [Fact]
    public void Given_OrderItems_When_PlaceOrder_Then_OrderCreatedWithCorrectValues()
    {
        var items = OrderItemMother.CreateMultiple(
            (_productId1, 2, 100m),
            (_productId2, 1, 50m));

        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, items, "Test comment");

        order.Should().NotBeNull();
        order.UserId.Should().Be(_userId);
        order.AddressId.Should().Be(_addressId);
        order.Comment.Should().Be("Test comment");
        order.OrderStatus.Should().Be(OrderStatus.New);
        order.OrderItems.Should().HaveCount(2);
        order.TotalCost.Value.Should().Be(250m);
    }

    [Fact]
    public void Given_Order_When_AddItem_Then_ItemAddedAndTotalRecalculated()
    {
        var items = OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m));
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, items, "");
        
        var newItem = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), 2, new Money(50m));
        order.AddItem(newItem);

        order.OrderItems.Should().HaveCount(2);
        order.TotalCost.Value.Should().Be(200m);
    }

    [Fact]
    public void Given_OrderWithItems_When_RemoveItem_Then_ItemRemovedAndTotalRecalculated()
    {
        var item1 = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), 2, new Money(100m));
        var item2 = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), 1, new Money(50m));
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, new List<OrderItem> { item1, item2 }, "");

        order.RemoveItem(item1.ProductId);

        order.OrderItems.Should().HaveCount(1);
        order.OrderItems.First().ProductId.Should().Be(item2.ProductId);
        order.TotalCost.Value.Should().Be(50m);
    }

    [Fact]
    public void Given_Order_When_RemoveNonExistingItem_Then_NoChange()
    {
        var items = OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m));
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, items, "");

        order.RemoveItem(Guid.NewGuid());

        order.OrderItems.Should().HaveCount(1);
        order.TotalCost.Value.Should().Be(100m);
    }

    [Fact]
    public void Given_NewOrder_When_ChangeStatus_Then_StatusUpdated()
    {
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, 
            OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m)), "");

        order.ChangeStatus(OrderStatus.Completed);

        order.OrderStatus.Should().Be(OrderStatus.Completed);
    }

    [Fact]
    public void Given_CompletedOrder_When_ChangeStatusToNew_Then_StatusUpdated()
    {
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId,
            OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m)), "");
        order.ChangeStatus(OrderStatus.Completed);

        order.ChangeStatus(OrderStatus.New);

        order.OrderStatus.Should().Be(OrderStatus.New);
    }

    [Fact]
    public void Given_CanceledOrder_When_ChangeStatus_Then_ThrowsException()
    {
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId,
            OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m)), "");
        order.Cancel("Test reason");

        var act = () => order.ChangeStatus(OrderStatus.Completed);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot change status of a canceled order.");
    }

    [Fact]
    public void Given_Order_When_Cancel_Then_StatusCanceledAndEventRaised()
    {
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId,
            OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m)), "");
        order.ClearDomainEvents();

        order.Cancel("Out of stock");

        order.OrderStatus.Should().Be(OrderStatus.Canceled);
        order.GetDomainEvents().Should().HaveCount(1);
        order.GetDomainEvents().First().Should().BeOfType<OrderCanceledDomainEvent>();
    }

    [Fact]
    public void Given_CanceledOrder_When_CancelAgain_Then_ThrowsException()
    {
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId,
            OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m)), "");
        order.Cancel("Test reason");

        var act = () => order.Cancel("Another reason");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Order is already canceled.");
    }

    [Fact]
    public void Given_OrderItem_When_SetOrder_Then_OrderReferenceSet()
    {
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId,
            OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m)), "");
        var newItem = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), 1, new Money(50m));

        newItem.SetOrder(order);

        newItem.Order.Should().BeSameAs(order);
        newItem.OrderId.Should().Be(order.Id);
    }

    [Fact]
    public void Given_OrderItem_When_GetTotal_Then_ReturnsCorrectValue()
    {
        var item = OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), 3, new Money(25m));

        var total = item.GetTotal();

        total.Value.Should().Be(75m);
    }

    [Fact]
    public void Given_Order_When_GetTotal_Then_ReturnsSumOfItems()
    {
        var items = OrderItemMother.CreateMultiple(
            (Guid.NewGuid(), 2, 100m),
            (Guid.NewGuid(), 3, 50m),
            (Guid.NewGuid(), 1, 200m));

        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, items, "");

        order.GetTotal().Value.Should().Be(550m);
    }

    [Fact]
    public void Given_Order_When_AddItem_Then_TotalRecalculated()
    {
        var items = OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m));
        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, items, "");
        
        order.AddItem(OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), 1, new Money(50m)));

        order.TotalCost.Value.Should().Be(150m);
    }

    [Fact]
    public void Given_Order_When_Place_Then_RaisesOrderPlacedDomainEvent()
    {
        var items = OrderItemMother.CreateMultiple((Guid.NewGuid(), 1, 100m));

        var order = Order.Place(Guid.NewGuid(), _userId, _addressId, items, "Test");

        order.GetDomainEvents().Should().HaveCount(1);
        order.GetDomainEvents().First().Should().BeOfType<OrderPlacedDomainEvent>();
        var domainEvent = order.GetDomainEvents().First() as OrderPlacedDomainEvent;
        domainEvent!.OrderId.Should().Be(order.Id);
        domainEvent.UserId.Should().Be(_userId);
    }
}