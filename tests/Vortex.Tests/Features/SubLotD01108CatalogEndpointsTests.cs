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
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01108CatalogEndpointsTests : IAsyncLifetime
{
    private const int TenantCompanyId = 1;
    private const int OtherCompanyId = 2;

    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01108CatalogEndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            CompanyId = TenantCompanyId
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/corporate-governance/tax-contributor-operation-types/legacy/fiscal-regimes")]
    [InlineData("/api/v1/corporate-governance/tax-contributor-operation-types/legacy")]
    [InlineData("/api/v1/corporate-governance/attachment-types/legacy")]
    [InlineData("/api/v1/savings-and-loans/loan-agreement-types/legacy/account-types")]
    [InlineData("/api/v1/savings-and-loans/loan-agreement-types/legacy/authorizers")]
    [InlineData("/api/v1/savings-and-loans/loan-agreement-types/legacy/all")]
    [InlineData("/api/v1/accounts-payable/beneficiaries/supplier-types/legacy")]
    [InlineData("/api/v1/billing-sat/relation-types/legacy")]
    [InlineData("/api/v1/petty-cash/movement-types/legacy")]
    public async Task D01108_GetEndpoints_ShouldEnforceStrictCompanyId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        var badResp = await _client.SendAsync(badReq);
        badResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId={TenantCompanyId}");
        okReq.Headers.Add("X-Company-Id", $"{TenantCompanyId}");
        var okResp = await _client.SendAsync(okReq);
        okResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01108_HttpRoundtrip_ShouldValidateCrudRulesAndEnforceTenantIsolation()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        // 1. Validation failures -> 400
        (await _client.PostAsJsonAsync(
            $"/api/v1/corporate-governance/tax-contributor-operation-types/legacy?companyId={TenantCompanyId}",
            new SaveTaxContributorOperationTypeLegacyRequest(0, TenantCompanyId, 1, "", "Sin Clave")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync(
            $"/api/v1/savings-and-loans/loan-agreement-types/legacy?companyId={TenantCompanyId}",
            new SaveLoanAgreementTypeLegacyRequest(0, TenantCompanyId, "Sin Autoriza", null, null, null, false, 0)))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync(
            $"/api/v1/petty-cash/movement-types/legacy?companyId={TenantCompanyId}",
            new SavePettyCashMovementTypeLegacyRequest(0, TenantCompanyId, "Moneda Mala", 50m, "CAD")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // 2. Tax Contributor Operation Type CRUD + Conflict
        var opResp = await _client.PostAsJsonAsync(
            $"/api/v1/corporate-governance/tax-contributor-operation-types/legacy?companyId={TenantCompanyId}",
            new SaveTaxContributorOperationTypeLegacyRequest(0, TenantCompanyId, 1, $"OP{suffix}", "Servicios Generales"));
        opResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var opDto = await opResp.Content.ReadFromJsonAsync<TaxContributorOperationTypeLegacyDto>(JsonOptions);

        (await _client.PostAsJsonAsync(
            $"/api/v1/corporate-governance/tax-contributor-operation-types/legacy?companyId={TenantCompanyId}",
            new SaveTaxContributorOperationTypeLegacyRequest(0, TenantCompanyId, 1, $"OP{suffix}", "Repetida")))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);

        (await _client.GetAsync($"/api/v1/corporate-governance/tax-contributor-operation-types/legacy/{opDto!.Id}?companyId={OtherCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await _client.DeleteAsync($"/api/v1/corporate-governance/tax-contributor-operation-types/legacy/{opDto.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Supplier Type + SAT Relation Type + Petty Cash Movement Type HTTP CRUD
        var supResp = await _client.PostAsJsonAsync(
            $"/api/v1/accounts-payable/beneficiaries/supplier-types/legacy?companyId={TenantCompanyId}",
            new SaveSupplierTypeCatalogLegacyRequest(0, TenantCompanyId, $"Proveedor {suffix}", "Refacciones"));
        supResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var supDto = await supResp.Content.ReadFromJsonAsync<SupplierTypeCatalogLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/accounts-payable/beneficiaries/supplier-types/legacy/{supDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var relResp = await _client.PostAsJsonAsync(
            $"/api/v1/billing-sat/relation-types/legacy?companyId={TenantCompanyId}",
            new SaveSatRelationTypeLegacyRequest(0, TenantCompanyId, $"R{suffix}", "Sustitucion CFDI"));
        relResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var relDto = await relResp.Content.ReadFromJsonAsync<SatRelationTypeLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/billing-sat/relation-types/legacy/{relDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var movResp = await _client.PostAsJsonAsync(
            $"/api/v1/petty-cash/movement-types/legacy?companyId={TenantCompanyId}",
            new SavePettyCashMovementTypeLegacyRequest(0, TenantCompanyId, $"Mov {suffix}", 125.75m, "PESOS", false, true, false));
        movResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var movDto = await movResp.Content.ReadFromJsonAsync<PettyCashMovementTypeLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/petty-cash/movement-types/legacy/{movDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. Document Attachment Type + Validation Rule Status & Parameter
        int seededRuleId;
        int seededEmpId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var rule = new WorkflowActiveValidationRule
            {
                CompanyId = TenantCompanyId,
                WorkflowArea = "DOCUMENTOS",
                ValidationRuleCode = $"RULE_{suffix}",
                ValidationRuleName = "Dias Vigencia",
                ValidationBehavior = "BLOQUEANTE",
                ConditionExpression = "10"
            };
            var emp = new Employee(
                id: 0,
                employeeNumber: $"E{suffix}",
                fullName: $"Autorizador {suffix}",
                rfc: "AUTX800101AAA",
                curp: "AUTX800101HDFNN01",
                jobTitle: "GERENTE RH",
                licenseNumber: null,
                companyId: TenantCompanyId);
            db.WorkflowActiveValidationRules.Add(rule);
            db.Employees.Add(emp);
            await db.SaveChangesAsync();
            seededRuleId = rule.Id;
            seededEmpId = emp.Id;
        }

        var attResp = await _client.PostAsJsonAsync(
            $"/api/v1/corporate-governance/attachment-types/legacy?companyId={TenantCompanyId}",
            new SaveDocumentAttachmentTypeLegacyRequest(0, TenantCompanyId, $"Doc {suffix}", 1, null, 30, 1, false, true));
        attResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var attDto = await attResp.Content.ReadFromJsonAsync<DocumentAttachmentTypeCatalogLegacyDto>(JsonOptions);

        (await _client.PutAsJsonAsync(
            $"/api/v1/corporate-governance/attachment-types/legacy/{attDto!.Id}/rules/status?companyId={TenantCompanyId}",
            new SaveDocumentAttachmentRuleStatusLegacyRequest(TenantCompanyId, attDto.Id, seededRuleId, "VALIDATION", true)))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PutAsJsonAsync(
            $"/api/v1/corporate-governance/attachment-types/legacy/{attDto.Id}/rules/parameter?companyId={TenantCompanyId}",
            new UpdateDocumentAttachmentRuleParameterLegacyRequest(TenantCompanyId, attDto.Id, seededRuleId, "VALIDATION", "60", "INT")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var rulesList = await _client.GetFromJsonAsync<List<DocumentAttachmentRuleItemLegacyDto>>(
            $"/api/v1/corporate-governance/attachment-types/legacy/{attDto.Id}/rules?companyId={TenantCompanyId}", JsonOptions);
        rulesList.Should().Contain(r => r.ValidationRuleId == seededRuleId && r.Habilitado && r.ValorParametroEmpresa == "60");

        var loanResp = await _client.PostAsJsonAsync(
            $"/api/v1/savings-and-loans/loan-agreement-types/legacy?companyId={TenantCompanyId}",
            new SaveLoanAgreementTypeLegacyRequest(0, TenantCompanyId, $"Conv {suffix}", $"C{suffix}", "ConvenioHTTP", "1150", false, seededEmpId));
        loanResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var loanDto = await loanResp.Content.ReadFromJsonAsync<LoanAgreementTypeLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/savings-and-loans/loan-agreement-types/legacy/{loanDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
