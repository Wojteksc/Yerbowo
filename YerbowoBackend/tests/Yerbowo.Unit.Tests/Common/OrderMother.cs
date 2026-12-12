namespace Yerbowo.Unit.Tests.Common;

public static class OrderMother
{
    public static Order Valid(
        Guid? id = null,
        Guid? userId = null,
        Guid? addressId = null,
        List<OrderItem>? orderItems = null,
        string comment = "",
        OrderStatus status = OrderStatus.New)
    {
        var items = orderItems ?? new List<OrderItem>
        {
            OrderItem.Create(Guid.NewGuid(), Guid.NewGuid(), 1, new Money(10m))
        };

        var order = Order.Place(
            id ?? Guid.NewGuid(),
            userId ?? Guid.NewGuid(),
            addressId ?? Guid.NewGuid(),
            items,
            comment);

        if (status != OrderStatus.New)
        {
            order.ChangeStatus(status);
        }

        return order;
    }

    public static Order WithItems(
        List<OrderItem> items,
        Guid? id = null,
        Guid? userId = null,
        Guid? addressId = null,
        OrderStatus status = OrderStatus.New)
    {
        var order = Order.Place(
            id ?? Guid.NewGuid(),
            userId ?? Guid.NewGuid(),
            addressId ?? Guid.NewGuid(),
            items,
            "");

        if (status != OrderStatus.New)
        {
            order.ChangeStatus(status);
        }

        return order;
    }
}

public static class OrderItemMother
{
    public static OrderItem Valid(
        Guid? id = null,
        Guid? productId = null,
        int quantity = 1,
        decimal price = 10m)
    {
        return OrderItem.Create(
            id ?? Guid.NewGuid(),
            productId ?? Guid.NewGuid(),
            quantity,
            new Money(price));
    }

    public static List<OrderItem> CreateMultiple(params (Guid productId, int quantity, decimal price)[] items)
    {
        return items.Select(i => Valid(productId: i.productId, quantity: i.quantity, price: i.price)).ToList();
    }
}

public static class OrderProductMother
{
    public static Product Valid(
        Guid? id = null,
        string name = "Product Name",
        string image = "image.png",
        string slug = "product-slug")
    {
        var category = new Category(Guid.NewGuid(), "Test Category", "Description", "category-image.png");
        var subcategory = new Subcategory(Guid.NewGuid(), category.Id, "Test Subcategory", "Description", "sub-image.png");

        var product = ProductMother.Valid(
            id: id ?? Guid.NewGuid(),
            subcategoryId: subcategory.Id,
            name: name,
            image: image);

        return ProductMother.Attach(product, subcategory, category);
    }
}

public static class OrderAddressMother
{
    public static Address Valid(
        Guid? id = null,
        Guid? userId = null,
        string alias = "Home",
        string firstName = "John",
        string lastName = "Doe",
        string street = "Main St",
        string buildingNumber = "10",
        string apartmentNumber = "",
        string place = "Warsaw",
        string postCode = "00-001",
        string phone = "123-456-789",
        string email = "john@example.com")
    {
        return new Address(
            id ?? Guid.NewGuid(),
            userId ?? Guid.NewGuid(),
            alias,
            firstName,
            lastName,
            street,
            buildingNumber,
            apartmentNumber,
            place,
            postCode,
            phone,
            email);
    }
}