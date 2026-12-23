using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Api.Options;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Infrastructure;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;

namespace Vortex.Tests.PreQaHardening;

public class QaStartupAndAuthStrategyTests
{
    private const string TestSigningKey = "VortexPreQaHardeningTestJwtKey_Minimum512BitsLengthForHmacSha256Validation2026!";

    [Theory]
    [InlineData("HttpOnlyCookie", "cookie", true, false)]
    [InlineData("Cookie", "cookie", true, false)]
    [InlineData("Dual", "dual", true, true)]
    [InlineData("Body", "body", false, true)]
    [InlineData("", "body", false, true)]
    public void AuthCookieOptions_NormalizesStrategy_AndCookieUsageFlags(
        string rawStrategy, string expectedNormalized, bool expectedCookie, bool expectedBody)
    {
        var opts = new AuthCookieOptions { RefreshTokenStrategy = rawStrategy };
        opts.GetNormalizedStrategy().Should().Be(expectedNormalized);
        opts.UsesCookie().Should().Be(expectedCookie);
        opts.UsesBody().Should().Be(expectedBody);
    }

    [Fact]
    public void AuthCookieOptions_ResolvesSameSiteAndSecure_PerConfiguration()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = "http";

        var httpsContext = new DefaultHttpContext();
        httpsContext.Request.Scheme = "https";

        var autoOpts = new AuthCookieOptions { CookieSecure = "Auto", CookieSameSite = "Strict" };
        autoOpts.ResolveSameSite().Should().Be(SameSiteMode.Strict);
        autoOpts.ResolveSecure(httpContext).Should().BeFalse();
        autoOpts.ResolveSecure(httpsContext).Should().BeTrue();

        var alwaysOpts = new AuthCookieOptions { CookieSecure = "Always", CookieSameSite = "None" };
        alwaysOpts.ResolveSameSite().Should().Be(SameSiteMode.None);
        alwaysOpts.ResolveSecure(httpContext).Should().BeTrue();

