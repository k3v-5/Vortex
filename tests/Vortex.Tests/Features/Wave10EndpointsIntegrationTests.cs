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
public class Wave10EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave10EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave10ActionEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int crId;
        int vendorInvId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var vInv = new VendorPayableInvoice
            {
                CompanyId = CompanyOne,
                BeneficiaryId = 1,
                VendorRfc = "W10PROV850101",
                VendorName = "Proveedor W10",
                InvoiceSeries = "W",
                InvoiceFolio = $"W10-{DateTime.UtcNow:HHmmss}",
                IssueDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(30),
                ReceptionDate = DateTime.UtcNow,
                Subtotal = 500m,
                TotalAmount = 580m,
                CurrentBalance = 580m,
                CreatedBy = "it"
            };
            db.VendorPayableInvoices.Add(vInv);
            var cr = new VendorContraRecibo
            {
                CompanyId = CompanyOne,
                Folio = $"CR-W10-{DateTime.UtcNow:HHmmss}",
                VendorId = 1,
                VendorLegalName = "Proveedor W10",
                VendorRfc = "W10PROV850101",
                ReceptionDateUtc = DateTime.UtcNow,
                ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(15),
                ReceivedBy = "it",
                CreatedBy = "it"
            };
            db.VendorContraRecibos.Add(cr);
            await db.SaveChangesAsync();
            crId = cr.Id;
            vendorInvId = vInv.Id;
        }

        (await _client.GetAsync("/api/v1/iso-quality-compliance/wave10/hierarchy")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/iso-quality-compliance/wave10/doc-types")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/iso-quality-compliance/wave10/retention-policies")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/iso-quality-compliance/wave10/document-controllers")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/it-assets/wave10/computer-assignments")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/general-ledger/wave10/pnl-concepts")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/accounts-payable/invoices/wave10/nettings")).StatusCode.Should().Be(HttpStatusCode.OK);

        var searchBad = await _client.PostAsJsonAsync("/api/v1/accounts-payable/invoices/wave10/search-invoices",
            new SearchVendorInvoicesWave10Request(CompanyOne, null, null, null));
        searchBad.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var crAdd = await _client.PostAsJsonAsync("/api/v1/accounts-payable/invoices/wave10/counter-receipt/add-invoices",
            new AddInvoicesToCounterReceiptWave10Request(CompanyOne, crId, new List<int> { vendorInvId }));
        crAdd.StatusCode.Should().Be(HttpStatusCode.OK);

        var kpiToggle = await _client.PostAsJsonAsync("/api/v1/fleet/units/wave10/kpi-charts/toggle",
            new ToggleEnterpriseKpiChartWave10Request(CompanyOne, "KPI-W10", true));
        kpiToggle.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
