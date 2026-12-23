using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Context.Propagation;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Vortex.Application.Observability;
using Vortex.Infrastructure.Observability;

namespace Vortex.Api.Observability;

public static class OpenTelemetryExtensions
{
    public static WebApplicationBuilder AddVortexObservability(this WebApplicationBuilder builder)
    {
        Activity.DefaultIdFormat = ActivityIdFormat.W3C;
        Activity.ForceDefaultIdFormat = true;
        Sdk.SetDefaultTextMapPropagator(new CompositeTextMapPropagator(new TextMapPropagator[]
        {
            new TraceContextPropagator(),
            new BaggagePropagator()
        }));

        var options = new ObservabilityOptions();
        builder.Configuration.GetSection(ObservabilityOptions.SectionName).Bind(options);
        ApplyEnvironmentFallbacks(options);

        builder.Services.Configure<ObservabilityOptions>(opts =>
        {
            builder.Configuration.GetSection(ObservabilityOptions.SectionName).Bind(opts);
            ApplyEnvironmentFallbacks(opts);
        });

        var resourceBuilder = ResourceBuilder.CreateDefault()
            .AddService(
                serviceName: options.ServiceName,
                serviceVersion: options.ServiceVersion)
            .AddAttributes(new KeyValuePair<string, object>[]
            {
                new("deployment.environment", builder.Environment.EnvironmentName.ToLowerInvariant())
            });

        bool otlpEnabled = options.Otlp.Enabled;
        string? otlpEndpoint = options.Otlp.Endpoint;
        bool isGrpc = string.Equals(options.Otlp.Protocol, "grpc", StringComparison.OrdinalIgnoreCase);

        builder.Services.AddOpenTelemetry()
            .WithTracing(tracing =>
            {
                tracing.SetResourceBuilder(resourceBuilder);
                tracing.AddSource(VortexMetrics.MeterName);
                tracing.AddSource("Vortex.Messaging");
                tracing.AddAspNetCoreInstrumentation(aspNetOpts =>
                {
                    aspNetOpts.Filter = httpContext =>
                    {
                        var path = httpContext.Request.Path.Value;
                        return path == null || !path.Equals("/health", StringComparison.OrdinalIgnoreCase);
                    };
                    aspNetOpts.RecordException = true;
                });
                tracing.AddHttpClientInstrumentation(httpOpts =>
                {
                    httpOpts.RecordException = true;
                });
                tracing.AddNpgsql();

                if (otlpEnabled && !string.IsNullOrWhiteSpace(otlpEndpoint))
                {
                    tracing.AddOtlpExporter(otlp =>
                    {
                        otlp.Endpoint = BuildSignalEndpoint(otlpEndpoint, isGrpc, "/v1/traces");
                        otlp.Protocol = isGrpc ? OtlpExportProtocol.Grpc : OtlpExportProtocol.HttpProtobuf;
                    });
                }
            })
            .WithMetrics(metrics =>
            {
                metrics.SetResourceBuilder(resourceBuilder);
                metrics.AddMeter(VortexMetrics.MeterName);
                metrics.AddMeter("Microsoft.AspNetCore.Hosting");
                metrics.AddMeter("Microsoft.AspNetCore.Server.Kestrel");
                metrics.AddMeter("System.Net.Http");

                if (otlpEnabled && !string.IsNullOrWhiteSpace(otlpEndpoint))
                {
                    metrics.AddOtlpExporter(otlp =>
                    {
                        otlp.Endpoint = BuildSignalEndpoint(otlpEndpoint, isGrpc, "/v1/metrics");
                        otlp.Protocol = isGrpc ? OtlpExportProtocol.Grpc : OtlpExportProtocol.HttpProtobuf;
                    });
                }
            });

        if (otlpEnabled && !string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            builder.Logging.AddOpenTelemetry(logging =>
            {
                logging.SetResourceBuilder(resourceBuilder);
                logging.IncludeFormattedMessage = true;
                logging.IncludeScopes = true;
                logging.AddOtlpExporter(otlp =>
                {
                    otlp.Endpoint = BuildSignalEndpoint(otlpEndpoint, isGrpc, "/v1/logs");
                    otlp.Protocol = isGrpc ? OtlpExportProtocol.Grpc : OtlpExportProtocol.HttpProtobuf;
                });
            });
        }

        return builder;
    }

    private static Uri BuildSignalEndpoint(string rawEndpoint, bool isGrpc, string signalPath)
    {
        var trimmed = rawEndpoint.Trim().TrimEnd('/');
        if (isGrpc || trimmed.EndsWith(signalPath, StringComparison.OrdinalIgnoreCase))
        {
            return new Uri(trimmed);
        }

        return new Uri(trimmed + signalPath);
    }

    private static void ApplyEnvironmentFallbacks(ObservabilityOptions options)
    {
        var envEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");
        if (!string.IsNullOrWhiteSpace(envEndpoint) &&
            (string.IsNullOrWhiteSpace(options.Otlp.Endpoint) ||
             options.Otlp.Endpoint is "http://127.0.0.1:4317" or "http://localhost:4317"))
        {
            options.Otlp.Endpoint = envEndpoint.Trim();
        }

        var envProtocol = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL");
        if (!string.IsNullOrWhiteSpace(envProtocol))
        {
            options.Otlp.Protocol = envProtocol.Contains("http", StringComparison.OrdinalIgnoreCase)
                ? "http/protobuf"
                : "grpc";
        }
    }
}
