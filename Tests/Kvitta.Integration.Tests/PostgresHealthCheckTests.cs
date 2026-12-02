using Infrastructure.Database.Context;
using Kvitta.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kvitta.Integration.Tests;

public class PostgresHealthCheckTests
{
    [Fact]
    public async Task CheckHealthAsync_ShouldReturnUnhealthyWhenDatabaseIsUnavailable()
    {
        var options = new DbContextOptionsBuilder<KvittaDbContext>()
            .UseNpgsql("Host=127.0.0.1;Port=1;Database=kvitta;Username=kvitta;Password=kvitta;Timeout=1")
            .Options;
        await using var dbContext = new KvittaDbContext(options);
        var healthCheck = new PostgresHealthCheck(dbContext);

        var result = await healthCheck.CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Unhealthy, result.Status);
        Assert.Equal("PostgreSQL is unavailable.", result.Description);
    }
}