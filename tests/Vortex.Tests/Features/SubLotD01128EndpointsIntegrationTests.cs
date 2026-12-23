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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01128EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01128EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
        {
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
        }
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task OrderAdditionalCharges_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.OrderAdditionalChargeAuthorizationRecords.Add(new OrderAdditionalChargeAuthorizationRecord
            {
                CompanyId = CompanyOne,
                OrderId = 8801,
                OrderFolio = "ORD-8801",
                AdditionalChargeTypeCode = "REPARTO_ADICIONAL",
                AdditionalChargeDescription = "Segundo punto de descarga",
                RequestedAmount = 1500m,
                AuthorizedAmount = 0m,
                AuthorizationStatus = "PENDIENTE",
                RequestedBy = "ejecutivoTrafico"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/order-additional-charges/search",
            new OrderAdditionalChargeAuthorizationSearchRequest(CompanyOne, "PENDIENTE", "ORD-8801"));
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var searchData = await searchResp.Content.ReadFromJsonAsync<PagedResult<OrderAdditionalChargeAuthorizationDto>>(JsonOptions);
        searchData.Should().NotBeNull();
        searchData!.Items.Should().Contain(x => x.OrderFolio == "ORD-8801");

        var target = searchData.Items.First(x => x.OrderFolio == "ORD-8801");

        var authResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/order-additional-charges/authorize",
            new AuthorizeOrderAdditionalChargeRequest(target.Id, CompanyOne, "AUTORIZAR", 1500m, "Aprobado por billing"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task TripComplementaryExpenses_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.TripComplementaryExpenseAuthorizationRecords.Add(new TripComplementaryExpenseAuthorizationRecord
            {
                CompanyId = CompanyOne,
                ExpenseTypeCode = "PENSION",
                ExpenseConcept = "Pensión nocturna por retén militar",
                TripFolio = "VIAJE-9901",
                DispatchOrderFolio = "DSP-9901",
                UnitNumber = "TRK-777",
                OperatorEmployeeId = 555,
                OperatorName = "Mario Delgado",
                Amount = 600m,
                AuthorizationStatus = "PENDIENTE",
                RequestedBy = "operaciones"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/trip-complementary-expenses/search",
            new TripComplementaryExpenseAuthorizationSearchRequest(CompanyOne, "PENDIENTE", "PENSION", "TRK-777"));
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var searchData = await searchResp.Content.ReadFromJsonAsync<PagedResult<TripComplementaryExpenseAuthorizationDto>>(JsonOptions);
        searchData.Should().NotBeNull();
        searchData!.Items.Should().Contain(x => x.UnitNumber == "TRK-777");

        var target = searchData.Items.First(x => x.UnitNumber == "TRK-777");

        var authResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/trip-complementary-expenses/authorize",
            new AuthorizeTripComplementaryExpenseRequest(target.Id, CompanyOne, "AUTORIZAR", "Pensión autorizada"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task EcmDownloadExpenses_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.EcmDownloadExpenseAuthorizationRecords.Add(new EcmDownloadExpenseAuthorizationRecord
            {
                CompanyId = CompanyOne,
                UnitNumber = "TRK-888",
                DownloadDate = DateTime.UtcNow,
                OperatorEmployeeId = 666,
                OperatorName = "Guillermo Treviño",
                OriginalExpenseAmount = 2100m,
                DeductibleExpenseAmount = 0m,
                AuthorizationStatus = "PENDIENTE",
                RequestedBy = "telemetria"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/ecm-download-expenses/search",
            new EcmDownloadExpenseAuthorizationSearchRequest(CompanyOne, "PENDIENTE", "TRK-888"));
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var searchData = await searchResp.Content.ReadFromJsonAsync<PagedResult<EcmDownloadExpenseAuthorizationDto>>(JsonOptions);
        searchData.Should().NotBeNull();
        searchData!.Items.Should().Contain(x => x.UnitNumber == "TRK-888");

        var target = searchData.Items.First(x => x.UnitNumber == "TRK-888");

        var authResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/ecm-download-expenses/authorize",
            new AuthorizeEcmDownloadExpenseRequest(target.Id, CompanyOne, "AUTORIZAR", 2100m, "Deducción autorizada"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ProcurementPurchaseOrders_Endpoints_ShouldSearchAndAuthorize()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.ProcurementPurchaseOrderAuthorizationRecords.Add(new ProcurementPurchaseOrderAuthorizationRecord
            {
                CompanyId = CompanyOne,
                PurchaseOrderFolio = "OC-9922",
                VendorId = 777,
                VendorName = "Llantas y Servicios San Juan SA",
                DestinationWarehouse = "Patio Laredo",
                PaymentTerms = "Contado",
                InvoiceSeries = "F",
                InvoiceNumber = "1234",
                TotalAmount = 45000m,
                AuthorizationStatus = "PENDIENTE",
                RequestedBy = "mantenimiento"
            });
            await db.SaveChangesAsync();
        }

        var searchResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/purchase-orders/authorizations/search",
            new ProcurementPurchaseOrderAuthorizationSearchRequest(CompanyOne, "PENDIENTE", "OC-9922"));
        searchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var searchData = await searchResp.Content.ReadFromJsonAsync<PagedResult<ProcurementPurchaseOrderAuthorizationDto>>(JsonOptions);
        searchData.Should().NotBeNull();
        searchData!.Items.Should().Contain(x => x.PurchaseOrderFolio == "OC-9922");

        var target = searchData.Items.First(x => x.PurchaseOrderFolio == "OC-9922");

        var authResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/purchase-orders/authorizations/authorize",
            new AuthorizeProcurementPurchaseOrderRequest(target.Id, CompanyOne, "AUTORIZAR", "Compra refacciones autorizada"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
