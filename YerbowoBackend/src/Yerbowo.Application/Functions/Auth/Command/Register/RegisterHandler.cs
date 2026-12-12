namespace Yerbowo.Application.Functions.Auth.Command.Register;

public class RegisterHandler
    (IUserRepository userRepository,
    IStringLocalizer<SharedResource> localizer,
    IWebEncoder webEncoder,
    IPasswordManager passwordManager) : ICommandHandler<RegisterCommand>
{
    public async Task Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByEmailAsync(request.Email))
            throw new EmailIsAlreadyInUseException(localizer);

        string token = webEncoder.Base64UrlEncodeGuid();
        var passwordHash = passwordManager.Secure(request.Password);

        var user = request.ToEntity(Guid.NewGuid(), passwordHash);
        user.SetRole("user");
        user.SetVerificationToken(token);
        
        user.Register();

        await userRepository.AddAsync(user);
    }
}