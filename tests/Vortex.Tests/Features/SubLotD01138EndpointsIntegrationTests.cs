using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01138EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01138EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
        }

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = CompanyOne
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anonClient = _factory.CreateClient();

        (await anonClient.GetAsync("/api/v1/treasury/accounts/sat-accounts?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/treasury/accounts/existing-vouchers?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/payroll/cost-center-accounts/deductions?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/payroll/cost-center-accounts/provisions?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L710_SatAccounts_HttpEndpoints_ShouldValidateSaveAndList()
    {
        var invalidResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/sat-accounts",
            new SaveSatAccountCatalogLegacyRequest(0, CompanyOne, "ACTIVO", "CIRC", "", "Sin código", 1, null, null, "ACTIVA", "admin"));
        invalidResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var code = $"102.{Random.Shared.Next(10, 99)}";
        var saveResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/sat-accounts",
            new SaveSatAccountCatalogLegacyRequest(0, CompanyOne, "ACTIVO", "CIRCULANTE", code, "Bancos Integración", 2, 102, 1, "ACTIVA", "admin"));
        saveResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var listResp = await _client.GetAsync($"/api/v1/treasury/accounts/sat-accounts?companyId={CompanyOne}&filter={code}");
        listResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await listResp.Content.ReadFromJsonAsync<List<SatAccountCatalogItemLegacyDto>>(JsonOptions);
        items.Should().ContainSingle(x => x.GroupingCode == code);
    }

    [Fact]
    public async Task L711_ExistingVouchers_HttpEndpoints_ShouldConciliateAndManageCfdi()
    {
        int headerId;
        int detailId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var header = new ExistingJournalVoucherCatalogRecord
            {
                CompanyId = CompanyOne,
                JournalNumber = "EG-HTTP-01",
                VoucherType = "EG",
                PeriodLabel = "31/10/2026",
                FiscalYear = 2026,
                PeriodNumber = 10,
                EntryNumber = 88,
                SourceModule = "CXP",
                ClientName = "PROVEEDOR HTTP",
                ConciliationStatus = "Pendientes",
                CreatedBy = "seed"
            };
            db.ExistingJournalVoucherCatalogRecords.Add(header);
            await db.SaveChangesAsync();
            headerId = header.Id;

            var detail = new ExistingJournalVoucherDetailCfdiRecord
            {
                CompanyId = CompanyOne,
                HeaderVoucherId = headerId,
                ConsecutiveLine = 1,
                AccountNumber = "2101-001",
                AccountDescription = "PROVEEDORES",
                CreditAmount = 5800.0000m,
                DetailStatus = "Pendientes",
                Reference = "FAC-HTTP-1",
                Description = "Póliza HTTP",
                CreatedBy = "seed"
            };
            db.ExistingJournalVoucherDetailCfdiRecords.Add(detail);
            await db.SaveChangesAsync();
            detailId = detail.Id;
        }

        var listResp = await _client.GetAsync($"/api/v1/treasury/accounts/existing-vouchers?companyId={CompanyOne}&voucherType=EG");
        listResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var concResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/existing-vouchers/conciliate",
            new ConciliateExistingJournalVoucherLegacyRequest(CompanyOne, headerId, true, "auditor_http"));
        concResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var attachResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/existing-vouchers/details/attach-cfdi",
            new AttachCfdiToExistingVoucherDetailLegacyRequest(CompanyOne, detailId, 444, "UUID-HTTP-444", "PRV850101XYZ", "PROVEEDOR HTTP", "I", 5800.0000m, "auditor_http"));
        attachResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var detResp = await _client.GetAsync($"/api/v1/treasury/accounts/existing-vouchers/{headerId}/details?companyId={CompanyOne}");
        detResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var cfdiResp = await _client.GetAsync($"/api/v1/treasury/accounts/existing-vouchers/cfdi-documents?companyId={CompanyOne}&issuerRfc=PRV850101XYZ");
        cfdiResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var remResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/existing-vouchers/details/remove-cfdi",
            new RemoveCfdiFromExistingVoucherDetailLegacyRequest(CompanyOne, detailId, "auditor_http"));
        remResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task L712ToL715_PayrollCostCenterAccounts_HttpEndpoints_ShouldSaveAndQueryAllCategories()
    {
        var dedResp = await _client.PostAsJsonAsync("/api/v1/payroll/cost-center-accounts/deductions",
            new SavePayrollCostCenterDeductionAccountLegacyRequest(0, CompanyOne, 1, "SEMANAL", 10, "D-HTTP", "PRESTAMO HTTP", 1, "2105-001", 2, "2105-099", "admin"));
        dedResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/cost-center-accounts/deductions?companyId={CompanyOne}&payrollCode=D-HTTP")).StatusCode.Should().Be(HttpStatusCode.OK);

        var oblResp = await _client.PostAsJsonAsync("/api/v1/payroll/cost-center-accounts/employer-obligations",
            new SavePayrollCostCenterEmployerObligationAccountLegacyRequest(0, CompanyOne, 1, "SEMANAL", 20, "O-HTTP", "IMSS HTTP", 1, "5201-001", 2, "2103-001", "admin"));
        oblResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/cost-center-accounts/employer-obligations?companyId={CompanyOne}&payrollCode=O-HTTP")).StatusCode.Should().Be(HttpStatusCode.OK);

        var perResp = await _client.PostAsJsonAsync("/api/v1/payroll/cost-center-accounts/perceptions",
            new SavePayrollCostCenterPerceptionAccountLegacyRequest(0, CompanyOne, 1, "SEMANAL", 30, "P-HTTP", "SUELDO HTTP", 1, "5101-001", 2, "5101-099", "admin"));
        perResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/cost-center-accounts/perceptions?companyId={CompanyOne}&payrollCode=P-HTTP")).StatusCode.Should().Be(HttpStatusCode.OK);

        var prvResp = await _client.PostAsJsonAsync("/api/v1/payroll/cost-center-accounts/provisions",
            new SavePayrollCostCenterProvisionAccountLegacyRequest(0, CompanyOne, 1, "SEMANAL", 40, "PRV-HTTP", "AGUINALDO HTTP", 1, "5201-010", 2, "2108-010", true, "admin"));
        prvResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/cost-center-accounts/provisions?companyId={CompanyOne}&payrollCode=PRV-HTTP")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
