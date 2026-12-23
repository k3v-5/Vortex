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
public class SubLotD01184EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01184EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/vendor-portal/pre-invoices/legacy-browse?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/employee-savings/extraordinary-loans?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/quote-authorizations-v2?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-mail?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-notes?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-parameters-system?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01184Screens()
    {
        int subId;
        int loanId;
        var today = DateTime.UtcNow.Date;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var sub = new VendorPreInvoiceSubmission
            {
                CompanyId = CompanyOne,
                VendorId = 80,
                Folio = "VP-184",
                Uuid = Guid.NewGuid().ToString(),
                Serie = "VP",
                FolioFactura = "184",
                InvoiceDateUtc = today,
                Subtotal = 1000m,
                TaxAmount = 160m,
                Total = 1160m,
                Status = "PRE_VALIDADA"
            };
            var loan = new SavingsLoan
            {
                CompanyId = CompanyOne,
                LoanFolio = "EXT-184",
                SavingsAccountId = 1,
                EmployeeId = 80,
                EmployeeFullName = "Operador Extra HTTP",
                LoanType = "EXTRAORDINARIO",
                PrincipalAmount = 3000m,
                TotalAmountPayable = 3300m,
                TermInstallmentsCount = 6,
                InstallmentAmount = 550m,
                LoanDateUtc = today,
                MaturityDateUtc = today.AddMonths(3),
                Status = "SOLICITADO"
            };
            db.VendorPreInvoiceSubmissions.Add(sub);
            db.SavingsLoans.Add(loan);
            await db.SaveChangesAsync();
            subId = sub.Id;
            loanId = loan.Id;
        }

        // L986
        var revResp = await _client.PostAsJsonAsync("/api/v1/vendor-portal/pre-invoices/legacy-browse/review",
            new ReviewVendorPreInvoiceLegacyRequest(1, subId, "AUTORIZAR", null, "admin"));
        revResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await revResp.Content.ReadFromJsonAsync<VendorPortalPreInvoiceBrowseItemLegacyDto>(JsonOptions))!.Status.Should().Be("APROBADA_CXP");

        // L987
        var decLoan = await _client.PostAsJsonAsync("/api/v1/employee-savings/extraordinary-loans/decision",
            new ExtraordinarySavingsLoanDecisionLegacyRequest(1, loanId, "PRESIDENTE", true, null, "admin"));
        decLoan.StatusCode.Should().Be(HttpStatusCode.OK);
        (await decLoan.Content.ReadFromJsonAsync<ExtraordinarySavingsLoanBrowseItemLegacyDto>(JsonOptions))!.PresidentApprovalUserId.Should().Be("admin");

        // L989-L991
        var mailSave = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-mail",
            new SavePricingMailConfigLegacyRequest(0, 1, "cotizaciones@vortex.test", "pricing", "Secret123!", "smtp.vortex.test", "587", "SALIDA", true, "Estimado cliente", "<b>Vortex</b>", false, "admin"));
        mailSave.StatusCode.Should().Be(HttpStatusCode.OK);

        var noteSave = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-notes",
            new SavePricingNoteLegacyRequest(0, 1, "Tarifa sujeta a disponibilidad de equipo", "admin"));
        noteSave.StatusCode.Should().Be(HttpStatusCode.OK);

        var sysParams = await _client.GetFromJsonAsync<PricingSystemParameterExtendedLegacyDto[]>(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-parameters-system?companyId=1", JsonOptions);
        sysParams!.Should().NotBeEmpty();

        // L988
        var routeResp = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/legacy/quote-authorizations-v2",
            new SavePricingQuoteRouteAuthorizationLegacyRequest(null, 1, 901, "COT-184", "R-1", "Cliente HTTP", "MTY", "GDL", 12000m, 16000m, 22m, "Contacto", "cliente@test.com", "PENDIENTE", "admin"));
        routeResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var routeDto = await routeResp.Content.ReadFromJsonAsync<PricingQuoteRouteAuthorizationLegacyDto>(JsonOptions);
        routeDto!.ProfitAmount.Should().Be(4000m);

        var authRoute = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/legacy/quote-authorizations-v2/decision",
            new DecidePricingQuoteRouteLegacyRequest(1, routeDto.Id, "AUTORIZAR", "admin"));
        authRoute.StatusCode.Should().Be(HttpStatusCode.OK);

        var sendMail = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/legacy/quote-authorizations-v2/send-email",
            new SendPricingQuoteRouteEmailLegacyRequest(1, routeDto.Id, "cliente@test.com", null, "Adjunto PDF", "admin"));
        sendMail.StatusCode.Should().Be(HttpStatusCode.OK);
        (await sendMail.Content.ReadFromJsonAsync<SendPricingQuoteRouteEmailResultLegacyDto>(JsonOptions))!.Subject.Should().Be("COTIZACIÓN COT-184");
    }
}
