namespace Yerbowo.Unit.Tests.Common;

public static class AddressMother
{
    public static readonly Guid DefaultUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static Address Valid(
        Guid? id = null,
        Guid? userId = null,
        string alias = "Home",
        string firstName = "John",
        string lastName = "Doe",
        string street = "Main Street",
        string buildingNumber = "10",
        string apartmentNumber = "5",
        string place = "Warsaw",
        string postCode = "00-001",
        string phone = "123-456-789",
        string email = "john.doe@example.com",
        string? nip = null,
        string? company = null)
    {
        return new Address(
            id ?? Guid.NewGuid(),
            userId ?? DefaultUserId,
            alias,
            firstName,
            lastName,
            street,
            buildingNumber,
            apartmentNumber,
            place,
            postCode,
            phone,
            new Email(email),
            nip!,
            company!);
    }

    public static Address Minimal(
        Guid? id = null,
        Guid? userId = null)
    {
        return Valid(id, userId, apartmentNumber: "");
    }

    public static Address WithNip(
        string nip = "1234567890",
        string? company = null,
        Guid? id = null,
        Guid? userId = null)
    {
        return Valid(id, userId, nip: nip, company: company);
    }

    public static Address WithCompany(
        string company = "Acme Corp",
        Guid? id = null,
        Guid? userId = null)
    {
        return Valid(id, userId, company: company);
    }

    public static Address WithEmptyOptionalFields(
        Guid? id = null,
        Guid? userId = null)
    {
        return Valid(id, userId, apartmentNumber: "", nip: null, company: null);
    }

    public static Address WithApartmentNumber(
        string apartmentNumber = "42",
        Guid? id = null,
        Guid? userId = null)
    {
        return Valid(id, userId, apartmentNumber: apartmentNumber);
    }
}

public static class ChangeAddressCommandMother
{
    public static ChangeAddressCommand Valid(
        Guid? id = null,
        string alias = "Home Updated",
        string firstName = "Jane",
        string lastName = "Smith",
        string street = "Updated Street",
        string buildingNumber = "20",
        string apartmentNumber = "10",
        string place = "Krakow",
        string postCode = "30-001",
        string phone = "987-654-321",
        string email = "jane.smith@example.com",
        string? nip = "0987654321",
        string? company = "New Corp")
    {
        return new ChangeAddressCommand
        {
            Id = id ?? Guid.NewGuid(),
            RequestingUserId = AddressMother.DefaultUserId,
            Alias = alias,
            FirstName = firstName,
            LastName = lastName,
            Street = street,
            BuildingNumber = buildingNumber,
            ApartmentNumber = apartmentNumber,
            Place = place,
            PostCode = postCode,
            Phone = phone,
            Email = email,
            Nip = nip!,
            Company = company!
        };
    }

    public static ChangeAddressCommand WithChanges(
        Guid addressId,
        string alias = "Home Updated",
        string firstName = "Jane",
        string lastName = "Smith",
        string street = "Updated Street",
        string buildingNumber = "20",
        string apartmentNumber = "10",
        string place = "Krakow",
        string postCode = "30-001",
        string phone = "987-654-321",
        string email = "jane.smith@example.com",
        string? nip = "0987654321",
        string? company = "New Corp")
    {
        return Valid(
            id: addressId,
            alias: alias,
            firstName: firstName,
            lastName: lastName,
            street: street,
            buildingNumber: buildingNumber,
            apartmentNumber: apartmentNumber,
            place: place,
            postCode: postCode,
            phone: phone,
            email: email,
            nip: nip,
            company: company);
    }

    public static ChangeAddressCommand Minimal(
        Guid? id = null,
        string alias = "Minimal",
        string firstName = "Min",
        string lastName = "User",
        string street = "Street",
        string buildingNumber = "1",
        string place = "Place",
        string postCode = "00-001",
        string phone = "111-111-111",
        string email = "min@example.com")
    {
        return new ChangeAddressCommand
        {
            Id = id ?? Guid.NewGuid(),
            RequestingUserId = AddressMother.DefaultUserId,
            Alias = alias,
            FirstName = firstName,
            LastName = lastName,
            Street = street,
            BuildingNumber = buildingNumber,
            ApartmentNumber = "",
            Place = place,
            PostCode = postCode,
            Phone = phone,
            Email = email,
            Nip = null,
            Company = null
        };
    }

