using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Api.Middlewares;
using Xunit;

namespace Vortex.Tests.Observability;

public class GlobalExceptionHandlerTests
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly Mock<ILogger<GlobalExceptionHandler>> _loggerMock = new();
    private readonly Mock<IHostEnvironment> _envMock = new();

    [Fact]
    public async Task WhenExceptionOccursInProduction_EmitsRfc9457ProblemDetailsWithSanitizedMessage()
    {
        // Arrange
        _envMock.Setup(e => e.EnvironmentName).Returns("Production");

        var handler = new GlobalExceptionHandler(_loggerMock.Object, _envMock.Object);

        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Path = "/api/v1/invoices";
        context.Response.Body = new MemoryStream();

        var exception = new InvalidOperationException("Fatal database disk error: secret_server_ip:5432");

        // Act
        bool handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        context.Response.ContentType.Should().StartWith("application/problem+json");

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body, JsonOptions);

        problem.Should().NotBeNull();
        problem!.Status.Should().Be(500);
        problem.Title.Should().Be("Internal Server Error");
        problem.Detail.Should().NotContain("secret_server_ip", "production error details must be sanitized");
        problem.Detail.Should().Contain("unexpected error");
        problem.Instance.Should().Be("POST /api/v1/invoices");
        problem.Extensions.Should().ContainKey("traceId");
        problem.Extensions.Should().ContainKey("code");
        problem.Extensions["code"]?.ToString().Should().Be("INTERNAL_SERVER_ERROR");
    }

    [Fact]
    public async Task WhenExceptionOccursInDevelopment_IncludesExceptionDetails()
    {
        // Arrange
        _envMock.Setup(e => e.EnvironmentName).Returns("Development");

        var handler = new GlobalExceptionHandler(_loggerMock.Object, _envMock.Object);

        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/api/v1/debug";
        context.Response.Body = new MemoryStream();

        var exception = new ArgumentNullException("targetParam", "Specific dev debug message");

        // Act
        bool handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        handled.Should().BeTrue();
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body, JsonOptions);

        problem.Should().NotBeNull();
        problem!.Detail.Should().Contain("Specific dev debug message");
    }
}
