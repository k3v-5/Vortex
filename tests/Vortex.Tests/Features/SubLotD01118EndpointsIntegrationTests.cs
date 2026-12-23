using System;
using System.Collections.Generic;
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
public class SubLotD01118EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01118EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task AllD01118Routes_ShouldRequireAuthorization()
    {
        using var anon = _factory.CreateClient();
        (await anon.GetAsync("/api/v1/trip-advances/legacy/user-expenses-authorization?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/operator-trip-settlements/legacy/modification-authorizations?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/partner-settlement/legacy/authorizations/bases?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workforce/legacy/termination-requests?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/trip-transit-audit/legacy/printable-bitacora/1?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/distribution-network/legacy/distributors-map?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task TripAdvanceUserAuth_And_SettlementModificationAuth_RoundtripsAndTenantIsolation()
    {
        int expenseId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var rec = new TrafficExpenseAuthorizationRecord
            {
                CompanyId = CompanyOne,
                OriginCode = "GC",
                ConceptName = "MANIOBRAS_D01118",
                OperatorId = 310,
                OperatorName = "Operador Prueba 118",
                TripBitacoraFolio = "BIT-118",
                UnitCode = "TR-118",
                Amount = 940m,
                ExpenseDateUtc = DateTime.UtcNow,
                Status = "PENDIENTE",
                IsCritical = true
            };
            db.TrafficExpenseAuthorizationRecords.Add(rec);
            await db.SaveChangesAsync();
            expenseId = rec.Id;
        }

        var conceptsResp = await _client.GetAsync($"/api/v1/trip-advances/legacy/user-expenses-authorization/concepts?companyId={CompanyOne}");
        conceptsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var concepts = await conceptsResp.Content.ReadFromJsonAsync<List<TravelExpenseConceptOptionLegacyDto>>(JsonOptions);
        concepts.Should().Contain(c => c.Name == "MANIOBRAS_D01118");

        var genResp = await _client.PostAsJsonAsync(
            $"/api/v1/trip-advances/legacy/user-expenses-authorization/generate?companyId={CompanyOne}",
            new GenerateUserTrafficExpenseAuthorizationLegacyRequest(
                CompanyOne, "PENDIENTE", [new UserTrafficExpenseSelectionItemDto(expenseId, "GC", true)], "admin"));
        genResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var genBody = await genResp.Content.ReadFromJsonAsync<UserTrafficExpenseGenerationResultLegacyDto>(JsonOptions);
        genBody!.ProcessedCount.Should().Be(1);

        var modCreateResp = await _client.PostAsJsonAsync(
            $"/api/v1/operator-trip-settlements/legacy/modification-authorizations?companyId={CompanyOne}",
            new CreateSettlementModificationAuthorizationLegacyRequest(
                CompanyOne, 888, 310, "Operador Prueba 118", 5, "REEMBOLSO CAJA", true, 1200m, 1450m, "Ajuste ruta", "admin"));
        modCreateResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdMod = await modCreateResp.Content.ReadFromJsonAsync<SettlementModificationAuthorizationRowLegacyDto>(JsonOptions);

        var listComp2 = await _client.GetFromJsonAsync<List<SettlementModificationAuthorizationRowLegacyDto>>(
            $"/api/v1/operator-trip-settlements/legacy/modification-authorizations?companyId={CompanyTwo}", JsonOptions);
        listComp2!.Should().NotContain(m => m.Id == createdMod!.Id);

        var resolveResp = await _client.PutAsJsonAsync(
            $"/api/v1/operator-trip-settlements/legacy/modification-authorizations/{createdMod!.Id}/status?companyId={CompanyOne}",
            new ResolveSettlementModificationAuthorizationLegacyRequest(CompanyOne, createdMod.Id, "AUTORIZADO", 1, "admin"));
        resolveResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await resolveResp.Content.ReadFromJsonAsync<SettlementModificationAuthorizationRowLegacyDto>(JsonOptions))!
            .Status.Should().Be("AUTORIZADO");
    }

    [Fact]
    public async Task PartnerSettlementAuth_WorkforceTermination_PrintableBitacora_And_DistMap_Roundtrips()
    {
        int terminationId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var sep = new EmployeeSeparationRequestLegacyRecord
            {
                CompanyId = CompanyOne,
                RequesterEmployeeId = 1,
                RequesterEmployeeName = "Jefe Operaciones",
                TargetEmployeeId = 55,
                TargetEmployeeName = "Operador Baja 118",
                Observations = "Terminacion mutuo acuerdo",
                RequestStatus = "PENDIENTE"
            };
            db.EmployeeSeparationRequestLegacyRecords.Add(sep);
            db.AuthorizedDealerAgencies.Add(new AuthorizedDealerAgency
            {
                CompanyId = CompanyOne,
                DealerCode = "D118",
                TradeName = "Distribuidor Bajio 118",
                Latitude = 21.1219m,
                Longitude = -101.6824m,
                AgreementStatus = "ACTIVE"
            });
            await db.SaveChangesAsync();
            terminationId = sep.Id;
        }

        var savePartnerResp = await _client.PostAsJsonAsync(
            $"/api/v1/partner-settlement/legacy/authorizations?companyId={CompanyOne}",
            new SavePartnerSettlementAuthorizationRecordLegacyRequest(
                CompanyOne, 1, "BASE CENTRAL", 901, "Socio Bajio", DateTime.UtcNow, 12500m, "Liq 118", "BIT-901", "admin"));
        savePartnerResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var savedPartner = await savePartnerResp.Content.ReadFromJsonAsync<PartnerSettlementAuthorizationRowLegacyDto>(JsonOptions);

        var authPartnerResp = await _client.PostAsJsonAsync(
            $"/api/v1/partner-settlement/legacy/authorizations/authorize?companyId={CompanyOne}",
            new AuthorizePartnerSettlementsBatchLegacyRequest(CompanyOne, [savedPartner!.Id], "admin"));
        authPartnerResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var deauthPartnerResp = await _client.PostAsync(
            $"/api/v1/partner-settlement/legacy/authorizations/{savedPartner.Id}/deauthorize?companyId={CompanyOne}", null);
        deauthPartnerResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var termList = await _client.GetFromJsonAsync<List<WorkerTerminationRequestRowLegacyDto>>(
            $"/api/v1/workforce/legacy/termination-requests?companyId={CompanyOne}&statusFilter=PENDIENTE", JsonOptions);
        termList.Should().Contain(t => t.Id == terminationId);

        var termAuth = await _client.PostAsJsonAsync(
            $"/api/v1/workforce/legacy/termination-requests/authorize?companyId={CompanyOne}",
            new BatchWorkerTerminationRequestLegacyDto(CompanyOne, [terminationId], "admin"));
        termAuth.StatusCode.Should().Be(HttpStatusCode.OK);

        var delAuthTerm = await _client.DeleteAsync($"/api/v1/workforce/legacy/termination-requests/{terminationId}?companyId={CompanyOne}");
        delAuthTerm.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var bitResp = await _client.PostAsJsonAsync(
            $"/api/v1/trip-transit-audit/legacy/printable-bitacora?companyId={CompanyOne}",
            new SavePrintableTripBitacoraLegacyRequest(
                CompanyOne, 90118, "BIT-90118", "TR-901", "Operador Bitacora", "Ayudante Bitacora",
                DateTime.UtcNow.AddDays(-2), DateTime.UtcNow, 380m,
                [
                    new PrintableBitacoraItemInputDto("TRAMO", 1, "QRO-CDMX", "CARGADO", "CARGADO", 215m, 0m, "ACTIVO", string.Empty),
                    new PrintableBitacoraItemInputDto("PERCEPCION_AYUDANTE", 1, "APOYO RUTA", string.Empty, string.Empty, 0m, 450m, "ACTIVO", string.Empty)
                ],
                "admin"));
        bitResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var printed = await bitResp.Content.ReadFromJsonAsync<PrintableTripBitacoraLegacyDto>(JsonOptions);
        printed!.ShowHelperSection.Should().BeTrue();
        printed.TotalHelperPerceptions.Should().Be(450m);

        var mapMarkers = await _client.GetFromJsonAsync<List<DistributorMapMarkerLegacyDto>>(
            $"/api/v1/distribution-network/legacy/distributors-map?companyId={CompanyOne}", JsonOptions);
        mapMarkers.Should().Contain(m => m.Code == "D118" && m.Latitude == 21.1219m);
    }
}
