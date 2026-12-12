namespace Yerbowo.Application.Functions.Addresses.Query.GetAddresses;

public class GetAddressesByUserIdHandler(
    IAddressRepository addressRepository) : IQueryHandler<GetAddressesByUserIdQuery, IEnumerable<AddressDto>>
{
    public async Task<IEnumerable<AddressDto>> Handle(GetAddressesByUserIdQuery request, CancellationToken cancellationToken)
    {
        var addresses = await addressRepository.GetAddresses(request.RequestingUserId);

        return addresses.Select(a => a.ToDto());
    }
}