        var neverOpts = new AuthCookieOptions { CookieSecure = "Never", CookieSameSite = "Lax" };
        neverOpts.ResolveSameSite().Should().Be(SameSiteMode.Lax);
        neverOpts.ResolveSecure(httpsContext).Should().BeFalse();
    }

    [Fact]
    public void Infrastructure_InQaEnvironment_FailsFastWithoutDatabasePassword_AndSucceedsWithExplicitPassword()
    {
        string? prevPgPwd = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
        try
        {
            Environment.SetEnvironmentVariable("POSTGRES_PASSWORD", null);

            var missingPwdConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["environment"] = "QA",
                    ["Security:RequireExplicitSecrets"] = "true",
                    ["Database:Provider"] = "PostgreSQL",
                    ["Database:UseInMemoryDatabase"] = "false",
                    ["Database:AllowEmptyPassword"] = "false",
                    ["Database:ConnectionString"] = "Host=localhost;Port=5432;Database=vortex_qa;Username=vortex_user;Password=;"
                })
                .Build();

            Action actMissing = () => new ServiceCollection().AddInfrastructureServices(missingPwdConfig);
            actMissing.Should().Throw<InvalidOperationException>()
                .WithMessage("*Database password is required*");

            var validPwdConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["environment"] = "QA",
                    ["Security:RequireExplicitSecrets"] = "true",
                    ["Database:Provider"] = "PostgreSQL",
                    ["Database:UseInMemoryDatabase"] = "false",
                    ["Database:AllowEmptyPassword"] = "false",
                    ["Database:ConnectionString"] = "Host=localhost;Port=5432;Database=vortex_qa;Username=vortex_user;Password=;",
                    ["Database:Password"] = "QaExplicitTestValue_2026"
                })
                .Build();

            Action actValid = () => new ServiceCollection().AddInfrastructureServices(validPwdConfig);
            actValid.Should().NotThrow();
        }
        finally
        {
            Environment.SetEnvironmentVariable("POSTGRES_PASSWORD", prevPgPwd);
        }
    }

    [Fact]
    public async Task ApiStartup_InQaEnvironment_FailsFastWhenJwtSigningKeyOrCorsMissing()
    {
        var missingJwt = await RunApiStartupProbeAsync(new Dictionary<string, string?>
        {
            ["ASPNETCORE_ENVIRONMENT"] = "QA",
            ["Jwt__SigningKey"] = "",
            ["JWT_SIGNING_KEY"] = "",
            ["Jwt:SigningKey"] = "",
            ["Seed__DefaultPassword"] = "QaSeedProbe2026!",
            ["SEED_DEFAULT_PASSWORD"] = "QaSeedProbe2026!",
            ["Database__UseInMemoryDatabase"] = "true",
            ["Database__Provider"] = "InMemory"
        });
        missingJwt.ExitCode.Should().NotBe(0);
        missingJwt.Output.Should().Contain("Jwt:SigningKey");

        var wildcardCors = await RunApiStartupProbeAsync(new Dictionary<string, string?>
        {
            ["ASPNETCORE_ENVIRONMENT"] = "QA",
            ["Jwt__SigningKey"] = TestSigningKey,
            ["JWT_SIGNING_KEY"] = TestSigningKey,
            ["Seed__DefaultPassword"] = "QaSeedProbe2026!",
            ["SEED_DEFAULT_PASSWORD"] = "QaSeedProbe2026!",
            ["Cors__AllowedOrigins__0"] = "*",
            ["Database__UseInMemoryDatabase"] = "true",
            ["Database__Provider"] = "InMemory"
        });
        wildcardCors.ExitCode.Should().NotBe(0);
        wildcardCors.Output.Should().Contain("Cors:AllowedOrigins");
    }

    [Fact]
    public async Task ApiStartup_WithValidQaConfiguration_BootsAndServesHealthCheck()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("QA");
            builder.UseSetting("Jwt:SigningKey", TestSigningKey);
            builder.UseSetting("Seed:DefaultPassword", "QaValidSeed2026!");
            builder.UseSetting("Database:UseInMemoryDatabase", "true");
            builder.UseSetting("Database:Provider", "InMemory");
            builder.UseSetting("Database:InMemoryDatabaseName", $"QaStartupProbe_{Guid.NewGuid():N}");
            builder.UseSetting("Cache:Provider", "InMemory");
            builder.UseSetting("Messaging:Transport", "InMemory");
            builder.UseSetting("ObjectStorage:Provider", "InMemory");
            builder.UseSetting("Email:Provider", "InMemory");
        });

        using var client = factory.CreateClient();
        var response = await client.GetAsync("/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        doc!.RootElement.GetProperty("status").GetString().Should().Be("Healthy");
        doc.RootElement.GetProperty("environment").GetString().Should().Be("QA");
    }

    [Theory]
    [InlineData("Dual", "dual", true)]
    [InlineData("HttpOnlyCookie", "cookie", false)]
    public async Task AuthEndpoints_DualAndCookieStrategies_SupportLoginRefreshWithEmptyBodyCompanyPreservationAndAnonymousLogout(
        string strategy, string expectedStrategy, bool expectBodyRefreshToken)
    {
        const int primaryCompany = 1;
        const int secondaryCompany = 2;
        const int tertiaryCompany = 3;
        string testPassword = "QaAuthStrategyUser2026!";
        string username = $"qa.strategy.{strategy.ToLowerInvariant()}";

        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Database:InMemoryDatabaseName", $"QaAuthStrategy_{strategy}_{Guid.NewGuid():N}");
            builder.ConfigureServices(services =>
            {
                services.PostConfigure<AuthCookieOptions>(opts =>
                {
                    opts.RefreshTokenStrategy = strategy;
                    opts.CookieSecure = "Never";
                    opts.CookieSameSite = "Lax";
                    opts.RefreshCookieName = "vtx_refresh_token";
                    opts.CookiePath = "/api/v1/auth";
                });
            });
        });

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            await db.Database.EnsureCreatedAsync();

            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == primaryCompany))
                db.Companies.Add(new Company(primaryCompany, "CMP01", "Company One", "XAXX010101000", "c1@vortex.local"));
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == secondaryCompany))
                db.Companies.Add(new Company(secondaryCompany, "CMP02", "Company Two", "XAXX010101000", "c2@vortex.local"));
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == tertiaryCompany))
                db.Companies.Add(new Company(tertiaryCompany, "CMP03", "Company Three", "XAXX010101000", "c3@vortex.local"));

            var existingUser = await db.SystemUsers.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Username == username);
            int userId;
            if (existingUser == null)
            {
                var user = new SystemUser(0, username, $"{username}@vortex.local", "QA Strategy User", hasher.HashPassword(testPassword), primaryCompany, isSuperAdmin: false);
                db.SystemUsers.Add(user);
                await db.SaveChangesAsync();
                userId = user.Id;
            }
            else
            {
                userId = existingUser.Id;
            }

            foreach (int cid in new[] { primaryCompany, secondaryCompany, tertiaryCompany })
            {
                if (!await db.UserCompanyAccesses.IgnoreQueryFilters().AnyAsync(uca => uca.UserId == userId && uca.CompanyId == cid))
                    db.UserCompanyAccesses.Add(new UserCompanyAccess(0, userId, cid, isActive: true));
            }
            await db.SaveChangesAsync();
        }

        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

        var loginResp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = username,
            Password = testPassword,
            CompanyId = primaryCompany
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var setCookies = loginResp.Headers.TryGetValues("Set-Cookie", out var rawCookies)
            ? rawCookies.ToList()
            : new List<string>();
        string refreshSetCookie = setCookies.Should().ContainSingle(c => c.StartsWith("vtx_refresh_token=", StringComparison.Ordinal)).Which;
        refreshSetCookie.Should().ContainEquivalentOf("httponly");
        string cookieValue = ExtractCookiePair(refreshSetCookie, "vtx_refresh_token");
        cookieValue.Should().NotBeNullOrWhiteSpace();

        var loginDto = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>();
        loginDto.Should().NotBeNull();
        loginDto!.RefreshStrategy.Should().Be(expectedStrategy);
        if (expectBodyRefreshToken)
            loginDto.RefreshToken.Should().NotBeNullOrWhiteSpace();
        else
            loginDto.RefreshToken.Should().BeEmpty();

        // Refresh using cookie + empty JSON body {} across Company 2 and Company 3 via X-Company-Id
        string currentCookie = cookieValue;
        foreach (int targetCompany in new[] { secondaryCompany, tertiaryCompany, primaryCompany })
        {
            using var refreshReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
            refreshReq.Headers.Add("Cookie", $"vtx_refresh_token={currentCookie}");
            refreshReq.Headers.Add("X-Company-Id", targetCompany.ToString());
            refreshReq.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");

            var refreshResp = await client.SendAsync(refreshReq);
            refreshResp.StatusCode.Should().Be(HttpStatusCode.OK);

            var rotatedDto = await refreshResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>();
            rotatedDto.Should().NotBeNull();
            rotatedDto!.User.ActiveCompanyId.Should().Be(targetCompany);
            rotatedDto.AccessToken.Should().NotBeNullOrWhiteSpace();

            var rotatedCookies = refreshResp.Headers.GetValues("Set-Cookie").ToList();
            string nextCookie = ExtractCookiePair(rotatedCookies.Single(c => c.StartsWith("vtx_refresh_token=", StringComparison.Ordinal)), "vtx_refresh_token");
            nextCookie.Should().NotBe(currentCookie);
            currentCookie = nextCookie;
        }

        // Logout WITHOUT Authorization header, passing cookie + empty JSON body {}
        using var logoutReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/logout");
        logoutReq.Headers.Add("Cookie", $"vtx_refresh_token={currentCookie}");
        logoutReq.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");

        var logoutResp = await client.SendAsync(logoutReq);
        logoutResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var logoutCookies = logoutResp.Headers.GetValues("Set-Cookie").ToList();
        logoutCookies.Should().Contain(c => c.StartsWith("vtx_refresh_token=;", StringComparison.Ordinal) || c.Contains("expires=Thu, 01 Jan 1970", StringComparison.OrdinalIgnoreCase));

        // Verify token was revoked server-side (replaying it yields 403 AUTH_TOKEN_REVOKED)
        using var replayReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        replayReq.Headers.Add("Cookie", $"vtx_refresh_token={currentCookie}");
        replayReq.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        var replayResp = await client.SendAsync(replayReq);
        replayResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static string ExtractCookiePair(string setCookieHeader, string name)
    {
        string prefix = name + "=";
        int start = setCookieHeader.IndexOf(prefix, StringComparison.Ordinal);
        if (start < 0) return string.Empty;
        start += prefix.Length;
        int end = setCookieHeader.IndexOf(';', start);
        return end < 0 ? setCookieHeader[start..] : setCookieHeader[start..end];
    }

    private static async Task<(int ExitCode, string Output)> RunApiStartupProbeAsync(Dictionary<string, string?> envOverrides)
    {
        string apiDll = Path.Combine(AppContext.BaseDirectory, "Vortex.Api.dll");
        File.Exists(apiDll).Should().BeTrue($"Vortex.Api.dll must exist at {apiDll}");

        string emptyWorkDir = Path.Combine(Path.GetTempPath(), "vtx_probe_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(emptyWorkDir);
        try
        {
            var psi = new ProcessStartInfo("dotnet", $"exec \"{apiDll}\" --urls http://127.0.0.1:0")
            {
                WorkingDirectory = emptyWorkDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            foreach (var kv in envOverrides)
            {
                if (kv.Value == null) psi.Environment.Remove(kv.Key);
                else psi.Environment[kv.Key] = kv.Value;
            }

            using var proc = Process.Start(psi)!;
            var stdoutTask = proc.StandardOutput.ReadToEndAsync();
            var stderrTask = proc.StandardError.ReadToEndAsync();

            using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(15));
            await proc.WaitForExitAsync(cts.Token);
            string combined = (await stdoutTask) + "\n" + (await stderrTask);
            return (proc.ExitCode, combined);
        }
        finally
        {
            if (Directory.Exists(emptyWorkDir))
            {
                try { Directory.Delete(emptyWorkDir, recursive: true); }
                catch (IOException ex) { System.Diagnostics.Trace.TraceWarning(ex.Message); }
            }
        }
    }
}
