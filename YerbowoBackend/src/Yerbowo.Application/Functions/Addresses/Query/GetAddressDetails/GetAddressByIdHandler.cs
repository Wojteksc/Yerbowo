namespace Yerbowo.Application.Functions.Addresses.Query.GetAddressDetails;

public class GetAddressByIdHandler(
    IAddressRepository addressRepository) : IQueryHandler<GetAddressByIdQuery, AddressDetailsDto?>
{
    public async Task<AddressDetailsDto?> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
    {
        var address = await addressRepository.GetAsync(request.Id);

        if (address is null || address.UserId != request.RequestingUserId)
            return null;

        return address.ToDetailsDto();
    }
}