using System;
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
public class SubLotD01194EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01194EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync($"/api/v1/billing-cfdi/legacy/cancellation-reset-candidates?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-cancellation-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fuel-and-diesel/legacy/diesel-charges-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/billing-logistics/carta-porte/legacy/cancelled-pending-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/billing-logistics/carta-porte/legacy/orders-without-carta-porte?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/billing-logistics/carta-porte/legacy/consolidated-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01194Screens()
    {
        long cfdiDocId;
        int payableId;
        int draftCpId;
        int freeOrderId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var cfdiDoc = new CfdiBillingDocument
            {
                CompanyId = CompanyOne,
                Serie = "H",
                Folio = "194-INT",
                RfcReceptor = "CLI1940101AA",
                RazonSocialReceptor = "Cliente HTTP 194",
                Total = 2320m,
                EstadoTimbrado = "EnCancelacion",
                CreatedBy = "seed"
            };
            db.CfdiBillingDocuments.Add(cfdiDoc);
            await db.SaveChangesAsync();

            db.CfdiCancellationRequests.Add(new CfdiCancellationRequest
            {
                CompanyId = CompanyOne,
                CfdiBillingDocumentId = cfdiDoc.Id,
                UuidOriginal = "UUID-HTTP-194",
                MotivoCancelacion = "02",
                JustificacionCancelacion = "Reinicio",
                EstatusCancelacion = "EnProceso",
                SolicitadoPor = "qa"
            });

            var inv = new VendorPayableInvoice
            {
                CompanyId = CompanyOne,
                BeneficiaryId = 194,
                VendorRfc = "PROV194HTTPAA",
                VendorName = "Proveedor HTTP 194",
                InvoiceSeries = "P",
                InvoiceFolio = "CXP-194-INT",
                Subtotal = 1500m,
                TotalAmount = 1740m,
                CurrentBalance = 1740m,
                PaidAmount = 0m,
                IssueDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(15),
                ReceptionDate = DateTime.UtcNow,
                CreatedBy = "seed"
            };
            db.VendorPayableInvoices.Add(inv);

            db.FuelCharges.Add(new FuelCharge
            {
                CompanyId = CompanyOne,
                Folio = "DSL-194-INT",
                UnitId = 194,
                UnitCode = "TR-194",
                DriverId = 194,
                DriverFullName = "Op Diesel 194",
                TripFolio = "BIT-194-INT",
                StationName = "Pemex 194",
                TicketNumber = "TK-194",
                LitersCharged = 280m,
                UnitPrice = 25m,
                TotalAmount = 7000m,
                DispatchedAtUtc = DateTime.UtcNow
            });

            var order = new AssignmentOrder(CompanyOne, "OA", "ORD-194-HTTP", "SENCILLO", "MTY", "LAREDO");
            db.AssignmentOrders.Add(order);
            await db.SaveChangesAsync();

            var draftCp = new CfdiCartaPorteDocument
            {
                CompanyId = CompanyOne,
                Series = "CPI",
                Folio = "CP-194-HTTP",
                DocumentType = "Ingreso",
                ClientName = "Cliente CP HTTP 194",
                TripReferenceFolio = "BIT-194-INT",
                StampingStatus = "BORRADOR",
                SubtotalAmount = 4200m,
                TotalAmount = 4872m,
                CreatedBy = "seed"
            };
            db.CfdiCartaPorteDocuments.Add(draftCp);
            await db.SaveChangesAsync();

            cfdiDocId = cfdiDoc.Id;
            payableId = inv.Id;
            draftCpId = draftCp.Id;
            freeOrderId = order.Id;
        }

        // L1046
        var resetResp = await _client.PostAsync(
            $"/api/v1/billing-cfdi/legacy/cancellation-reset/{cfdiDocId}?companyId={CompanyOne}", null);
        resetResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1047
        var cxpCancel = await _client.PostAsJsonAsync(
            $"/api/v1/accounts-payable/invoices/legacy/cxp-cancellation-report/cancel?companyId={CompanyOne}",
            new CancelPayableInvoiceLegacyRequest(CompanyOne, payableId, DateTime.UtcNow, "qa"));
        cxpCancel.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1048
        var dieselRep = await _client.GetFromJsonAsync<DieselFuelChargeReportResultLegacyDto>(
            $"/api/v1/fuel-and-diesel/legacy/diesel-charges-report?companyId={CompanyOne}&unitCode=TR-194", JsonOptions);
        dieselRep!.TotalLiters.Should().BeGreaterOrEqualTo(280m);

        // L1049
        var relCp = await _client.PostAsync(
            $"/api/v1/billing-logistics/carta-porte/legacy/{draftCpId}/release-from-invoice?companyId={CompanyOne}", null);
        relCp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1050
        var genCp = await _client.PostAsJsonAsync(
            $"/api/v1/billing-logistics/carta-porte/legacy/orders/generate-carta-porte?companyId={CompanyOne}",
            new GenerateCartaPorteForOrderLegacyRequest(CompanyOne, freeOrderId, false, "Cliente HTTP", "XAXX010101000", "TR-194", "Op 194", "qa"));
        genCp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1051
        var consol = await _client.GetFromJsonAsync<ConsolidatedCartaPorteReportResultLegacyDto>(
            $"/api/v1/billing-logistics/carta-porte/legacy/consolidated-report?companyId={CompanyOne}&clientName=Cliente CP HTTP 194", JsonOptions);
        consol!.TotalFreightCost.Should().BeGreaterOrEqualTo(4200m);
    }
}
