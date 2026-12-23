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
public class SubLotD01192EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01192EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/customer-payment-applications/legacy/collection-applications-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/customer-payment-applications/legacy/payment-applications-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/savings-and-loans/legacy/economic-supports-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/trip-advances/legacy/vendor-authorizations-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounting/electronic/legacy/account-levels?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounting/electronic/legacy/trial-balance-comprobacion?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounting/electronic/legacy/trial-balance-fiscal?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01192Screens()
    {
        int supportId;
        int advanceId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var dep = new CustomerBankDepositRecord
            {
                CompanyId = CompanyOne,
                Folio = "DEP-192-INT",
                BeneficiarioId = 801,
                ClienteNombre = "Cliente HTTP 192",
                BancoNombre = "SANTANDER",
                CuentaBancaria = "5555666677",
                FechaDeposito = DateTime.UtcNow,
                ImporteTotal = 9000m,
                SaldoDisponible = 0m,
                CreatedBy = "seed"
            };
            db.CustomerBankDepositRecords.Add(dep);
            await db.SaveChangesAsync();

            var appRec = new CustomerPaymentApplicationRecord
            {
                CompanyId = CompanyOne,
                DepositoId = dep.Id,
                Folio = "PAG-192-INT",
                BeneficiarioId = 801,
                ClienteNombre = "Cliente HTTP 192",
                FechaAplicacion = DateTime.UtcNow,
                MontoTotalAplicado = 9000m,
                Estatus = "Aplicado",
                CreatedBy = "seed"
            };
            db.CustomerPaymentApplicationRecords.Add(appRec);
            await db.SaveChangesAsync();

            db.CustomerPaymentApplicationItemRecords.Add(new CustomerPaymentApplicationItemRecord
            {
                AplicacionId = appRec.Id,
                FacturaId = 801,
                SerieDR = "F",
                FolioDR = "F192-HTTP",
                UuidFactura = "UUID-HTTP-192",
                ImpSaldoAnt = 9000m,
                ImpPagado = 9000m,
                ImpSaldoInsoluto = 0m,
                CreatedBy = "seed"
            });

            var support = new OperatorEconomicSupport
            {
                CompanyId = CompanyOne,
                SupportCode = "APY-192-INT",
                WorkerId = 901,
                WorkerFullName = "Operador Apoyo HTTP",
                SupportType = "MEDICO",
                TotalAmountApproved = 4000m,
                MonthlyRecoveryAmount = 400m,
                RecoveredAmount = 800m,
                BalanceDue = 3200m,
                ApprovalDate = DateTime.UtcNow,
                Status = "ACTIVO"
            };
            db.OperatorEconomicSupports.Add(support);

            var advance = new VendorSubcontractorAdvance
            {
                CompanyId = CompanyOne,
                AdvanceNumber = "VADV-192-INT",
                VendorId = 902,
                VendorBusinessName = "Transportista HTTP 192",
                TripFolio = "VJ-192-INT",
                BankName = "BBVA",
                Clabe = "012180098765432100",
                Amount = 3100m,
                AuthorizationStatus = "PENDIENTE",
                CreatedBy = "seed"
            };
            db.VendorSubcontractorAdvances.Add(advance);
            await db.SaveChangesAsync();

            supportId = support.Id;
            advanceId = advance.Id;
        }

        // L1034 & L1035
        var colRes = await _client.GetFromJsonAsync<CollectionApplicationReportResultLegacyDto>(
            $"/api/v1/customer-payment-applications/legacy/collection-applications-report?companyId={CompanyOne}&invoiceFolio=F192-HTTP", JsonOptions);
        colRes!.Items.Should().ContainSingle(i => i.PaidAmount == 9000m);

        var payRes = await _client.GetFromJsonAsync<PaymentApplicationDetailReportResultLegacyDto>(
            $"/api/v1/customer-payment-applications/legacy/payment-applications-report?companyId={CompanyOne}&fiscalUuid=UUID-HTTP-192", JsonOptions);
        payRes!.Items.Should().ContainSingle(i => i.InvoiceFolio == "F192-HTTP");

        // L1036
        var suppReport = await _client.GetFromJsonAsync<OperatorEconomicSupportReportResultLegacyDto>(
            $"/api/v1/savings-and-loans/legacy/economic-supports-report?companyId={CompanyOne}&onlyWithRecoveredAmount=true", JsonOptions);
        suppReport!.Items.Should().Contain(i => i.SupportId == supportId);

        var schedDep = await _client.PostAsJsonAsync(
            $"/api/v1/savings-and-loans/legacy/economic-supports-report/generate-direct-deposits?companyId={CompanyOne}",
            new GenerateEconomicSupportDirectDepositsLegacyRequest(CompanyOne, new[] { supportId }, "CTA-01", "qa"));
        schedDep.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1037
        var vendReport = await _client.GetFromJsonAsync<VendorAdvanceAuthorizationReportResultLegacyDto>(
            $"/api/v1/trip-advances/legacy/vendor-authorizations-report?companyId={CompanyOne}&vendorFilter=192", JsonOptions);
        vendReport!.Items.Should().Contain(i => i.AdvanceId == advanceId);

        var authVend = await _client.PostAsJsonAsync(
            $"/api/v1/trip-advances/legacy/vendor-authorizations-report/authorize?companyId={CompanyOne}",
            new BatchAuthorizeVendorAdvancesLegacyRequest(CompanyOne, new[] { advanceId }, "qa"));
        authVend.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1038 & L1039
        var levels = await _client.GetFromJsonAsync<List<int>>(
            $"/api/v1/accounting/electronic/legacy/account-levels?companyId={CompanyOne}", JsonOptions);
        levels.Should().NotBeNull();

        var missingLookup = await _client.GetAsync(
            $"/api/v1/accounting/electronic/legacy/account-lookup?companyId={CompanyOne}&accountNumber=9999-MISSING");
        missingLookup.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var balComp = await _client.GetFromJsonAsync<LegacyTrialBalanceReportResultDto>(
            $"/api/v1/accounting/electronic/legacy/trial-balance-comprobacion?companyId={CompanyOne}&isExtraordinaryPeriod=false", JsonOptions);
        balComp!.ReportMode.Should().Be("COMPROBACION");

        var balXml = await _client.GetFromJsonAsync<LegacyTrialBalanceXmlExportDto>(
            $"/api/v1/accounting/electronic/legacy/trial-balance-comprobacion/sat-xml?companyId={CompanyOne}&fiscalYear=2026&periodNumber=12&sendType=N", JsonOptions);
        balXml!.XmlContent.Should().Contain("Balanza");

        var balFiscal = await _client.GetFromJsonAsync<LegacyTrialBalanceReportResultDto>(
            $"/api/v1/accounting/electronic/legacy/trial-balance-fiscal?companyId={CompanyOne}&voucherStatus=TODAS", JsonOptions);
        balFiscal!.ReportMode.Should().Be("FISCAL");
    }
}
