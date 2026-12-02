using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

namespace Kvitta.Extensions;

public static class StartupConfigurationExtensions
{
    extension(IServiceCollection services)
    {
        public void ConfigureOpenTelemetryOptions(IConfiguration config, ResourceBuilder resourceBuilder, bool isDevelopmentEnvironment)
        {
            services.AddOpenTelemetry().WithMetrics(metrics =>
            {
                metrics.SetResourceBuilder(resourceBuilder)
                    .AddHttpClientInstrumentation()
                    .AddAspNetCoreInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddProcessInstrumentation();

                var enableConsoleMetrics = config.GetValue<bool>("EnableConsoleMetrics");

                if (isDevelopmentEnvironment && enableConsoleMetrics)
                {
                    metrics.AddConsoleExporter();
                }

                metrics.AddOtlpExporter();
            });
        }
    }
}