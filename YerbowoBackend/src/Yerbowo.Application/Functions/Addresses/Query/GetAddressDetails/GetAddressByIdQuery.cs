namespace Yerbowo.Application.Functions.Addresses.Query.GetAddressDetails;

public record GetAddressByIdQuery(Guid Id, Guid RequestingUserId) : IQuery<AddressDetailsDto?> { }