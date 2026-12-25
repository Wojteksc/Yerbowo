namespace Yerbowo.Api.Extensions.ServiceCollectionExtensions;

public static class HealthCheckExtensions
{
    public static IServiceCollection AddHealthChecksOptions(this IServiceCollection services)
    {
        services
            .AddHealthChecks()
            .AddDbContextCheck<YerbowoContext>(
                "database",
                customTestQuery: async (context, cancellationToken) =>
                {
                    _ = await context.Users
                        .Select(user => new { user.Id, user.Email })
                        .FirstOrDefaultAsync(cancellationToken);

                    _ = await context.Products
                        .Select(product => new { product.Id, product.Code })
                        .FirstOrDefaultAsync(cancellationToken);

                    _ = await context.Orders
                        .Select(order => new { order.Id })
                        .FirstOrDefaultAsync(cancellationToken);

                    return true;
                },
                tags: new[] { "ready" });

        return services;
    }
}
