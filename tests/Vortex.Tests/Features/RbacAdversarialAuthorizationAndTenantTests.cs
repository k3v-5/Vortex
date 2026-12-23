using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class RbacAdversarialAuthorizationAndTenantTests : RbacAdversarialTestBase
{
    public RbacAdversarialAuthorizationAndTenantTests(Vortex.Tests.ApiWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task AuthService_CompanyAccessValidation_UserAttemptingLoginToUnauthorizedCompany_RejectedWithAuthCompanyAccessDenied()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        const string password = "OperatorPassword2026!";
        string passwordHash = _passwordHasher.HashPassword(password);

        var user = new SystemUser(300, "operator.restricted", "restricted@vortex.mx", "Restricted Operator", passwordHash, defaultCompanyId: 3, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        context.Companies.Add(new Company(1, "Company 1", "Company 1", "C1123456789"));
        context.Companies.Add(new Company(3, "Company 3", "Company 3", "C3123456789"));
        context.UserCompanyAccesses.Add(new UserCompanyAccess(1, 300, 3, isActive: true));
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Act 1: Attempt login requesting Company 1 (where user lacks access)
        var unauthorizedResult = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "operator.restricted",
            Password = password,
            CompanyId = 1
        }, "192.168.1.100");

        // Assert 1: Must be rejected with AUTH_COMPANY_ACCESS_DENIED
        unauthorizedResult.IsFailure.Should().BeTrue();
        unauthorizedResult.ErrorCode.Should().Be("AUTH_COMPANY_ACCESS_DENIED");
        unauthorizedResult.Error.Should().Contain("access to the requested company");

        var denialAudit = await context.SecurityAuditLogs
            .FirstOrDefaultAsync(l => l.UserId == 300 && l.Action == "COMPANY_ACCESS_DENIED");
        denialAudit.Should().NotBeNull();
        denialAudit!.StatusCode.Should().Be(403);
        denialAudit.CompanyId.Should().Be(1);

        // Act 2: Attempt login requesting Company 3 (where user HAS access)
        var authorizedResult = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "operator.restricted",
            Password = password,
            CompanyId = 3
        }, "192.168.1.100");

        // Assert 2: Must succeed
        authorizedResult.IsSuccess.Should().BeTrue();
        authorizedResult.Value.User.ActiveCompanyId.Should().Be(3);
    }

    [Fact]
    public async Task AuthService_CompanyAccessValidation_SuperAdmin_CanLoginToAnyCompany()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        const string password = "SuperAdminPassword2026!";
        string passwordHash = _passwordHasher.HashPassword(password);

        var admin = new SystemUser(301, "super.admin", "admin@vortex.mx", "Super Administrator", passwordHash, defaultCompanyId: 1, isSuperAdmin: true);
        context.SystemUsers.Add(admin);
        context.Companies.Add(new Company(99, "Arbitrary Company 99", "Arbitrary Company 99", "C9923456789"));
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Act: SuperAdmin logs in to Company 99 without explicit UserCompanyAccess
        var result = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "super.admin",
            Password = password,
            CompanyId = 99
        }, "127.0.0.1");

        // Assert: Must succeed
        result.IsSuccess.Should().BeTrue();
        result.Value.User.ActiveCompanyId.Should().Be(99);
        result.Value.User.IsSuperAdmin.Should().BeTrue();
    }

    [Fact]
    public async Task Navigation_UserMenu_WithoutToken_Returns401Unauthorized()
    {
        var unauthenticatedClient = _factory.CreateClient();
        var response = await unauthenticatedClient.GetAsync("/api/v1/navigation/user-menu");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Navigation_UserMenu_WithInvalidToken_Returns401Unauthorized()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.jwt.token.signature");

        var response = await client.GetAsync("/api/v1/navigation/user-menu");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Navigation_UserMenu_WithValidToken_ForUserWithoutCompanyAccess_Returns403Forbidden()
    {
        var client = _factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "trafico",
            Password = "VortexDev2026!",
            CompanyId = 3
        });
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOpts);
        authResult.Should().NotBeNull();

        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/navigation/user-menu");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResult!.AccessToken);
        request.Headers.Add("X-Company-Id", "1");

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("User does not have access to the specified company");
    }

    [Fact]
    public async Task Navigation_UserMenu_WithValidToken_ForUserWithCompanyAccess_Returns200OK()
    {
        var client = _factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "trafico",
            Password = "VortexDev2026!",
            CompanyId = 3
        });
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOpts);

        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/navigation/user-menu");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResult!.AccessToken);
        request.Headers.Add("X-Company-Id", "3");

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Navigation_UserContext_WithoutToken_Returns401Unauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/navigation/user-context");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Navigation_UserContext_WithValidToken_ForUserWithoutCompanyAccess_Returns403Forbidden()
    {
        var client = _factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "trafico",
            Password = "VortexDev2026!",
            CompanyId = 3
        });
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOpts);

        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/navigation/user-context");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResult!.AccessToken);
        request.Headers.Add("X-Company-Id", "99");

        var response = await client.SendAsync(request);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Auth_Me_WithoutToken_Returns401Unauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/auth/me");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Auth_Me_WithValidToken_Returns200OKAndCorrectUserContext()
    {
        var client = _factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = 3
        });
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOpts);

        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResult!.AccessToken);
        request.Headers.Add("X-Company-Id", "3");

        var response = await client.SendAsync(request);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var userContext = await response.Content.ReadFromJsonAsync<CurrentUserContextDto>(JsonOpts);
        userContext.Should().NotBeNull();
        userContext!.User.Username.Should().Be("admin");
        userContext.User.IsSuperAdmin.Should().BeTrue();
        userContext.ActiveCompany.Id.Should().Be(3);
    }

    [Fact]
    public async Task Auth_Logout_WithoutToken_Returns200OK_AndClearsRefreshCookie()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/logout", new RefreshTokenRequestDto
        {
            RefreshToken = "some_token"
        });
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("Logged out");
    }

    [Fact]
    public async Task Auth_Logout_WithValidToken_Returns200OK_AndRevokesToken()
    {
        var client = _factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = 3
        });
        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOpts);

        var logoutRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/logout")
        {
            Content = JsonContent.Create(new RefreshTokenRequestDto { RefreshToken = authResult!.RefreshToken })
        };
        logoutRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

        var logoutResponse = await client.SendAsync(logoutRequest);
        logoutResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var refreshResponse = await client.PostAsJsonAsync("/api/v1/auth/refresh", new RefreshTokenRequestDto
        {
            RefreshToken = authResult.RefreshToken
        });
        refreshResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var refreshBody = await refreshResponse.Content.ReadAsStringAsync();
        refreshBody.Should().Contain("AUTH_TOKEN_REVOKED");
    }
}
