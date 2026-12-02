using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kvitta.HealthChecks;

public static class HealthCheckResponseWriter
{
    public static Task WriteResponseAsync(HttpContext context, HealthReport report)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = report.Status.ToString(),
            totalDuration = report.TotalDuration,
            entries = report.Entries.ToDictionary(
                entry => entry.Key,
                entry => new
                {
                    data = entry.Value.Data,
                    description = entry.Value.Description,
                    duration = entry.Value.Duration,
                    status = entry.Value.Status.ToString(),
                    tags = entry.Value.Tags
                })
        };

        return JsonSerializer.SerializeAsync(
            context.Response.Body,
            response,
            new JsonSerializerOptions(JsonSerializerDefaults.Web),
            context.RequestAborted);
    }
}