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
public class SubLotD01198EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01198EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/freight-billing/legacy/contra-receipt-invoices-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/savings-and-loans/legacy/agreements-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/savings-and-loans/legacy/support-agreements-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/work-orders/legacy/weekly-maintenance-cost-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-application-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/trip-advances/legacy/advances-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01198Screens()
    {
        int supportId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var cr = new CustomerContraReceipt
            {
                CompanyId = CompanyOne,
                ContraReceiptFolio = "CR-INT-198",
                CustomerId = 980,
                CustomerName = "Cliente Integracion 198",
                ReceiptDateUtc = nowUtc,
                ReceivedByName = "Mesa Control"
            };
            cr.Invoices.Add(new CustomerContraReceiptInvoice
            {
                CompanyId = CompanyOne,
                FreightInvoiceId = 9801,
                InvoiceSeries = "F",
                InvoiceFolio = "9801",
                Subtotal = 3000m,
                VatAmount = 480m,
                RetentionVatAmount = 120m,
                TotalAmount = 3360m
            });
            db.CustomerContraReceipts.Add(cr);

            var sup = new OperatorEconomicSupport
            {
                CompanyId = CompanyOne,
                SupportCode = "CONV-INT-198",
                WorkerId = 981,
                WorkerFullName = "Operador Integracion 198",
                SupportType = "VALE_CAJA",
                TotalAmountApproved = 2000m,
                RecoveredAmount = 500m,
                BalanceDue = 1500m,
                MonthlyRecoveryAmount = 250m,
                ApprovalDate = nowUtc,
                Status = "ACTIVO"
            };
            db.OperatorEconomicSupports.Add(sup);

            var wo = new WorkOrder(CompanyOne, "OT-INT-198", "CORRECTIVO", 20, "UN-981", 1, "Taller Sur", 85000, "Frenos", "ok", "taller");
            wo.SetCosts(900m, 1100m, 2500m);
            wo.SetSchedule(nowUtc, nowUtc.AddDays(1));
            db.WorkOrders.Add(wo);

            var inv = new VendorPayableInvoice
            {
                CompanyId = CompanyOne,
                BeneficiaryId = 982,
                VendorRfc = "INT9820101AAA",
                VendorName = "Proveedor Int 198",
                InvoiceSeries = "P",
                InvoiceFolio = "982",
                Subtotal = 1000m,
                TotalAmount = 1160m,
                CurrentBalance = 0m,
                PaidAmount = 1160m,
                IssueDate = nowUtc,
                DueDate = nowUtc.AddDays(10),
                ReceptionDate = nowUtc,
                CreatedBy = "seed"
            };
            db.VendorPayableInvoices.Add(inv);
            await db.SaveChangesAsync();

            db.VendorPayablePaymentApplications.Add(new VendorPayablePaymentApplication
            {
                CompanyId = CompanyOne,
                VendorPayableInvoiceId = inv.Id,
                PaymentReference = "SPEI-INT-198",
                PaymentDate = nowUtc,
                AppliedAmount = 1160m,
                ExchangeRate = 1.0m,
                AppliedAmountMxn = 1160m,
                BankLayoutId = 198,
                Status = "APPLIED",
                CreatedBy = "admin"
            });

            db.TripAdvanceRequests.Add(new TripAdvanceRequest
            {
                CompanyId = CompanyOne,
                AdvanceFolio = "ANT-INT-198",
                AssignmentOrderId = 982,
                AssignmentOrderFolio = "OA-982",
                OperatorEmployeeId = 982,
                OperatorName = "Operador Anticipo Int 198",
                UnitEconomicNumber = "TR-982",
                RouteName = "QRO-GDL",
                RequestDateUtc = nowUtc,
                TotalRequestedAmount = 2200m,
                TotalAuthorizedAmount = 2200m,
                TotalDisbursedAmount = 2200m,
                Status = "DISPERSADO",
                CreatedBy = "admin"
            });
            await db.SaveChangesAsync();
            supportId = sup.Id;
        }

        // L1070
        var crResp = await _client.GetAsync($"/api/v1/freight-billing/legacy/contra-receipt-invoices-report?companyId={CompanyOne}&contraReceiptFolio=CR-INT-198");
        crResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1071 & L1072
        (await _client.GetAsync($"/api/v1/savings-and-loans/legacy/agreements-report?companyId={CompanyOne}&supportCode=CONV-INT-198")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/savings-and-loans/legacy/support-agreements-report?companyId={CompanyOne}&supportCode=CONV-INT-198")).StatusCode.Should().Be(HttpStatusCode.OK);
        var delSup = await _client.DeleteAsync($"/api/v1/savings-and-loans/legacy/support-agreements-report/{supportId}?companyId={CompanyOne}");
        delSup.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1073
        var woResp = await _client.GetAsync($"/api/v1/work-orders/legacy/weekly-maintenance-cost-report?companyId={CompanyOne}");
        woResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1074
        var cxpResp = await _client.GetAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-application-report?companyId={CompanyOne}&bankLayoutOrVoucherId=198");
        cxpResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1075
        var badAdv = await _client.GetAsync($"/api/v1/trip-advances/legacy/advances-report?companyId={CompanyOne}");
        badAdv.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okAdv = await _client.GetAsync($"/api/v1/trip-advances/legacy/advances-report?companyId={CompanyOne}&startDateUtc={nowUtc.AddDays(-1):O}&endDateUtc={nowUtc.AddDays(1):O}");
        okAdv.StatusCode.Should().Be(HttpStatusCode.OK);
        var advDto = await okAdv.Content.ReadFromJsonAsync<TripAdvancesReportResultLegacyDto>(JsonOptions);
        advDto!.TotalRequestedAmount.Should().BeGreaterOrEqualTo(2200m);
    }
}
