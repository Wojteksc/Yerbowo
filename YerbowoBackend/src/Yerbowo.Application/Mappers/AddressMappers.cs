namespace Yerbowo.Application.Mappers;

public static class AddressMappers
{
    public static AddressDto ToDto(this Address address) => new()
    {
        Id = address.Id,
        UserId = address.UserId,
        Alias = address.Alias,
        FirstName = address.FirstName,
        LastName = address.LastName,
        Street = address.Street,
        BuildingNumber = address.BuildingNumber,
        ApartmentNumber = address.ApartmentNumber,
        Place = address.Place,
        PostCode = address.PostCode,
        Phone = address.Phone,
        Email = address.Email.Value,
        Nip = address.Nip,
        Company = address.Company
    };

    public static AddressDetailsDto ToDetailsDto(this Address address) => new()
    {
        Id = address.Id,
        UserId = address.UserId,
        Alias = address.Alias,
        FirstName = address.FirstName,
        LastName = address.LastName,
        Street = address.Street,
        BuildingNumber = address.BuildingNumber,
        ApartmentNumber = address.ApartmentNumber,
        Place = address.Place,
        PostCode = address.PostCode,
        Phone = address.Phone,
        Email = address.Email.Value,
        Nip = address.Nip,
        Company = address.Company
    };

    public static Address ToEntity(this CreateAddressCommand command, Guid id, Guid userId) => new(
        id,
        userId,
        command.Alias,
        command.FirstName,
        command.LastName,
        command.Street,
        command.BuildingNumber,
        command.ApartmentNumber,
        command.Place,
        command.PostCode,
        command.Phone,
        command.Email,
        command.Nip,
        command.Company);

    public static void UpdateFromCommand(this Address address, ChangeAddressCommand command)
    {
        address.Update(
            command.Alias,
            command.FirstName,
            command.LastName,
            command.Street,
            command.BuildingNumber,
            command.ApartmentNumber,
            command.Place,
            command.PostCode,
            command.Phone,
            command.Email,
            command.Nip,
            command.Company);
    }
}