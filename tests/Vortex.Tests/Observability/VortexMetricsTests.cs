using System.Collections.Generic;
using System.Diagnostics.Metrics;
using FluentAssertions;
using Vortex.Application.Observability;
using Xunit;

namespace Vortex.Tests.Observability;

public class VortexMetricsTests
{
    [Fact]
    public void Meter_HasCanonicalNameAndVersion()
    {
        VortexMetrics.MeterName.Should().Be("Vortex");
        VortexMetrics.MeterVersion.Should().Be("1.0.0");
        VortexMetrics.Meter.Name.Should().Be("Vortex");
    }

    [Fact]
    public void RecordingMethods_ExecuteWithoutThrowing()
    {
        var listener = new MeterListener();
        var recordedValues = new List<(string InstrumentName, object Value)>();

        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == VortexMetrics.MeterName)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };

        listener.SetMeasurementEventCallback<long>((instrument, measurement, tags, state) =>
        {
            recordedValues.Add((instrument.Name, measurement));
        });

        listener.SetMeasurementEventCallback<double>((instrument, measurement, tags, state) =>
        {
            recordedValues.Add((instrument.Name, measurement));
        });

        listener.Start();

        try
        {
            // Act
            VortexMetrics.RecordCacheHit("permissions");
            VortexMetrics.RecordCacheMiss("permissions");
            VortexMetrics.RecordMessageHandled("SecurityAuditLog", "success");
            VortexMetrics.RecordMessageDuration(42.5);
            VortexMetrics.RecordStorageOperation("upload", "success");
            VortexMetrics.RecordFrontendEvent("screen_view");
            VortexMetrics.RecordSecurityDenial("AUTH-403");
            VortexMetrics.RecordSlowRequest();

            // Assert
            recordedValues.Should().NotBeEmpty();
            recordedValues.Should().Contain(x => x.InstrumentName == "vortex.cache.requests");
            recordedValues.Should().Contain(x => x.InstrumentName == "vortex.messaging.handled");
            recordedValues.Should().Contain(x => x.InstrumentName == "vortex.messaging.handler.duration");
            recordedValues.Should().Contain(x => x.InstrumentName == "vortex.storage.operations");
            recordedValues.Should().Contain(x => x.InstrumentName == "vortex.frontend.events");
            recordedValues.Should().Contain(x => x.InstrumentName == "vortex.security.denials");
            recordedValues.Should().Contain(x => x.InstrumentName == "vortex.http.slow_requests");
        }
        finally
        {
            listener.Dispose();
        }
    }
}
