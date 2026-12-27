using System.IO;
using System.Net.Sockets;
using Microsoft.Data.SqlClient;

namespace Yerbowo.Infrastructure.BackgroundJobs;

internal sealed class DatabaseInitializerJob(
    IServiceScopeFactory scopeFactory,
    ILogger<DatabaseInitializerJob> logger,
    TimeProvider timeProvider) : IHostedService
{
    private static readonly TimeSpan RetryBaseDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan RetryMaxDelay = TimeSpan.FromSeconds(30);
    private const int MaxAttempts = 6;

    private static readonly HashSet<int> TransientSqlErrorNumbers =
    [
        -2,
        20,
        4060,
        64,
        121,
        233,
        1205,
        4221,
        10053,
        10054,
        10060,
        10928,
        10929,
        11001,
        40197,
        40501,
        40613,
        49918,
        49919,
        49920
    ];

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Process: Database initialization");

        for (int attempt = 1; ; attempt++)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<YerbowoContext>();
                var passwordManager = scope.ServiceProvider.GetRequiredService<IPasswordManager>();
                var databaseInitializer = new DatabaseInitializer(dbContext, passwordManager);
                await databaseInitializer.Seed(cancellationToken);
                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex) when (!IsTransient(ex))
            {
                logger.LogError(ex, "Database initialization failed with a non-transient error. Not retrying.");
                throw;
            }
            catch (Exception ex) when (attempt < MaxAttempts)
            {
                TimeSpan delay = BackgroundJobBackoff.GetDelay(attempt, RetryBaseDelay, RetryMaxDelay);
                logger.LogWarning(
                    ex,
                    "Database initialization attempt {Attempt}/{MaxAttempts} failed. Retrying in {RetryDelay}.",
                    attempt,
                    MaxAttempts,
                    delay);

                await Task.Delay(delay, timeProvider, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Database initialization failed after {MaxAttempts} attempts.", MaxAttempts);
                throw;
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;

    private static bool IsTransient(Exception exception)
    {
        if (exception is SqlException sqlException)
        {
            foreach (SqlError error in sqlException.Errors)
            {
                if (TransientSqlErrorNumbers.Contains(error.Number))
                {
                    return true;
                }
            }
        }

        if (exception is TimeoutException or IOException or SocketException)
        {
            return true;
        }

        if (exception is AggregateException aggregateException)
        {
            return aggregateException.InnerExceptions.Any(IsTransient);
        }

        return exception.InnerException is not null && IsTransient(exception.InnerException);
    }
}
