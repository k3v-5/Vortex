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
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01130EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01130EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task L662_SupplierQuote_AuthorizeEndpoint_ReturnsSuccess()
    {
        int quoteId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var quote = new SupplierQuotePurchaseOrderAuthorizationRecord
            {
                CompanyId = CompanyOne,
                RequisitionId = 555,
                SupplierQuoteFolio = "COT-INT-001",
                SupplierName = "DISTRIBUIDORA DIESEL S.A.",
                SupplierRfc = "DDI900101XYZ",
                QuotedAmount = 15000.0000m,
                RequesterName = "PEDRO LOPEZ",
                DestinationType = "TALLER",
                SpecificDestination = "AREA MECANICA",
                Status = "PENDIENTE"
            };
            db.SupplierQuotePurchaseOrderAuthorizationRecords.Add(quote);
            await db.SaveChangesAsync();
            quoteId = quote.Id;
        }

        var payload = new AuthorizeSupplierQuoteRequest(CompanyOne, quoteId, "admin_user");
        var response = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/supplier-quotes/authorizations/authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AuthorizeSupplierQuoteResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.GeneratedPurchaseOrderId.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task L663_PettyCashReplenishment_AuthorizeEndpoint_ReturnsSuccess()
    {
        int repId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var rep = new PettyCashReplenishmentAuthorizationRecord
            {
                CompanyId = CompanyOne,
                PettyCashBoxName = "CAJA CHICA MATRIZ",
                BranchName = "CORPORATIVO",
                ReplenishmentAmount = 4500.0000m,
                Status = "ACTIVO",
                RequestedBy = "MARIA SANCHEZ"
            };
            db.PettyCashReplenishmentAuthorizationRecords.Add(rep);
            await db.SaveChangesAsync();
            repId = rep.Id;
        }

        var payload = new AuthorizePettyCashReplenishmentRequest(CompanyOne, repId, 1, "admin_user");
        var response = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/petty-cash-replenishments/authorizations/authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AuthorizePettyCashReplenishmentResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.Status.Should().Be("AUTORIZADA");
    }

    [Fact]
    public async Task L664_VendorInvoiceBatch_AuthorizeEndpoint_ReturnsSuccess()
    {
        int invId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var inv = new VendorInvoiceBatchApprovalRecord
            {
                CompanyId = CompanyOne,
                InvoiceFolio = "INV-777",
                InvoiceSeries = "F",
                FiscalUuid = "11112222-3333-4444-5555-666677778888",
                IssuerRfc = "ACE800101XYZ",
                IssuerName = "ACEROS DE MEXICO",
                ReceiverRfc = "VTC210101AA1",
                ReceiverName = "VORTEX TEST COMPANY 1",
                InvoiceDate = DateTime.UtcNow,
                SubtotalAmount = 50000.0000m,
                TaxAmount = 8000.0000m,
                TotalAmount = 58000.0000m,
                Status = "PENDIENTE"
            };
            db.VendorInvoiceBatchApprovalRecords.Add(inv);
            await db.SaveChangesAsync();
            invId = inv.Id;
        }

        var payload = new AuthorizeVendorInvoiceBatchRequest(CompanyOne, new List<int> { invId }, null, "admin_user");
        var response = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/vendor-invoices/authorizations/batch-authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AuthorizeVendorInvoiceBatchResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.AuthorizedCount.Should().Be(1);
    }

    [Fact]
    public async Task L665_ExtraordinaryExpense_BatchAuthorizeEndpoint_ReturnsSuccess()
    {
        int expId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var exp = new ExtraordinaryExpenseApprovalRecord
            {
                CompanyId = CompanyOne,
                Folio = "GEX-INT-01",
                OperatorName = "CARLOS VELA",
                OperatorNumber = "OP-99",
                UnitCode = "TRK-01",
                ExpenseConcept = "GRUA EN CARRETERA",
                ExpenseAmount = 3500.0000m,
                ExpenseDate = DateTime.UtcNow,
                Status = "PENDIENTE"
            };
            db.ExtraordinaryExpenseApprovalRecords.Add(exp);
            await db.SaveChangesAsync();
            expId = exp.Id;
        }

        var payload = new AuthorizeExtraordinaryExpenseBatchRequest(CompanyOne, new List<int> { expId }, "admin_user");
        var response = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/extraordinary-expenses/authorizations/batch-authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AuthorizeExtraordinaryExpenseBatchResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.AuthorizedCount.Should().Be(1);
    }

    [Fact]
    public async Task L666_DriverSettlement_BatchAuthorizeEndpoint_ReturnsSuccess()
    {
        int setlId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var setl = new DriverSettlementAuthorizationRecord
            {
                CompanyId = CompanyOne,
                SettlementFolio = "LIQ-INT-01",
                OperatorId = 88,
                OperatorName = "MANUEL GOMEZ",
                BaseName = "SALTILLO",
                GrossAmount = 18000.0000m,
                DeductionsAmount = 4000.0000m,
                NetAmount = 14000.0000m,
                Status = "PENDIENTE"
            };
            db.DriverSettlementAuthorizationRecords.Add(setl);
            await db.SaveChangesAsync();
            setlId = setl.Id;
        }

        var payload = new AuthorizeDriverSettlementBatchRequest(CompanyOne, new List<int> { setlId }, "admin_user", IsAccountingPeriodOpen: true);
        var response = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/driver-settlements/authorizations/batch-authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AuthorizeDriverSettlementBatchResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.TotalAuthorized.Should().Be(1);
    }

    [Fact]
    public async Task L667_PrePayroll_BatchAuthorizeEndpoint_ReturnsSuccess()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var pre = new PrePayrollAuthorizationRecord
            {
                CompanyId = CompanyOne,
                PayrollCatalogId = 1,
                PeriodNumber = 25,
                PeriodType = 1,
                EmployeeNumber = "EMP-900",
                EmployeeName = "FERNANDO CASTRO",
                CategoryName = "AUDITOR",
                GrossSalary = 9000.0000m,
                TotalPerceptions = 1000.0000m,
                TotalDeductions = 500.0000m,
                NetSalary = 9500.0000m,
                Status = "PENDIENTE"
            };
            db.PrePayrollAuthorizationRecords.Add(pre);
            await db.SaveChangesAsync();
        }

        var payload = new AuthorizePrePayrollBatchRequest(CompanyOne, "RESUMEN", 25, "admin_user");
        var response = await _client.PostAsJsonAsync("/api/v1/payroll/pre-payroll/authorizations/batch-authorize", payload);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<AuthorizePrePayrollBatchResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.AuthorizedCount.Should().BeGreaterThan(0);
    }
}
