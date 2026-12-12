namespace Yerbowo.Integration.Tests.Web.Helpers;

public static class AuthHelper
{
    public static async Task<HttpResponseMessage> RegisterAsync(
        HttpClient httpClient,
        RegisterCommand registerCommand)
    {
        return await httpClient.PostAsync("api/auth/register", CreateContent(registerCommand));
    }

    public static async Task<HttpResponseMessage> ConfirmEmailAsync(
        HttpClient httpClient,
        ConfirmRegistrationEmailCommand confirmEmailCommand)
    {
        return await httpClient.PostAsync("api/auth/confirmEmail", CreateContent(confirmEmailCommand));
    }

    public static async Task<(HttpResponseMessage Response, ResponseToken Token)> LoginAsync(
        HttpClient httpClient,
        LoginCommand loginCommand)
    {
        var response = await httpClient.PostAsync("api/auth/login", CreateContent(loginCommand));

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Login failed with status code {(int)response.StatusCode} ({response.StatusCode}). Response: {body}",
                inner: null,
                response.StatusCode);
        }

        var tokenDto = await response.ReadAsAsync<ResponseToken>();

        SetToken(httpClient, tokenDto.Token.Token);

        return (response, tokenDto);
    }

    public static async Task<HttpResponseMessage> SocialLoginAsync(
        HttpClient httpClient,
        SocialLoginCommand socialLoginCommand)
    {
        return await httpClient.PostAsync("api/auth/socialLogin", CreateContent(socialLoginCommand));
    }

    public static async Task<UserDetailsDto> SignUp(
        HttpClient httpClient,
        RegisterCommand registerCommand,
        IServiceProvider serviceProvider)
    {
        await RegisterAsync(httpClient, registerCommand);

        await using var scope = serviceProvider
            .GetRequiredService<IServiceScopeFactory>()
            .CreateAsyncScope();

        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var userDb = await userRepository.GetByEmailAsync(registerCommand.Email)
            ?? throw new InvalidOperationException(
                $"User '{registerCommand.Email}' was not found after registration.");

        var confirmEmailCommand = new ConfirmRegistrationEmailCommand(
            registerCommand.Email,
            userDb.VerificationToken);

        await ConfirmEmailAsync(httpClient, confirmEmailCommand);

        var loginCommand = new LoginCommand
        {
            FirstName = registerCommand.FirstName,
            LastName = registerCommand.LastName,
            Email = registerCommand.Email,
            Password = registerCommand.Password
        };

        await LoginAsync(httpClient, loginCommand);

        var responseUser = await httpClient.GetAsync($"api/users/{loginCommand.Email}");

        return await responseUser.ReadAsAsync<UserDetailsDto>();
    }

    public static void SetToken(HttpClient httpClient, string token)
    {
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private static StringContent CreateContent<T>(T command)
    {
        return new StringContent(
            JsonSerializer.Serialize(command),
            Encoding.UTF8,
            "application/json");
    }
}
