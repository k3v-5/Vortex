using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Vortex.Api.Middlewares;
using Vortex.Application.Common.Caching;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Authorization;
using Vortex.Infrastructure.Caching;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Authorization;

public class PermissionEnforcementMiddlewareTests
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly Mock<ILogger<PermissionEnforcementMiddleware>> _loggerMock = new();
    private readonly Mock<IWebHostEnvironment> _envMock = new();
    private readonly ICacheService _cache = new HybridCacheService(
        new MemoryCache(new MemoryCacheOptions()),
        new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions())),
        NullLogger<HybridCacheService>.Instance);

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"MiddlewareTestDb_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private static void SeedRouteMaps(VortexDbContext context)
    {
        context.ApiRoutePermissionMaps.AddRange(
            new ApiRoutePermissionMap(1, "/api/v1/assignment-orders", 111, httpMethod: null, requiredPermission: null, isActive: true),
            new ApiRoutePermissionMap(2, "/api/v1/work-orders", 211, httpMethod: null, requiredPermission: null, isActive: true)
        );
        context.SaveChanges();
    }

    [Fact]
    public async Task AllowAnonymous_ExplicitRoute_BypassesAuthenticationAndAuthorization()
    {
        using var context = CreateInMemoryDbContext();
        _envMock.Setup(e => e.EnvironmentName).Returns("Production");

        bool nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = true;
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        };

        var middleware = new PermissionEnforcementMiddleware(next, _loggerMock.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/health";
        httpContext.Request.Method = "GET";

        var permServiceMock = new Mock<IPermissionService>();
        var auditLoggerMock = new Mock<ISecurityAuditLogger>();
        var userContextMock = new Mock<ICurrentUserContext>();

        // Act
        await middleware.InvokeAsync(httpContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);

        // Assert
        nextCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status200OK);
    }

    [Fact]
    public async Task UnauthenticatedRequest_Returns401Unauthorized_WithAuthProblemDetails()
    {
        using var context = CreateInMemoryDbContext();
        _envMock.Setup(e => e.EnvironmentName).Returns("Development");

        bool nextCalled = false;
        RequestDelegate next = ctx => { nextCalled = true; return Task.CompletedTask; };
        var middleware = new PermissionEnforcementMiddleware(next, _loggerMock.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/assignment-orders";
        httpContext.Request.Method = "GET";
        var responseBody = new MemoryStream();
        httpContext.Response.Body = responseBody;

        var permServiceMock = new Mock<IPermissionService>();
        var auditLoggerMock = new Mock<ISecurityAuditLogger>();
        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.IsAuthenticated).Returns(false);

        // Act
        await middleware.InvokeAsync(httpContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);

        // Assert
        nextCalled.Should().BeFalse();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);

        responseBody.Seek(0, SeekOrigin.Begin);
        var json = await JsonDocument.ParseAsync(responseBody);
        json.RootElement.GetProperty("code").GetString().Should().Be("AUTH-401");
        json.RootElement.GetProperty("status").GetInt32().Should().Be(401);

        auditLoggerMock.Verify(a => a.LogAsync(It.Is<SecurityAuditLogEntry>(e => e.StatusCode == 401 && e.Action == "UNAUTHORIZED_ACCESS"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UnauthorizedCompany_Returns403Forbidden_WithAuthProblemDetails()
    {
        using var context = CreateInMemoryDbContext();
        SeedRouteMaps(context);
        _envMock.Setup(e => e.EnvironmentName).Returns("Development");

        bool nextCalled = false;
        RequestDelegate next = ctx => { nextCalled = true; return Task.CompletedTask; };
        var middleware = new PermissionEnforcementMiddleware(next, _loggerMock.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/assignment-orders";
        httpContext.Request.Method = "GET";
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "10"),
            new Claim(ClaimTypes.Name, "unauthorized.user")
        }, "TestAuth"));

        var responseBody = new MemoryStream();
        httpContext.Response.Body = responseBody;

        var permServiceMock = new Mock<IPermissionService>();
        var auditLoggerMock = new Mock<ISecurityAuditLogger>();
        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.UserId).Returns(10);
        userContextMock.Setup(u => u.Username).Returns("unauthorized.user");
        userContextMock.Setup(u => u.CompanyId).Returns(99);
        userContextMock.Setup(u => u.IsSuperAdmin).Returns(false);
        userContextMock.Setup(u => u.HasCompanyAccessAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        // Act
        await middleware.InvokeAsync(httpContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);

        // Assert
        nextCalled.Should().BeFalse();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);

        responseBody.Seek(0, SeekOrigin.Begin);
        var json = await JsonDocument.ParseAsync(responseBody);
        json.RootElement.GetProperty("code").GetString().Should().Be("AUTH-403");

        auditLoggerMock.Verify(a => a.LogAsync(It.Is<SecurityAuditLogEntry>(e => e.StatusCode == 403 && e.Action == "COMPANY_ACCESS_DENIED"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UnmappedRoute_Returns403Forbidden_DenyByDefault()
    {
        using var context = CreateInMemoryDbContext();
        SeedRouteMaps(context);
        _envMock.Setup(e => e.EnvironmentName).Returns("Development");

        bool nextCalled = false;
        RequestDelegate next = ctx => { nextCalled = true; return Task.CompletedTask; };
        var middleware = new PermissionEnforcementMiddleware(next, _loggerMock.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/non-existent-module/secret";
        httpContext.Request.Method = "GET";
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "10"),
            new Claim(ClaimTypes.Name, "authenticated.user")
        }, "TestAuth"));

        var responseBody = new MemoryStream();
        httpContext.Response.Body = responseBody;

        var permServiceMock = new Mock<IPermissionService>();
        var auditLoggerMock = new Mock<ISecurityAuditLogger>();
        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.UserId).Returns(10);
        userContextMock.Setup(u => u.CompanyId).Returns(1);
        userContextMock.Setup(u => u.IsSuperAdmin).Returns(false);
        userContextMock.Setup(u => u.HasCompanyAccessAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        await middleware.InvokeAsync(httpContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);

        // Assert
        nextCalled.Should().BeFalse();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);

        responseBody.Seek(0, SeekOrigin.Begin);
        var json = await JsonDocument.ParseAsync(responseBody);
        json.RootElement.GetProperty("code").GetString().Should().Be("AUTH-403");

        auditLoggerMock.Verify(a => a.LogAsync(It.Is<SecurityAuditLogEntry>(e => e.StatusCode == 403 && e.Action == "DENIED_UNMAPPED_ROUTE"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RequestVerbWithoutPermission_Returns403Forbidden()
    {
        using var context = CreateInMemoryDbContext();
        SeedRouteMaps(context);
        _envMock.Setup(e => e.EnvironmentName).Returns("Development");

        bool nextCalled = false;
        RequestDelegate next = ctx => { nextCalled = true; return Task.CompletedTask; };
        var middleware = new PermissionEnforcementMiddleware(next, _loggerMock.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/assignment-orders/100";
        httpContext.Request.Method = "DELETE"; // Inferred permission: Delete
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "10"),
            new Claim(ClaimTypes.Name, "reader.user")
        }, "TestAuth"));

        var responseBody = new MemoryStream();
        httpContext.Response.Body = responseBody;

        var permServiceMock = new Mock<IPermissionService>();
        // Deny Delete permission
        permServiceMock.Setup(p => p.HasNodePermissionAsync(10, 1, 111, Permissions.Delete, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Vortex.Common.Results.Result<bool>.Success(false));

        var auditLoggerMock = new Mock<ISecurityAuditLogger>();
        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.UserId).Returns(10);
        userContextMock.Setup(u => u.Username).Returns("reader.user");
        userContextMock.Setup(u => u.CompanyId).Returns(1);
        userContextMock.Setup(u => u.IsSuperAdmin).Returns(false);
        userContextMock.Setup(u => u.HasCompanyAccessAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        await middleware.InvokeAsync(httpContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);

        // Assert
        nextCalled.Should().BeFalse();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);

        auditLoggerMock.Verify(a => a.LogAsync(It.Is<SecurityAuditLogEntry>(e => e.StatusCode == 403 && e.Action == "DENIED_DELETE"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AuthorizedRequest_CallsNext_AndAuditsMutatingWriteAction()
    {
        using var context = CreateInMemoryDbContext();
        SeedRouteMaps(context);
        _envMock.Setup(e => e.EnvironmentName).Returns("Development");

        bool nextCalled = false;
        RequestDelegate next = ctx =>
        {
            nextCalled = true;
            ctx.Response.StatusCode = StatusCodes.Status201Created;
            return Task.CompletedTask;
        };
        var middleware = new PermissionEnforcementMiddleware(next, _loggerMock.Object);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/v1/assignment-orders";
        httpContext.Request.Method = "POST"; // Inferred permission: Create
        httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "10"),
            new Claim(ClaimTypes.Name, "writer.user")
        }, "TestAuth"));

        var permServiceMock = new Mock<IPermissionService>();
        // Grant Create permission
        permServiceMock.Setup(p => p.HasNodePermissionAsync(10, 1, 111, Permissions.Create, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Vortex.Common.Results.Result<bool>.Success(true));

        var auditLoggerMock = new Mock<ISecurityAuditLogger>();
        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.UserId).Returns(10);
        userContextMock.Setup(u => u.Username).Returns("writer.user");
        userContextMock.Setup(u => u.CompanyId).Returns(1);
        userContextMock.Setup(u => u.IsSuperAdmin).Returns(false);
        userContextMock.Setup(u => u.HasCompanyAccessAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        await middleware.InvokeAsync(httpContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);

        // Assert
        nextCalled.Should().BeTrue();
        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status201Created);

        // Mutating action POST should trigger audit record
        auditLoggerMock.Verify(a => a.LogAsync(It.Is<SecurityAuditLogEntry>(e =>
            e.UserId == 10 &&
            e.Action == "POST_CREATE" &&
            e.StatusCode == StatusCodes.Status201Created), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExplicitPathActions_InferExportAndExecutePermissionsCorrectly()
    {
        using var context = CreateInMemoryDbContext();
        SeedRouteMaps(context);
        _envMock.Setup(e => e.EnvironmentName).Returns("Development");

        RequestDelegate next = ctx => Task.CompletedTask;
        var middleware = new PermissionEnforcementMiddleware(next, _loggerMock.Object);

        var permServiceMock = new Mock<IPermissionService>();
        permServiceMock.Setup(p => p.HasNodePermissionAsync(10, 1, 111, Permissions.Export, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Vortex.Common.Results.Result<bool>.Success(true));
        permServiceMock.Setup(p => p.HasNodePermissionAsync(10, 1, 111, Permissions.Execute, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Vortex.Common.Results.Result<bool>.Success(true));

        var auditLoggerMock = new Mock<ISecurityAuditLogger>();
        var userContextMock = new Mock<ICurrentUserContext>();
        userContextMock.Setup(u => u.UserId).Returns(10);
        userContextMock.Setup(u => u.CompanyId).Returns(1);
        userContextMock.Setup(u => u.IsSuperAdmin).Returns(false);
        userContextMock.Setup(u => u.HasCompanyAccessAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act 1: GET /api/v1/assignment-orders/export should require Export, NOT View!
        var exportContext = new DefaultHttpContext();
        exportContext.Request.Path = "/api/v1/assignment-orders/export";
        exportContext.Request.Method = "GET";
        exportContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "10") }, "TestAuth"));

        await middleware.InvokeAsync(exportContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);
        permServiceMock.Verify(p => p.HasNodePermissionAsync(10, 1, 111, Permissions.Export, It.IsAny<CancellationToken>()), Times.Once);

        // Act 2: POST /api/v1/assignment-orders/approve should require Execute, NOT Create!
        var approveContext = new DefaultHttpContext();
        approveContext.Request.Path = "/api/v1/assignment-orders/100/approve";
        approveContext.Request.Method = "POST";
        approveContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "10") }, "TestAuth"));

        await middleware.InvokeAsync(approveContext, permServiceMock.Object, auditLoggerMock.Object, userContextMock.Object, context, _cache, _envMock.Object);
        permServiceMock.Verify(p => p.HasNodePermissionAsync(10, 1, 111, Permissions.Execute, It.IsAny<CancellationToken>()), Times.Once);
    }
}
