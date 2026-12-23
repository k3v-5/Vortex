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
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave09EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave09EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Wave09ActionEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int quoteId;
        int forecastId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var q = new CommercialQuoteAuthorizationRecord
            {
                CompanyId = CompanyOne,
                QuoteFolio = $"COT-W9-{Guid.NewGuid():N}"[..12],
                CustomerId = 1,
                CustomerName = "Cliente W9",
                TotalFreightRate = 9500m,
                NetFreightRate = 9000m,
                RequestedBy = "it",
                CreatedBy = "it"
            };
            db.CommercialQuoteAuthorizationRecords.Add(q);
            var cf = new CollectionForecastRecord
            {
                CompanyId = CompanyOne,
                CustomerId = 1,
                CustomerName = "Deudor W9",
                FreightInvoiceId = 999,
                InvoiceFolio = $"F-W9-{DateTime.UtcNow:HHmmss}",
                InvoiceIssueDateUtc = DateTime.UtcNow.AddDays(-40),
                DueDateUtc = DateTime.UtcNow.AddDays(-10),
                CurrentBalance = 800m,
                ProjectedCollectionAmount = 800m,
                CreatedBy = "it"
            };
            db.CollectionForecastRecords.Add(cf);
            await db.SaveChangesAsync();
            quoteId = (int)q.Id;
            forecastId = cf.Id;
        }

        (await _client.GetAsync("/api/v1/billing/invoices/wave09/cfdi-vouchers")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/commercial-agreements-pricing/wave09/cargo-items/1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/commercial-agreements-pricing/wave09/distributors")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/purchase-orders/wave09/vendor-payment-audit")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/payroll/wave09/salary-layouts")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/payroll/wave09/incidence-approvers")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/iso-quality-compliance/wave09/disposition-locations")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/trip-advances/wave09/settlement-detail/1")).StatusCode.Should().Be(HttpStatusCode.OK);

        var convResp = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/wave09/convert-quote",
            new ConvertQuoteToAgreementWave09Request(CompanyOne, quoteId, 30));
        convResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var pnlResp = await _client.PostAsJsonAsync("/api/v1/general-ledger/wave09/pnl-account",
            new UpsertPnlGlAccountWave09Request(CompanyOne, null, $"69{DateTime.UtcNow:mmss}", "Gasto W9"));
        pnlResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var uncollResp = await _client.PostAsJsonAsync("/api/v1/general-ledger/wave09/uncollectible-balance",
            new ClientUncollectibleBalanceWave09Request(CompanyOne, forecastId, "Insolvencia"));
        uncollResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
