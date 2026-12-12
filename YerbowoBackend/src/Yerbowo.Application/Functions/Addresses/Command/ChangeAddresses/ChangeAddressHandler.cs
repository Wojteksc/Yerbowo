namespace Yerbowo.Application.Functions.Addresses.Command.ChangeAddresses;

public class ChangeAddressHandler(
    IAddressRepository addressRepository,
    IStringLocalizer<SharedResource> localizer) : ICommandHandler<ChangeAddressCommand>
{
    public async Task Handle(ChangeAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await addressRepository.GetAsync(request.Id);

        if (address is null || address.UserId != request.RequestingUserId)
            throw new AddressNotFoundException(localizer);

        address.UpdateFromCommand(request);

        await addressRepository.UpdateAsync(address);
    }
}