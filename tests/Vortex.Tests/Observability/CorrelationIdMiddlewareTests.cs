using System.Diagnostics;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Api.Middlewares;
using Xunit;

namespace Vortex.Tests.Observability;

public class CorrelationIdMiddlewareTests
{
    private readonly Mock<ILogger<CorrelationIdMiddleware>> _loggerMock = new();

    [Fact]
    public async Task WhenValidCorrelationIdProvided_PropagatesInResponseAndActivity()
    {
        // Arrange
        const string expectedCorrelationId = "test-corr-12345";
        var context = new DefaultHttpContext();
        context.Request.Headers[CorrelationIdMiddleware.CorrelationIdHeader] = expectedCorrelationId;

        bool nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        };

        var middleware = new CorrelationIdMiddleware(next, _loggerMock.Object);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        nextCalled.Should().BeTrue();
        context.Response.Headers[CorrelationIdMiddleware.CorrelationIdHeader].ToString().Should().Be(expectedCorrelationId);
        context.Response.Headers.Should().ContainKey(CorrelationIdMiddleware.TraceParentHeader);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid$char*")]
    [InlineData("has spaces")]
    public async Task WhenInvalidOrEmptyCorrelationIdProvided_GeneratesFallbackTraceId(string invalidId)
    {
        // Arrange
        var context = new DefaultHttpContext();
        if (!string.IsNullOrEmpty(invalidId))
        {
            context.Request.Headers[CorrelationIdMiddleware.CorrelationIdHeader] = invalidId;
        }

        bool nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        };

        var middleware = new CorrelationIdMiddleware(next, _loggerMock.Object);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        nextCalled.Should().BeTrue();
        string emittedCorrelationId = context.Response.Headers[CorrelationIdMiddleware.CorrelationIdHeader].ToString();
        emittedCorrelationId.Should().NotBeNullOrWhiteSpace();
        emittedCorrelationId.Should().NotBe(invalidId);
        CorrelationIdMiddleware.IsValidCorrelationId(emittedCorrelationId).Should().BeTrue();
    }

    [Fact]
    public void IsValidCorrelationId_Exceeding64Chars_ReturnsFalse()
    {
        string tooLong = new('a', 65);
        CorrelationIdMiddleware.IsValidCorrelationId(tooLong).Should().BeFalse();

        string exactLimit = new('a', 64);
        CorrelationIdMiddleware.IsValidCorrelationId(exactLimit).Should().BeTrue();
    }
}
