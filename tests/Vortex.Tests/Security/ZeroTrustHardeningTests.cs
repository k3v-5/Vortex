using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Api.Middlewares;
using Vortex.Application.Common.Caching;
using Vortex.Application.Tenancy;
using Xunit;

namespace Vortex.Tests.Security;

public class ZeroTrustHardeningTests
{
    [Fact]
    public async Task SecurityHeadersMiddleware_AppliesAllModernOwaspHeaders_OnEveryResponse()
    {
        var context = new DefaultHttpContext();
        var middleware = new SecurityHeadersMiddleware(_ => Task.CompletedTask);

        await middleware.InvokeAsync(context);

        var headers = context.Response.Headers;

        headers["X-Content-Type-Options"].ToString().Should().Be("nosniff");
        headers["X-Frame-Options"].ToString().Should().Be("DENY");
        headers["Referrer-Policy"].ToString().Should().Be("strict-origin-when-cross-origin");
        headers["Content-Security-Policy"].ToString().Should().Contain("frame-ancestors 'none'");
        headers["Permissions-Policy"].ToString().Should().Contain("geolocation=()");
        headers["Cross-Origin-Opener-Policy"].ToString().Should().Be("same-origin");
        headers["Cross-Origin-Resource-Policy"].ToString().Should().Be("same-origin");
    }

    [Fact]
    public async Task SecurityHeadersMiddleware_AppliesHsts_WhenRequestIsHttps()
    {
        var context = new DefaultHttpContext();
        context.Request.Scheme = "https";
        var middleware = new SecurityHeadersMiddleware(_ => Task.CompletedTask);

        await middleware.InvokeAsync(context);

        context.Response.Headers["Strict-Transport-Security"].ToString()
            .Should().Be("max-age=31536000; includeSubDomains; preload");
    }

    [Fact]
    public async Task IdempotencyMiddleware_BlocksConcurrentDuplicateProcessing_With409Conflict()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Headers["Idempotency-Key"] = "idemp_test_key_123";
        context.Response.Body = new MemoryStream();

        var cacheMock = new Mock<ICacheService>();
        cacheMock.Setup(c => c.GetAsync<string>(It.Is<string>(k => k.Contains("idemp_test_key_123")), default))
            .ReturnsAsync("PROCESSING");

        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.CompanyId).Returns(1);

        var middleware = new IdempotencyMiddleware(_ => Task.CompletedTask, NullLogger<IdempotencyMiddleware>.Instance);

        await middleware.InvokeAsync(context, cacheMock.Object, userContextMock.Object);

        context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        context.Response.ContentType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task IdempotencyMiddleware_BlocksDuplicateCompletedReplay_With409Conflict()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Headers["Idempotency-Key"] = "idemp_completed_456";
        context.Response.Body = new MemoryStream();

        var cacheMock = new Mock<ICacheService>();
        cacheMock.Setup(c => c.GetAsync<string>(It.Is<string>(k => k.Contains("idemp_completed_456")), default))
            .ReturnsAsync("COMPLETED");

        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.CompanyId).Returns(1);

        var middleware = new IdempotencyMiddleware(_ => Task.CompletedTask, NullLogger<IdempotencyMiddleware>.Instance);

        await middleware.InvokeAsync(context, cacheMock.Object, userContextMock.Object);

        context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
    }

    [Fact]
    public async Task IdempotencyMiddleware_PassesThroughNonMutatingGetRequests_WithoutLocking()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Headers["Idempotency-Key"] = "idemp_get_789";

        var cacheMock = new Mock<ICacheService>();
        var userContextMock = new Mock<ICurrentUserContext>();

        bool nextCalled = false;
        var middleware = new IdempotencyMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        }, NullLogger<IdempotencyMiddleware>.Instance);

        await middleware.InvokeAsync(context, cacheMock.Object, userContextMock.Object);

        nextCalled.Should().BeTrue();
        cacheMock.Verify(c => c.GetAsync<string>(It.IsAny<string>(), default), Times.Never);
    }

    [Fact]
    public async Task IdempotencyMiddleware_AllowsInitialExecution_AndSetsCompletedOnSuccess()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Headers["Idempotency-Key"] = "idemp_fresh_999";

        var cacheMock = new Mock<ICacheService>();
        cacheMock.Setup(c => c.GetAsync<string>(It.IsAny<string>(), default)).ReturnsAsync((string?)null);

        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.CompanyId).Returns(1);

        bool nextExecuted = false;
        var middleware = new IdempotencyMiddleware(ctx =>
        {
            nextExecuted = true;
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        }, NullLogger<IdempotencyMiddleware>.Instance);

        await middleware.InvokeAsync(context, cacheMock.Object, userContextMock.Object);

        nextExecuted.Should().BeTrue();

        // Verify key was set to PROCESSING then COMPLETED
        cacheMock.Verify(c => c.SetAsync(
            It.Is<string>(k => k.Contains("idemp_fresh_999")),
            "PROCESSING",
            It.IsAny<TimeSpan?>(),
            default), Times.Once);

        cacheMock.Verify(c => c.SetAsync(
            It.Is<string>(k => k.Contains("idemp_fresh_999")),
            "COMPLETED",
            It.IsAny<TimeSpan?>(),
            default), Times.Once);
    }
}
