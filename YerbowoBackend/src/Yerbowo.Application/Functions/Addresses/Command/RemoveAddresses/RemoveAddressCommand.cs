namespace Yerbowo.Application.Functions.Addresses.Command.RemoveAddresses;

public record RemoveAddressCommand(Guid Id, Guid RequestingUserId) : ICommand {}