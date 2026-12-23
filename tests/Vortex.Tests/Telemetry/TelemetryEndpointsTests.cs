using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Vortex.Api.Endpoints;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Xunit;

namespace Vortex.Tests.Telemetry;

[Collection("ApiIntegrationTests")]
public class TelemetryEndpointsTests
{
    private readonly WebApplicationFactory<Program> _factory;

    public TelemetryEndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Telemetry_FrontendEvents_Returns202Accepted_AndDispatchesToMessageBus()
    {
        var busMock = new Mock<IMessageBus>();
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(busMock.Object);
            });
        }).CreateClient();

        var payload = new FrontendTelemetryBatchRequest(new List<FrontendEventDto>
        {
            new("ui_click", "VortexButton", "Fleet.AssignmentOrderBrowser", "User clicked Submit", DateTime.UtcNow),
            new("api_error", "VortexApiClient", "Fleet.AssignmentOrderBrowser", "HTTP 500 Internal Error", DateTime.UtcNow)
        });

        var response = await client.PostAsJsonAsync("/api/v1/telemetry/frontend-events", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);

        busMock.Verify(b => b.PublishAsync(
            It.Is<IngestFrontendTelemetryCommand>(c => c.EventType == "ui_click" && c.ComponentName == "VortexButton"),
            It.IsAny<CancellationToken>()), Times.Once);

        busMock.Verify(b => b.PublishAsync(
            It.Is<IngestFrontendTelemetryCommand>(c => c.EventType == "api_error" && c.ComponentName == "VortexApiClient"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Telemetry_FrontendEvents_Returns400BadRequest_WhenEventsEmpty()
    {
        var client = _factory.CreateClient();
        var payload = new FrontendTelemetryBatchRequest(new List<FrontendEventDto>());

        var response = await client.PostAsJsonAsync("/api/v1/telemetry/frontend-events", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Telemetry_ReportIncident_Returns202Accepted_AndDispatchesIncidentCommand()
    {
        var busMock = new Mock<IMessageBus>();
        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(busMock.Object);
            });
        }).CreateClient();

        var payload = new ReportIncidentRequest(
            "vtx-inc-manual-test",
            "Critical Component Render Crash",
            "ChunkLoadError",
            "at renderView (App.tsx:42)",
            "/fleet/assignment-orders",
            500,
            new Dictionary<string, string> { { "browser", "Chrome" } });

        var response = await client.PostAsJsonAsync("/api/v1/telemetry/report-incident", payload);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);

        busMock.Verify(b => b.PublishAsync(
            It.Is<RecordErrorIncidentCommand>(c =>
                c.IncidentKey == "vtx-inc-manual-test" &&
                c.Title == "Critical Component Render Crash" &&
                c.ErrorType == "ChunkLoadError"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Telemetry_ReportIncident_Returns400BadRequest_WhenTitleMissing()
    {
        var client = _factory.CreateClient();
        var payload = new ReportIncidentRequest(
            "vtx-inc-empty",
            "",
            "Error",
            "stack",
            null,
            null,
            null);

        var response = await client.PostAsJsonAsync("/api/v1/telemetry/report-incident", payload);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
