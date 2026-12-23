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
public class SubLotD01147EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01147EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            if (!await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(
                db.CompanyParameterSettings,
                x => x.CompanyId == CompanyOne && x.ParameterKey == "FUEL_MAX_LITERS_CAPACIDAD"))
            {
                db.CompanyParameterSettings.AddRange(
                    new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "FUEL_MAX_LITERS_CAPACIDAD", ParameterValue = "900", Category = "FUEL", CreatedBy = "seed" },
                    new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "FUEL_MAX_PRICE_PER_LITER", ParameterValue = "35.00", Category = "FUEL", CreatedBy = "seed" });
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
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/executive-bi/user-dynamic-web-controls?targetUserId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/download-file-names"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fuel-diesel/charge-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/appointment-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/mixture-preparations/1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/supplier-payment-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L764ToL769_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badUserCtrl = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/user-dynamic-web-controls",
            new SaveUserDynamicWebControlRuleLegacyRequest(CompanyOne, 0, "usr", "Mod", "Sub", "Button", "btn1", "Visible", "boolean", "true", true, "admin"));
        badUserCtrl.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badFileName = await _client.PutAsJsonAsync(
            "/api/v1/corporate-governance/download-file-names",
            new SaveCompanyDownloadFileNamePolicyLegacyRequest(CompanyOne, "FAC/INVALID@CHAR", null, null, null, null, null, "admin"));
        badFileName.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badWorkshopBatch = await _client.PostAsJsonAsync(
            "/api/v1/workshop/appointment-confirmations/process",
            new ProcessWorkshopAppointmentConfirmationsLegacyRequest(CompanyOne, new List<int>(), "CONFIRMAR", "admin"));
        badWorkshopBatch.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L764: User Dynamic Web Control Rules
        var userCtrlResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/user-dynamic-web-controls",
            new SaveUserDynamicWebControlRuleLegacyRequest(CompanyOne, 77, "operador77", "Despacho", "Viajes", "Button", $"btn_{suffix}", "Visible", "boolean", "true", true, "admin"));
        userCtrlResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var userCtrlDto = await userCtrlResp.Content.ReadFromJsonAsync<UserDynamicWebControlRuleLegacyDto>(JsonOptions);
        userCtrlDto!.ComponentValue.Should().Be("True");

        // L765: Download File Name Policy
        var fileNameResp = await _client.PutAsJsonAsync(
            "/api/v1/corporate-governance/download-file-names",
            new SaveCompanyDownloadFileNamePolicyLegacyRequest(
                CompanyOne,
                $"FAC_|FOLIO|_{suffix}",
                "NC_|FOLIO|",
                null,
                null,
                null,
                new List<DynamicDocumentFileNameItemInput> { new(1, "Carta Porte", "FACTURA", $"CP_{suffix}_|FOLIO|") },
                "admin"));
        fileNameResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L766: Fuel Charge Confirmation
        var fuelResp = await _client.PostAsJsonAsync(
            "/api/v1/fuel-diesel/charge-confirmations",
            new ConfirmFuelChargeLegacyRequest(
                CompanyOne, null, 76601, "DIESEL", DateTime.UtcNow, $"U-{suffix}", "Operador Diesel",
                10, null, true, false, 1100m, true, false, 300m, 300m, 300m, 24.5m, 7350m, 0m, 0m, 0m, 0m, 7350m, $"TCK-{suffix}", "admin"));
        fuelResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L767: Workshop Appointment Confirmation
        var apptResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/appointment-confirmations",
            new UpsertWorkshopAppointmentConfirmationLegacyRequest(CompanyOne, $"CITA-{suffix}", $"U-{suffix}", "Taller Central", DateTime.UtcNow, "Preventivo", "admin"));
        apptResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var apptDto = await apptResp.Content.ReadFromJsonAsync<WorkshopAppointmentConfirmationLegacyDto>(JsonOptions);

        var procResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/appointment-confirmations/process",
            new ProcessWorkshopAppointmentConfirmationsLegacyRequest(CompanyOne, new List<int> { apptDto!.Id }, "CONFIRMAR", "admin"));
        procResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L768: Mixture Preparation Finalization
        var mixResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/mixture-preparations",
            new UpsertMixturePreparationLegacyRequest(CompanyOne, $"REV-{suffix}", "Quimico 1", 250m, "admin"));
        mixResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var mixDto = await mixResp.Content.ReadFromJsonAsync<MixturePreparationLegacyDto>(JsonOptions);

        var finMixResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/mixture-preparations/finalize",
            new FinalizeMixturePreparationLegacyRequest(CompanyOne, mixDto!.Id, 248m, "admin"));
        finMixResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L769: Supplier Payment Confirmations
        var payResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/supplier-payment-confirmations",
            new UpsertSupplierPaymentConfirmationLegacyRequest(
                CompanyOne, $"OC-{suffix}", "Proveedor Test", $"UUID-{suffix}", "A", $"FAC-{suffix}",
                DateTime.UtcNow, null, "PENDIENTE", "MXN", 1000m, 160m, 0m, 1160m, 160m, 901, "REF", "Gasto",
                new Dictionary<string, decimal> { ["IVA 16% Traslado"] = 160m }, "admin"));
        payResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var payQueryResp = await _client.GetAsync($"/api/v1/treasury/accounts/supplier-payment-confirmations?invoiceNumber=FAC-{suffix}&balanceMode=0");
        payQueryResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var paySummary = await payQueryResp.Content.ReadFromJsonAsync<SupplierPaymentConfirmationSummaryLegacyDto>(JsonOptions);
        paySummary!.SumBalance.Should().Be(1000m);
    }
}
