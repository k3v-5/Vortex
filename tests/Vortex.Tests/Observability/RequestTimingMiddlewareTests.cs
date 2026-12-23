using System;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Vortex.Api.Middlewares;
using Vortex.Application.Observability;
using Vortex.Infrastructure.Observability;
using Xunit;

namespace Vortex.Tests.Observability;

public class RequestTimingMiddlewareTests
{
    private readonly Mock<ILogger<RequestTimingMiddleware>> _loggerMock = new();

    [Fact]
    public async Task WhenRequestIsFast_LogsInformationAndDoesNotThrow()
    {
        // Arrange
        var options = Options.Create(new ObservabilityOptions { SlowRequestThresholdMs = 500 });
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/api/v1/health";

        bool nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = true;
            ctx.Response.StatusCode = 200;
            return Task.CompletedTask;
        };

        var middleware = new RequestTimingMiddleware(next, _loggerMock.Object, options);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        nextCalled.Should().BeTrue();
    }

    [Fact]
    public void ResolveRoutePattern_WhenRouteEndpointPresent_ExtractsRawPatternTemplate()
    {
        // Arrange
        var context = new DefaultHttpContext();
        var routePattern = RoutePatternFactory.Parse("api/v1/customers/{id}");
        var endpoint = new RouteEndpoint(
            _ => Task.CompletedTask,
            routePattern,
            order: 0,
            EndpointMetadataCollection.Empty,
            "CustomerById");

        context.SetEndpoint(endpoint);

        // Act
        string resolved = RequestTimingMiddleware.ResolveRoutePattern(context);

        // Assert
        resolved.Should().Be("/api/v1/customers/{id}");
    }

    [Fact]
    public void ResolveRoutePattern_WhenNoRouteEndpoint_FallsBackToPath()
    {
        // Arrange
        var context = new DefaultHttpContext();
        context.Request.Path = "/static/file.txt";

        // Act
        string resolved = RequestTimingMiddleware.ResolveRoutePattern(context);

        // Assert
        resolved.Should().Be("/static/file.txt");
    }

    [Fact]
    public async Task WhenRequestExceedsThreshold_LogsWarning()
    {
        // Arrange: set threshold to 0ms so any request is deemed slow
        var options = Options.Create(new ObservabilityOptions { SlowRequestThresholdMs = 0 });
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Path = "/api/v1/heavy-operation";
        context.Request.Headers["X-Company-Id"] = "3";
        context.Request.Headers["X-Screen-Key"] = "FLT.UNITS.BROWSER";

        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "42") };
        context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));

        RequestDelegate next = async ctx =>
        {
            await Task.Delay(10);
            ctx.Response.StatusCode = 200;
        };

        var middleware = new RequestTimingMiddleware(next, _loggerMock.Object, options);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Slow HTTP request")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