    public static ChangeAddressCommand WithInvalidValue(
        string fieldName,
        string invalidValue,
        Guid? id = null)
    {
        var cmd = Valid(id: id);
        
        return fieldName switch
        {
            nameof(ChangeAddressCommand.Alias) => cmd with { Alias = invalidValue },
            nameof(ChangeAddressCommand.FirstName) => cmd with { FirstName = invalidValue },
            nameof(ChangeAddressCommand.LastName) => cmd with { LastName = invalidValue },
            nameof(ChangeAddressCommand.Street) => cmd with { Street = invalidValue },
            nameof(ChangeAddressCommand.BuildingNumber) => cmd with { BuildingNumber = invalidValue },
            nameof(ChangeAddressCommand.Place) => cmd with { Place = invalidValue },
            nameof(ChangeAddressCommand.PostCode) => cmd with { PostCode = invalidValue },
            nameof(ChangeAddressCommand.Phone) => cmd with { Phone = invalidValue },
            nameof(ChangeAddressCommand.Email) => cmd with { Email = invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }

    public static ChangeAddressCommand WithInvalidEmail(
        string email = "not-an-email",
        Guid? id = null)
    {
        return Valid(id: id, email: email);
    }

    public static ChangeAddressCommand WithApartmentNumber(
        string apartmentNumber = "99",
        Guid? id = null)
    {
        return Valid(id: id, apartmentNumber: apartmentNumber);
    }

    public static ChangeAddressCommand WithEmptyApartmentNumber(
        Guid? id = null)
    {
        return Valid(id: id, apartmentNumber: "");
    }

    public static ChangeAddressCommand WithOptionalFields(
        string nip = "1234567890",
        string company = "Test Corp",
        Guid? id = null)
    {
        return Valid(id: id, nip: nip, company: company);
    }
}

public static class CreateAddressCommandMother
{
    public static CreateAddressCommand Valid(
        Guid? userId = null,
        string alias = "Home",
        string firstName = "John",
        string lastName = "Doe",
        string street = "Main Street",
        string buildingNumber = "10",
        string apartmentNumber = "5",
        string place = "Warsaw",
        string postCode = "00-001",
        string phone = "123-456-789",
        string email = "john.doe@example.com",
        string nip = "1234567890",
        string company = "Test Corp")
    {
        return new CreateAddressCommand
        {
            RequestingUserId = userId ?? Guid.NewGuid(),
            Alias = alias,
            FirstName = firstName,
            LastName = lastName,
            Street = street,
            BuildingNumber = buildingNumber,
            ApartmentNumber = apartmentNumber,
            Place = place,
            PostCode = postCode,
            Phone = phone,
            Email = email,
            Nip = nip,
            Company = company
        };
    }

    public static CreateAddressCommand Minimal(
        Guid? userId = null,
        string alias = "Minimal",
        string firstName = "Min",
        string lastName = "User",
        string street = "Street",
        string buildingNumber = "1",
        string place = "Place",
        string postCode = "00-001",
        string phone = "111-111-111",
        string email = "min@example.com")
    {
        return new CreateAddressCommand
        {
            RequestingUserId = userId ?? Guid.NewGuid(),
            Alias = alias,
            FirstName = firstName,
            LastName = lastName,
            Street = street,
            BuildingNumber = buildingNumber,
            ApartmentNumber = "",
            Place = place,
            PostCode = postCode,
            Phone = phone,
            Email = email,
            Nip = null,
            Company = null
        };
    }

    public static CreateAddressCommand WithOptionalFields(
        string nip = "1234567890",
        string company = "Test Corp",
        Guid? userId = null)
    {
        return Valid(userId: userId, nip: nip, company: company);
    }

    public static CreateAddressCommand WithInvalidValue(
        string fieldName,
        string invalidValue,
        Guid? userId = null)
    {
        var cmd = Valid(userId: userId);
        
        return fieldName switch
        {
            nameof(CreateAddressCommand.Alias) => cmd with { Alias = invalidValue },
            nameof(CreateAddressCommand.FirstName) => cmd with { FirstName = invalidValue },
            nameof(CreateAddressCommand.LastName) => cmd with { LastName = invalidValue },
            nameof(CreateAddressCommand.Street) => cmd with { Street = invalidValue },
            nameof(CreateAddressCommand.BuildingNumber) => cmd with { BuildingNumber = invalidValue },
            nameof(CreateAddressCommand.Place) => cmd with { Place = invalidValue },
            nameof(CreateAddressCommand.PostCode) => cmd with { PostCode = invalidValue },
            nameof(CreateAddressCommand.Phone) => cmd with { Phone = invalidValue },
            nameof(CreateAddressCommand.Email) => cmd with { Email = invalidValue },
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };
    }
}

public sealed record ValidatedFieldCase(
    string FieldName,
    string InvalidValue,
    string Description)
{
    public static TheoryData<ValidatedFieldCase> All => new()
    {
        new(nameof(ChangeAddressCommand.Alias), "", "empty string"),
        new(nameof(ChangeAddressCommand.Alias), null!, "null"),

        new(nameof(ChangeAddressCommand.FirstName), "", "empty string"),
        new(nameof(ChangeAddressCommand.FirstName), null!, "null"),

        new(nameof(ChangeAddressCommand.LastName), "", "empty string"),
        new(nameof(ChangeAddressCommand.LastName), null!, "null"),

        new(nameof(ChangeAddressCommand.Street), "", "empty string"),
        new(nameof(ChangeAddressCommand.Street), null!, "null"),

        new(nameof(ChangeAddressCommand.BuildingNumber), "", "empty string"),
        new(nameof(ChangeAddressCommand.BuildingNumber), null!, "null"),

        new(nameof(ChangeAddressCommand.Place), "", "empty string"),
        new(nameof(ChangeAddressCommand.Place), null!, "null"),

        new(nameof(ChangeAddressCommand.PostCode), "", "empty string"),
        new(nameof(ChangeAddressCommand.PostCode), null!, "null"),

        new(nameof(ChangeAddressCommand.Phone), "", "empty string"),
        new(nameof(ChangeAddressCommand.Phone), null!, "null"),

        new(nameof(ChangeAddressCommand.Email), "", "empty string"),
        new(nameof(ChangeAddressCommand.Email), null!, "null"),
        new(nameof(ChangeAddressCommand.Email), "   ", "whitespace"),
        new(nameof(ChangeAddressCommand.Email), "not-an-email", "invalid format"),
        new(nameof(ChangeAddressCommand.Email), "user@", "invalid format"),
        new(nameof(ChangeAddressCommand.Email), "@domain.com", "invalid format"),
    };
}