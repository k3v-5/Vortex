using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01122EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01122EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task AllD01122Routes_ShouldRequireAuthorization()
    {
        using var anon = _factory.CreateClient();
        (await anon.PostAsJsonAsync("/api/v1/executive-bi/legacy/ai-agent/session?companyId=1", new CreateOrResumeAiAgentSessionRequest(1, "brwAgenteIA", null, null))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/legacy/ai-agent/session/1?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/legacy/settled-support-concepts/catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/legacy/settled-support-concepts?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/legacy/annual-adjustment/catalogs?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/legacy/annual-adjustment?companyId=1&fiscalYear=2026")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/legacy/settled-concepts/catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/legacy/settled-concepts?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/warehouse-inventory/legacy/warehouse-adjustments?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ExecutiveBiAiAgentAndWarehouseAdjustmentsD01122Endpoints_ShouldWorkEndToEnd()
    {
        int prodId;
        string prodCode = $"P-{Guid.NewGuid():N}"[..12];

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var openPhysicalAudits = await db.PhysicalInventoryAudits
                .Where(a => a.CompanyId == CompanyOne &&
                            (a.Status == PhysicalAuditStatus.Programado || a.Status == PhysicalAuditStatus.EnConteo))
                .ToListAsync();
            foreach (var audit in openPhysicalAudits)
                audit.Status = PhysicalAuditStatus.ConciliadoAjustado;

            var openCyclicAudits = await db.WarehouseCyclicAudits
                .Where(a => a.CompanyId == CompanyOne &&
                            a.Status != WarehouseCyclicAuditStatus.ReconciledClosed &&
                            a.Status != WarehouseCyclicAuditStatus.Cancelled)
                .ToListAsync();
            foreach (var audit in openCyclicAudits)
                audit.Status = WarehouseCyclicAuditStatus.ReconciledClosed;

            var prod = new ProductMasterLegacyRecord
            {
                CompanyId = CompanyOne,
                Code = prodCode,
                Description = "Bujía Ajuste API D01122",
                UnitOfMeasure = "PZA",
                UnitPrice = 195.00m,
                IsAuthorized = false,
                IsActive = false
            };
            db.ProductMasterLegacyRecords.Add(prod);
            await db.SaveChangesAsync();
            prodId = prod.Id;
        }

        var sessionResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/legacy/ai-agent/session?companyId=1",
            new CreateOrResumeAiAgentSessionRequest(CompanyOne, "brwAgenteIA", null, "api.ai"));
        sessionResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var session = await sessionResp.Content.ReadFromJsonAsync<AiAgentChatSessionDto>(JsonOptions);

        var msgResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/legacy/ai-agent/message?companyId=1",
            new SendAiAgentMessageRequest(CompanyOne, session!.Id, "Consulta reglas", "CONSULTA Texto depurado【1:0†doc.pdf】", null, null, "api.ai"));
        msgResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var msgDto = await msgResp.Content.ReadFromJsonAsync<SendAiAgentMessageResponseDto>(JsonOptions);
        msgDto!.AssistantMessage.CleanedContent.Should().Be("Texto depurado");

        var listProd = await _client.GetFromJsonAsync<System.Collections.Generic.List<WarehouseAdjustmentProductRowDto>>(
            $"/api/v1/warehouse-inventory/legacy/warehouse-adjustments?companyId=1&code={prodCode}", JsonOptions);
        listProd!.Should().ContainSingle(p => p.Id == prodId);

        var otherProd = await _client.GetFromJsonAsync<System.Collections.Generic.List<WarehouseAdjustmentProductRowDto>>(
            $"/api/v1/warehouse-inventory/legacy/warehouse-adjustments?companyId=2&code={prodCode}", JsonOptions);
        otherProd!.Should().BeEmpty();

        var authResp = await _client.PostAsJsonAsync(
            $"/api/v1/warehouse-inventory/legacy/warehouse-adjustments/{prodId}/authorize?companyId=1",
            new WarehouseProductAuthorizationRequest(CompanyOne, "api.wh"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var authDto = await authResp.Content.ReadFromJsonAsync<WarehouseProductAuthorizationResultDto>(JsonOptions);
        authDto!.Message.Should().Be($"Articulo {prodId} autorizado.");
    }

    [Fact]
    public async Task SettledConceptsAndAnnualAdjustmentD01122Endpoints_ShouldWorkEndToEnd()
    {
        int adjId;
        int targetYear = 2028;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.SettledConceptSupportRecords.Add(new SettledConceptSupportRecord
            {
                CompanyId = CompanyOne,
                ConceptCode = "APOYO-API",
                ConceptName = "Apoyo API D01122",
                MovementType = "DEDUCCION",
                SettlementDateUtc = new DateTime(2026, 9, 10, 0, 0, 0, DateTimeKind.Utc),
                OperatorName = "Operador API Settled",
                UnionSupportName = "Sec 5",
                SupportBeneficiary = "Benef API",
                AgreementName = "CONV-API",
                DeductionAmount = 250m,
                SupportAmount = 100m,
                TotalAmount = 350m
            });

            var adj = new AnnualPayrollAdjustmentRecord
            {
                CompanyId = CompanyOne,
                FiscalYear = targetYear,
                EmployeeId = 801,
                EmployeeCode = "EMP-801",
                EmployeeName = "Empleado Ajuste API",
                PayrollNumber = "NOM-801",
                AppliesCalculation = true,
                TaxBreakdown = new AnnualPayrollAdjustmentTaxRecord
                {
                    CompanyId = CompanyOne,
                    TotalIncome = 180000m,
                    AccumulatedTaxableBase = 180000m,
                    WithheldTax = 12000m
                }
            };
            db.AnnualPayrollAdjustmentRecords.Add(adj);
            await db.SaveChangesAsync();
            adjId = adj.Id;
        }

        var settled = await _client.GetFromJsonAsync<SettledConceptsReportResponseDto>(
            "/api/v1/payroll/legacy/settled-support-concepts?companyId=1&conceptCode=APOYO-API", JsonOptions);
        settled!.TotalAmount.Should().Be(350m);

        var treasuryExport = await _client.GetFromJsonAsync<SettledConceptsExportDto>(
            "/api/v1/treasury/accounts/legacy/settled-concepts/export?companyId=1&conceptCode=APOYO-API", JsonOptions);
        treasuryExport!.TotalRecords.Should().Be(1);

        var invalidBase = await _client.PostAsJsonAsync(
            $"/api/v1/payroll/legacy/annual-adjustment/{adjId}/taxable-base?companyId=1",
            new UpdateAnnualAdjustmentTaxableBaseRequest(CompanyOne, -100m, "api.pr"));
        invalidBase.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var updateBase = await _client.PostAsJsonAsync(
            $"/api/v1/payroll/legacy/annual-adjustment/{adjId}/taxable-base?companyId=1",
            new UpdateAnnualAdjustmentTaxableBaseRequest(CompanyOne, 210000m, "api.pr"));
        updateBase.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedRow = await updateBase.Content.ReadFromJsonAsync<AnnualAdjustmentRowDto>(JsonOptions);
        updatedRow!.Art152Tax.Should().BeGreaterThan(0m);
    }
}
