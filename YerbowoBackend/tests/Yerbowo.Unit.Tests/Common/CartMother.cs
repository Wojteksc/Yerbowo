namespace Yerbowo.Unit.Tests.Common;

using Yerbowo.Application.Mappers;

public static class CartProductItemDtoMother
{
    public static CartProductItemDto Valid(
        Guid? id = null,
        string code = "code",
        string name = "Product Name",
        string description = "Product Description",
        decimal price = 34m,
        decimal oldPrice = 34m,
        int stock = 10,
        ProductState state = ProductState.None,
        string image = "image.png")
    {
        var product = ProductMother.Valid(
            id: id,
            subcategoryId: null,
            code: code,
            name: name,
            description: description,
            price: price,
            oldPrice: oldPrice,
            stock: stock,
            state: state,
            image: image);

        return product.ToCartItemDto();
    }
}

public static class CartItemDtoMother
{
    public static CartItemDto Valid(
        CartProductItemDto? product = null,
        int quantity = 1)
    {
        return new CartItemDto
        {
            Product = product ?? CartProductItemDtoMother.Valid(),
            Quantity = quantity
        };
    }
}

public static class AddCartItemCommandMother
{
    public static AddCartItemCommand Valid(
        Guid? id = null,
        int quantity = 1)
    {
        return new AddCartItemCommand(id ?? Guid.NewGuid(), quantity);
    }

    public static AddCartItemCommand WithQuantity(
        int quantity,
        Guid? id = null)
    {
        return new AddCartItemCommand(id ?? Guid.NewGuid(), quantity);
    }

    public static AddCartItemCommand WithInvalidQuantity(
        int quantity = 0,
        Guid? id = null)
    {
        return new AddCartItemCommand(id ?? Guid.NewGuid(), quantity);
    }
}

public static class ChangeCartItemCommandMother
{
    public static ChangeCartItemCommand Valid(
        Guid? id = null,
        int quantity = 1)
    {
        return new ChangeCartItemCommand(id ?? Guid.NewGuid(), quantity);
    }

    public static ChangeCartItemCommand WithQuantity(
        int quantity,
        Guid? id = null)
    {
        return new ChangeCartItemCommand(id ?? Guid.NewGuid(), quantity);
    }

    public static ChangeCartItemCommand WithInvalidQuantity(
        int quantity = 0,
        Guid? id = null)
    {
        return new ChangeCartItemCommand(id ?? Guid.NewGuid(), quantity);
    }
}

public static class RemoveCartItemCommandMother
{
    public static RemoveCartItemCommand Valid(
        Guid? id = null)
    {
        return new RemoveCartItemCommand(id ?? Guid.NewGuid());
    }

    public static RemoveCartItemCommand WithId(
        Guid id)
    {
        return new RemoveCartItemCommand(id);
    }
}

public sealed record ValidatedCartFieldCase(
    string FieldName,
    int InvalidValue,
    string Description)
{
    public static TheoryData<ValidatedCartFieldCase> QuantityFields => new()
    {
        new(nameof(AddCartItemCommand.Quantity), 0, "zero"),
        new(nameof(AddCartItemCommand.Quantity), -1, "negative"),
    };
}