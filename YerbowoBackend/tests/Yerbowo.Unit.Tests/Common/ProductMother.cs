namespace Yerbowo.Unit.Tests.Common;

public static class ProductMother
{
    private static readonly Guid DefaultCategoryId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid DefaultSubcategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001");

    public static Product Valid(
        Guid? id = null,
        Guid? subcategoryId = null,
        string code = "Code",
        string name = "Product Name",
        string description = "Product Description",
        decimal price = 34m,
        decimal oldPrice = 0m,
        int stock = 10,
        ProductState state = ProductState.None,
        string image = "image.png")
    {
        var resolvedSubcategoryId = subcategoryId ?? DefaultSubcategoryId;

        var product = new Product(
            id ?? Guid.NewGuid(),
            resolvedSubcategoryId,
            code,
            name,
            description,
            price,
            oldPrice,
            stock,
            state,
            image);

        var category = new Category(DefaultCategoryId, "Test Category", "Description", "category-image.png");
        var subcategory = new Subcategory(resolvedSubcategoryId, category.Id, "Test Subcategory", "Description", "sub-image.png");

        return Attach(product, subcategory, category);
    }

    public static Product Attach(Product product, Subcategory subcategory, Category category)
    {
        AttachCategory(subcategory, category);
        return AttachSubcategory(product, subcategory);
    }

    public static Product AttachSubcategory(Product product, Subcategory subcategory)
        => SetProperty(typeof(Product), product, nameof(Product.Subcategory), subcategory);

    public static Subcategory AttachCategory(Subcategory subcategory, Category category)
        => SetProperty(typeof(Subcategory), subcategory, nameof(Subcategory.Category), category);

    private static T SetProperty<T>(Type type, T instance, string propertyName, object value)
    {
        var property = type.GetProperty(propertyName)
            ?? throw new InvalidOperationException($"Property {type.Name}.{propertyName} was not found.");

        property.SetValue(instance, value);
        return instance;
    }

    public static Product WithPromotionPrice(
        decimal price = 20m,
        decimal oldPrice = 34m,
        Guid? id = null,
        Guid? subcategoryId = null)
    {
        var product = Valid(
            id: id,
            subcategoryId: subcategoryId,
            price: price,
            oldPrice: oldPrice,
            state: ProductState.Promotion);
        return product;
    }

    public static Product Removed(
        Guid? id = null,
        Guid? subcategoryId = null)
    {
        var product = Valid(id: id, subcategoryId: subcategoryId);
        product.Remove();
        return product;
    }
}

public static class CreateProductCommandMother
{
    public static CreateProductCommand Valid(
        Guid? subcategoryId = null,
        string code = "Code",
        string name = "Product Name",
        string description = "Product Description",
        decimal price = 34m,
        int stock = 10,
        ProductState state = ProductState.None,
        string image = "image.png")
    {
        return new CreateProductCommand
        {
            SubcategoryId = subcategoryId ?? Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = description,
            Price = price,
            Stock = stock,
            State = state,
            Image = image
        };
    }

    public static CreateProductCommand WithInvalidValue(
        string fieldName,
        object invalidValue,
        Guid? subcategoryId = null)
    {
        var cmd = Valid(subcategoryId: subcategoryId);
        
        return fieldName switch
        {
            nameof(CreateProductCommand.Code) => cmd with { Code = (string)invalidValue },
            nameof(CreateProductCommand.Name) => cmd with { Name = (string)invalidValue },
            nameof(CreateProductCommand.Description) => cmd with { Description = (string)invalidValue },
            nameof(CreateProductCommand.Price) => cmd with { Price = (decimal)invalidValue },
            nameof(CreateProductCommand.Stock) => cmd with { Stock = (int)invalidValue },
            nameof(CreateProductCommand.Image) => cmd with { Image = (string)invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }
}

public static class ChangeProductCommandMother
{
    public static ChangeProductCommand Valid(
        Guid? id = null,
        Guid? subcategoryId = null,
        string code = "Code_new",
        string name = "Name_new",
        string description = "Description_new",
        decimal price = 20m,
        int stock = 5,
        ProductState state = ProductState.Bestseller,
        string image = "Image_new.png")
    {
        return new ChangeProductCommand
        {
            Id = id ?? Guid.NewGuid(),
            SubcategoryId = subcategoryId ?? Guid.NewGuid(),
            Code = code,
            Name = name,
            Description = description,
            Price = price,
            Stock = stock,
            State = state,
            Image = image
        };
    }

    public static ChangeProductCommand WithInvalidValue(
        string fieldName,
        object invalidValue,
        Guid? id = null,
        Guid? subcategoryId = null)
    {
        var cmd = Valid(id: id, subcategoryId: subcategoryId);
        
        return fieldName switch
        {
            nameof(ChangeProductCommand.Code) => cmd with { Code = (string)invalidValue },
            nameof(ChangeProductCommand.Name) => cmd with { Name = (string)invalidValue },
            nameof(ChangeProductCommand.Description) => cmd with { Description = (string)invalidValue },
            nameof(ChangeProductCommand.Price) => cmd with { Price = (decimal)invalidValue },
            nameof(ChangeProductCommand.Stock) => cmd with { Stock = (int)invalidValue },
            nameof(ChangeProductCommand.Image) => cmd with { Image = (string)invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }

    public static ChangeProductCommand WithPromotionPrice(
        decimal price,
        Guid? id = null,
        Guid? subcategoryId = null)
    {
        return Valid(id: id, subcategoryId: subcategoryId, price: price, state: ProductState.Promotion);
    }
}

public static class RemoveProductCommandMother
{
    public static RemoveProductCommand Valid(
        Guid? id = null)
    {
        return new RemoveProductCommand(id ?? Guid.NewGuid());
    }
}

public sealed record ValidatedProductFieldCase(
    string FieldName,
    object InvalidValue,
    string Description)
{
    public static TheoryData<ValidatedProductFieldCase> CreateFields => new()
    {
        new(nameof(CreateProductCommand.Code), "", "empty string"),
        new(nameof(CreateProductCommand.Code), null!, "null"),
        
        new(nameof(CreateProductCommand.Description), "", "empty string"),
        new(nameof(CreateProductCommand.Description), null!, "null"),
        
        new(nameof(CreateProductCommand.Image), "", "empty string"),
        new(nameof(CreateProductCommand.Image), null!, "null"),
    };

    public static TheoryData<ValidatedProductFieldCase> ChangeFields => new()
    {
        new(nameof(ChangeProductCommand.Code), "", "empty string"),
        new(nameof(ChangeProductCommand.Code), null!, "null"),
        
        new(nameof(ChangeProductCommand.Description), "", "empty string"),
        new(nameof(ChangeProductCommand.Description), null!, "null"),
        
        new(nameof(ChangeProductCommand.Image), "", "empty string"),
        new(nameof(ChangeProductCommand.Image), null!, "null"),
    };
}