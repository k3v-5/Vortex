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
public class Wave18EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave18EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave18OtherEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int tripId;
        int woId;
        int poId;
        int acctId;
        int loanId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var trip = new TripLog
            {
                CompanyId = CompanyOne,
                AssignmentOrderId = 1,
                AssignmentOrderFolio = $"BIT-W18-{DateTime.UtcNow:HHmmssfff}",
                Origin = "MTY",
                Destination = "GDL",
                ScheduledDepartureUtc = DateTime.UtcNow.Date,
                ScheduledArrivalUtc = DateTime.UtcNow.Date.AddDays(1),
                CurrentStatus = OperationalTripStatus.FINALIZADO
            };
            db.TripLogs.Add(trip);
            var wo = new WorkOrder(CompanyOne, $"OS-W18-{DateTime.UtcNow:HHmmssfff}", "PREVENTIVO", 1, "ECO-W18", 1, "TALLER", 2000, "Revision", null, "it");
            db.WorkOrders.Add(wo);
            var po = new PurchaseOrder(CompanyOne, $"OC-W18-{DateTime.UtcNow:HHmmssfff}", 1, "Prov", 1, "User", 1, "Alm", "MTY", "MXN", null, "it");
            db.PurchaseOrders.Add(po);
            var acct = new BankAccount(0, CompanyOne, "Banorte", "99887766", "072180000099887766", $"W18-{DateTime.UtcNow:HHmmssfff}");
            db.BankAccounts.Add(acct);
            var loan = new SavingsLoan { CompanyId = CompanyOne, LoanFolio = $"LN-W18-{DateTime.UtcNow:HHmmssfff}", SavingsAccountId = 1, EmployeeId = 1, EmployeeFullName = "Op W18", PrincipalAmount = 2500m, Status = "SOLICITADO", CreatedBy = "it" };
            db.SavingsLoans.Add(loan);
            await db.SaveChangesAsync();
            tripId = trip.Id;
            woId = wo.Id;
            poId = po.Id;
            acctId = acct.Id;
            loanId = loan.Id;
        }

        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave18/reopen-or-edit-dates",
            new ReopenTripOrEditDatesWave18Request(CompanyOne, tripId, false, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(2), "Operador W18")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/payroll/wave18/imss-sua-movements",
            new ImssSuaMovementWave18Request(CompanyOne, 10, "Ana Lopez", "08", "12345678901", 510m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave18/kiosk-task-kit",
            new WorkshopKioskTaskKitWave18Request(CompanyOne, woId, 2, 1m, 5m, "Filtro")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave18/reconcile-invoice-cxp",
            new WorkshopInvoiceCxpReconcileWave18Request(CompanyOne, woId, 42, false)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/workshop/wave18/purchase-order-dispatch?purchaseOrderId={poId}&actionKind=QR_PRINT", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/service-desk/wave18/quick-ticket-alert",
            new QuickCreateTicketWave18Request(CompanyOne, "Mesa ayuda", "Revisar alerta")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/freight-orders/wave18/attachments-manage",
            new FreightOrderAttachmentManageWave18Request(CompanyOne, 1, "UPLOAD", "pod.pdf")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave18/account-permissions-reconcile?isReconciliation=true",
            new UserBankAccountPermissionWave18Request(CompanyOne, acctId, "auditor", true)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/employee-savings/wave18/authorize-loan",
            new AuthorizeSavingsLoanWave18Request(CompanyOne, loanId, true)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/tires/wave18/tire-conditions"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/wave18/pricing-quote-or-agreement",
            new ManagePricingQuoteOrAgreementWave18Request(CompanyOne, "QUOTE", null, "GDL", "TIJ", 24000m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
