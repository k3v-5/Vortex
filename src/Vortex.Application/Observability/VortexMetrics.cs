using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace Vortex.Application.Observability;

/// <summary>
/// Vortex Canonical Enterprise Observability Metrics.
/// Provides strictly low-cardinality counters and histograms under Meter "Vortex".
/// </summary>
public static class VortexMetrics
{
    public const string MeterName = "Vortex";
    public const string MeterVersion = "1.0.0";

    public static readonly Meter Meter = new(MeterName, MeterVersion);

    public static readonly Counter<long> CacheRequests = Meter.CreateCounter<long>(
        "vortex.cache.requests",
        unit: "{requests}",
        description: "Number of cache requests partitioned by hit/miss and area.");

    public static readonly Counter<long> MessagingHandled = Meter.CreateCounter<long>(
        "vortex.messaging.handled",
        unit: "{messages}",
        description: "Number of background messages handled by type and outcome.");

    public static readonly Histogram<double> MessagingHandlerDuration = Meter.CreateHistogram<double>(
        "vortex.messaging.handler.duration",
        unit: "ms",
        description: "Duration of message handler execution in milliseconds.");

    public static readonly Counter<long> StorageOperations = Meter.CreateCounter<long>(
        "vortex.storage.operations",
        unit: "{operations}",
        description: "Number of object storage operations by type and status.");

    public static readonly Counter<long> FrontendEvents = Meter.CreateCounter<long>(
        "vortex.frontend.events",
        unit: "{events}",
        description: "Number of frontend telemetry events ingested by event type.");

    public static readonly Counter<long> SecurityDenials = Meter.CreateCounter<long>(
        "vortex.security.denials",
        unit: "{denials}",
        description: "Number of security denials recorded by reason.");

    public static readonly Counter<long> SlowRequests = Meter.CreateCounter<long>(
        "vortex.http.slow_requests",
        unit: "{requests}",
        description: "Number of HTTP requests exceeding the slow request threshold.");

    public static void RecordCacheHit(string area) =>
        CacheRequests.Add(1, new KeyValuePair<string, object?>("result", "hit"), new KeyValuePair<string, object?>("area", SanitizeTag(area)));

    public static void RecordCacheMiss(string area) =>
        CacheRequests.Add(1, new KeyValuePair<string, object?>("result", "miss"), new KeyValuePair<string, object?>("area", SanitizeTag(area)));

    public static void RecordMessageHandled(string messageType, string outcome) =>
        MessagingHandled.Add(1, new KeyValuePair<string, object?>("message_type", SanitizeTag(messageType)), new KeyValuePair<string, object?>("outcome", SanitizeTag(outcome)));

    public static void RecordMessageDuration(double elapsedMs) =>
        MessagingHandlerDuration.Record(elapsedMs);

    public static void RecordStorageOperation(string operation, string status) =>
        StorageOperations.Add(1, new KeyValuePair<string, object?>("operation", SanitizeTag(operation)), new KeyValuePair<string, object?>("status", SanitizeTag(status)));

    public static void RecordFrontendEvent(string eventType) =>
        FrontendEvents.Add(1, new KeyValuePair<string, object?>("type", SanitizeTag(eventType)));

    public static void RecordSecurityDenial(string reason) =>
        SecurityDenials.Add(1, new KeyValuePair<string, object?>("reason", SanitizeTag(reason)));

    public static void RecordSlowRequest() =>
        SlowRequests.Add(1);

    private static string SanitizeTag(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "unknown";
        var cleaned = value.Trim().ToLowerInvariant();
        return cleaned.Length > 64 ? cleaned[..64] : cleaned;
    }
}
