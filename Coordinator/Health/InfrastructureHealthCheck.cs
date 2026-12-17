using Coordinator.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace Coordinator.Health;

public class InfrastructureHealthCheck : IHealthCheck
{
    private readonly IServiceScopeFactory _scopeFactory;

    public InfrastructureHealthCheck(
        IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            if (!await db.Database.CanConnectAsync(
                cancellationToken))
            {
                return HealthCheckResult.Unhealthy(
                    "MySQL is unavailable");
            }

            var redis = scope.ServiceProvider
                .GetRequiredService<IConnectionMultiplexer>();

            await redis.GetDatabase()
                .PingAsync()
                .WaitAsync(cancellationToken);

            return HealthCheckResult.Healthy(
                "MySQL and Redis are available");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                "Infrastructure is unavailable", ex);
        }
    }
}