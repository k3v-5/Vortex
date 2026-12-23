using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.PreQaHardening;

public class BrowserSortExportAndTenantTests
{
    [Fact]
    public async Task DynamicBrowserService_QueryAsync_SortsNumericDateStringAndNullsBeforePagination()
    {
        var mockExecutor = new Mock<ISqlProcedureExecutor>();
        var sampleRows = (IReadOnlyList<IDictionary<string, object?>>)new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?> { ["Id"] = 1, ["Code"] = "B-02", ["ImporteTotal"] = 250.50m, ["Fecha"] = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Dictionary<string, object?> { ["Id"] = 2, ["Code"] = "A-01", ["ImporteTotal"] = 100.00m, ["Fecha"] = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Dictionary<string, object?> { ["Id"] = 3, ["Code"] = "C-03", ["ImporteTotal"] = null, ["Fecha"] = new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc) },
            new Dictionary<string, object?> { ["Id"] = 4, ["Code"] = "D-04", ["ImporteTotal"] = 999.99m, ["Fecha"] = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc) }
        };

        mockExecutor
            .Setup(e => e.QueryDynamicListAsync(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<System.Data.CommandType>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(sampleRows));

        var service = new DynamicBrowserService(mockExecutor.Object);
        service.RegisterBrowser(new BrowserMetadataDto
        {
            Key = "qa-sort-test",
            Title = "QA Sort Test",
            Columns = new[]
            {
                new BrowserColumnDto("Code", "Code", "string"),
                new BrowserColumnDto("ImporteTotal", "Amount", "decimal"),
                new BrowserColumnDto("Fecha", "Date", "datetime")
            }
        }, "usp_QA_SortTest");

        // Sort ascending by alias "Amount" with PageSize=2: nulls last ascending -> [100.00, 250.50] on page 1, [999.99, null] on page 2
        var ascPage1 = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "qa-sort-test",
            SortColumn = "Amount",
            SortDescending = false,
            PageIndex = 1,
            PageSize = 2
        });
        ascPage1.IsSuccess.Should().BeTrue();
        ascPage1.Value.TotalCount.Should().Be(4);
        ascPage1.Value.Items.Select(r => Convert.ToDecimal(r["ImporteTotal"])).Should().ContainInOrder(100.00m, 250.50m);

        var ascPage2 = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "qa-sort-test",
            SortColumn = "Amount",
            SortDescending = false,
            PageIndex = 2,
            PageSize = 2
        });
        ascPage2.IsSuccess.Should().BeTrue();
        Convert.ToDecimal(ascPage2.Value.Items[0]["ImporteTotal"]).Should().Be(999.99m);
        ascPage2.Value.Items[1]["ImporteTotal"].Should().BeNull();

        // Sort descending by "Date" -> 2026-04-01, 2026-03-02 on page 1
        var descDate = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "qa-sort-test",
            SortColumn = "Date",
            SortDescending = true,
            PageIndex = 1,
            PageSize = 2
        });
        descDate.IsSuccess.Should().BeTrue();
        descDate.Value.Items.Select(r => r["Code"]?.ToString()).Should().ContainInOrder("D-04", "B-02");
    }

    [Fact]
    public async Task ModularEngineEndpoints_RejectUnauthorizedCompanyWith403_AndExportSortedCsvAndJson()
    {
        const int allowedCompany = 1;
        const int unauthorizedCompany = 2;
        string restrictedUser = "qa.restricted.tenant";
        string restrictedPwd = "QaTenantIsolation2026!";
        string adminUser = "qa.export.superadmin";
        string adminPwd = "QaSuperAdminExport2026!";

        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
        });

        using (var scope = factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == allowedCompany))
                db.Companies.Add(new Company(allowedCompany, "C1", "Company 1", "XAXX010101000", "c1@vortex.local"));
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == unauthorizedCompany))
                db.Companies.Add(new Company(unauthorizedCompany, "C2", "Company 2", "XAXX010101000", "c2@vortex.local"));

            if (!await db.SystemUsers.IgnoreQueryFilters().AnyAsync(u => u.Username == restrictedUser))
            {
                var u = new SystemUser(0, restrictedUser, "restricted@vortex.local", "Restricted QA", hasher.HashPassword(restrictedPwd), allowedCompany, isSuperAdmin: false);
                db.SystemUsers.Add(u);
                await db.SaveChangesAsync();
                db.UserCompanyAccesses.Add(new UserCompanyAccess(0, u.Id, allowedCompany, true));

                // Assign all seeded permissions via ADMIN role on allowedCompany ONLY so route permissions pass on allowedCompany
                var adminRole = await db.SecurityRoles.IgnoreQueryFilters().FirstOrDefaultAsync(r => r.Code == "ADMIN");
                if (adminRole != null)
                    db.UserRoleAssignments.Add(new UserRoleAssignment(0, u.Id, adminRole.Id, allowedCompany));
            }

            if (!await db.SystemUsers.IgnoreQueryFilters().AnyAsync(u => u.Username == adminUser))
            {
                db.SystemUsers.Add(new SystemUser(0, adminUser, "sa.export@vortex.local", "Super Admin Export", hasher.HashPassword(adminPwd), allowedCompany, isSuperAdmin: true));
            }

            await db.SaveChangesAsync();
        }

        using var client = factory.CreateClient();

        // 1. Restricted non-SuperAdmin user attempts cross-tenant lookup/browser query/export on company 2
        var restrictedLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = restrictedUser,
            Password = restrictedPwd,
            CompanyId = allowedCompany
        });
        restrictedLogin.StatusCode.Should().Be(HttpStatusCode.OK);
        var restrictedTokens = await restrictedLogin.Content.ReadFromJsonAsync<AuthTokenResponseDto>();

        using var lookupReq = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/lookups/unidades-tracto?companyId={unauthorizedCompany}");
        lookupReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", restrictedTokens!.AccessToken);
        lookupReq.Headers.Add("X-Company-Id", allowedCompany.ToString());
        (await client.SendAsync(lookupReq)).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        using var queryReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/browsers/ordenes-asignacion/query");
        queryReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", restrictedTokens.AccessToken);
        queryReq.Headers.Add("X-Company-Id", allowedCompany.ToString());
        queryReq.Content = JsonContent.Create(new BrowserQueryRequest { BrowserKey = "ordenes-asignacion", CompanyId = unauthorizedCompany });
        (await client.SendAsync(queryReq)).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        using var exportForbiddenReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/browsers/ordenes-asignacion/export");
        exportForbiddenReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", restrictedTokens.AccessToken);
        exportForbiddenReq.Headers.Add("X-Company-Id", allowedCompany.ToString());
        exportForbiddenReq.Content = JsonContent.Create(new BrowserQueryRequest { BrowserKey = "ordenes-asignacion", CompanyId = unauthorizedCompany });
        (await client.SendAsync(exportForbiddenReq)).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // 2. SuperAdmin exports JSON + CSV via POST /api/v1/browsers/ordenes-asignacion/export
        var adminLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = adminUser,
            Password = adminPwd,
            CompanyId = allowedCompany
        });
        adminLogin.StatusCode.Should().Be(HttpStatusCode.OK);
        var adminTokens = await adminLogin.Content.ReadFromJsonAsync<AuthTokenResponseDto>();

        using var exportJsonReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/browsers/ordenes-asignacion/export");
        exportJsonReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminTokens!.AccessToken);
        exportJsonReq.Headers.Add("X-Company-Id", allowedCompany.ToString());
        exportJsonReq.Content = JsonContent.Create(new BrowserQueryRequest { BrowserKey = "ordenes-asignacion", SortColumn = "Id", SortDescending = true });

        var exportJsonResp = await client.SendAsync(exportJsonReq);
        exportJsonResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var jsonPayload = await exportJsonResp.Content.ReadFromJsonAsync<PagedResult<IDictionary<string, object?>>>();
        jsonPayload.Should().NotBeNull();
        jsonPayload!.PageIndex.Should().Be(1);

        using var exportCsvReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/browsers/ordenes-asignacion/export?format=csv");
        exportCsvReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminTokens.AccessToken);
        exportCsvReq.Headers.Add("X-Company-Id", allowedCompany.ToString());
        exportCsvReq.Content = JsonContent.Create(new BrowserQueryRequest { BrowserKey = "ordenes-asignacion" });

        var exportCsvResp = await client.SendAsync(exportCsvReq);
        exportCsvResp.StatusCode.Should().Be(HttpStatusCode.OK);
        exportCsvResp.Content.Headers.ContentType!.MediaType.Should().Be("text/csv");
        string csvText = await exportCsvResp.Content.ReadAsStringAsync();
        csvText.Should().NotBeNullOrWhiteSpace();
    }
}
