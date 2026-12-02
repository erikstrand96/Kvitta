using System.Text.Json;
using Kvitta.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kvitta.Integration.Tests;

public class HealthCheckResponseWriterTests
{
    [Fact]
    public async Task WriteResponseAsync_ShouldWriteHealthReportAsJson()
    {
        var entry = new HealthReportEntry(
            HealthStatus.Degraded,
            "Database is slow.",
            TimeSpan.FromMilliseconds(12),
            null,
            new Dictionary<string, object> { ["server"] = "postgres" },
            ["database"]);
        var report = new HealthReport(
            new Dictionary<string, HealthReportEntry> { ["Postgres Database"] = entry },
            TimeSpan.FromMilliseconds(15));
        var context = new DefaultHttpContext();
        await using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await HealthCheckResponseWriter.WriteResponseAsync(context, report);

        Assert.Equal("application/json", context.Response.ContentType);
        responseBody.Position = 0;
        using var json = await JsonDocument.ParseAsync(responseBody);
        var root = json.RootElement;
        Assert.Equal("Degraded", root.GetProperty("status").GetString());
        Assert.Equal("00:00:00.0150000", root.GetProperty("totalDuration").GetString());

        var entryJson = root.GetProperty("entries").GetProperty("Postgres Database");
        Assert.Equal("Degraded", entryJson.GetProperty("status").GetString());
        Assert.Equal("Database is slow.", entryJson.GetProperty("description").GetString());
        Assert.Equal("postgres", entryJson.GetProperty("data").GetProperty("server").GetString());
        Assert.Equal("database", entryJson.GetProperty("tags")[0].GetString());
    }
}