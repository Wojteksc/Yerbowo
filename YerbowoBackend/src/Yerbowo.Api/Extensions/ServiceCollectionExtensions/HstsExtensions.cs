namespace Yerbowo.Api.Extensions.ServiceCollectionExtensions;

public static class HstsExtensions
{
    public static void AddHstsOptions(this IServiceCollection services)
    {
        services.AddHsts(options =>
        {
            options.MaxAge = TimeSpan.FromDays(365);
            options.IncludeSubDomains = true;
        });
    }
}
