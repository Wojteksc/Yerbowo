namespace Yerbowo.Application.Functions.Addresses.Command.CreateAddresses;

public class CreateAddressHandler(
    IAddressRepository addressRepository,
    IIdGenerator idGenerator) : ICommandHandler<CreateAddressCommand, Guid>
{
    public async Task<Guid> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
    {
        var address = request.ToEntity(idGenerator.Generate(), request.RequestingUserId);

        await addressRepository.AddAsync(address);

        return address.Id;
    }
}