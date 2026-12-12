namespace Yerbowo.Application.Functions.Addresses.Query.GetAddresses;

public record GetAddressesByUserIdQuery(Guid RequestingUserId) : IQuery<IEnumerable<AddressDto>> { }