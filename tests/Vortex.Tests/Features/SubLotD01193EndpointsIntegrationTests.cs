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
public class SubLotD01193EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01193EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/billing-cfdi/legacy/mail-inbox-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fleet/units/legacy/trip-logs-pending-events?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/employee-savings/legacy/contributions-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/employee-savings/legacy/loans-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/operator-annual-tax-calculations?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01193Screens()
    {
        int emailId;
        int trackingId;
        int adjustmentId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var email = new EmailOutboxDetailAttachmentRecord
            {
                CompanyId = CompanyOne,
                MailBoxId = 1,
                SenderEmail = "facturacion@vortex.mx",
                RecipientEmail = "cliente193@demo.mx",
                Subject = "Factura 193-INT",
                Body = "Envio automatico D01193",
                ReceivedDate = DateTime.UtcNow,
                HasAttachments = true,
                IsRead = false,
                AttachmentFileName = "F193.pdf",
                AttachmentFileType = "application/pdf",
                AttachmentFileSize = 4096
            };
            db.EmailOutboxDetailAttachmentRecords.Add(email);

            var log = new TripLogTrackingHistoryRecord
            {
                CompanyId = CompanyOne,
                BitacoraFolio = "BIT-193-INT",
                AssignmentOrderId = 9193,
                UnitNumber = "TR-193",
                OperatorName = "OP HTTP 193",
                CorridorName = "MTY-VER",
                Status = "PROGRAMADA"
            };
            db.TripLogTrackingHistoryRecords.Add(log);

            var acc = new EmployeeSavingsAccount
            {
                CompanyId = CompanyOne,
                AccountNumber = "AH-193-INT",
                EmployeeId = 993,
                EmployeeFullName = "Operador Ahorro 193",
                EmployeeRfc = "AHO930101AAA",
                SavingsCycleId = 1,
                Status = "ACTIVO"
            };
            db.EmployeeSavingsAccounts.Add(acc);
            await db.SaveChangesAsync();

            db.SavingsContributions.Add(new SavingsContribution
            {
                CompanyId = CompanyOne,
                ContributionFolio = "APO-193-INT",
                SavingsAccountId = acc.Id,
                EmployeeId = 993,
                ContributionAmount = 500m,
                ContributionDateUtc = DateTime.UtcNow,
                Status = "REGISTRADA"
            });

            db.SavingsLoans.Add(new SavingsLoan
            {
                CompanyId = CompanyOne,
                LoanFolio = "PRE-193-INT",
                SavingsAccountId = acc.Id,
                EmployeeId = 993,
                EmployeeFullName = "Operador Ahorro 193",
                PrincipalAmount = 3000m,
                TotalAmountPayable = 3300m,
                InstallmentAmount = 275m,
                LoanDateUtc = DateTime.UtcNow,
                MaturityDateUtc = DateTime.UtcNow.AddMonths(6),
                Status = "ACTIVO"
            });

            var adj = new AnnualTaxAdjustmentRecord
            {
                CompanyId = CompanyOne,
                AdjustmentFolio = "ISR-193-INT",
                FiscalYear = 2021,
                EmployeeId = 993,
                EmployeeNumber = "OP-993",
                EmployeeFullName = "Operador Calculo 193",
                Rfc = "CAL930101AAA",
                TotalTaxableEarningsMxn = 120000m,
                CalculatedAnnualIsrMxn = 12000m,
                BalancePayableMxn = 450m,
                Status = "CALCULATED",
                CreatedBy = "seed"
            };
            db.AnnualTaxAdjustmentRecords.Add(adj);
            await db.SaveChangesAsync();

            emailId = email.Id;
            trackingId = log.Id;
            adjustmentId = adj.Id;
        }

        // L1040
        var mailResp = await _client.GetFromJsonAsync<MailInboxReportResultLegacyDto>(
            $"/api/v1/billing-cfdi/legacy/mail-inbox-report?companyId={CompanyOne}&subject=193-INT", JsonOptions);
        mailResp!.Items.Should().ContainSingle(i => i.EmailId == emailId && i.RowColorHex == "#FFFFCC");

        var dispatchResp = await _client.PostAsync(
            $"/api/v1/billing-cfdi/legacy/mail-inbox-report/{emailId}/send-attachments?companyId={CompanyOne}", null);
        dispatchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1041 & L1042
        var pendingArr = await _client.GetFromJsonAsync<TripLogsPendingRealEventResultLegacyDto>(
            $"/api/v1/fleet/units/legacy/trip-logs-pending-events?companyId={CompanyOne}&missingEventType=LLEGADA&bitacoraFolio=BIT-193-INT", JsonOptions);
        pendingArr!.Items.Should().ContainSingle(i => i.Id == trackingId);

        var recDep = await _client.PostAsJsonAsync(
            $"/api/v1/fleet/units/legacy/trip-logs-pending-events/record-timestamp?companyId={CompanyOne}",
            new RecordTripLogRealTimestampLegacyRequest(CompanyOne, trackingId, "SALIDA", DateTime.UtcNow, 1500m, "qa"));
        recDep.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1043 & L1044
        var contribRep = await _client.GetFromJsonAsync<SavingsContributionsReportResultLegacyDto>(
            $"/api/v1/employee-savings/legacy/contributions-report?companyId={CompanyOne}&contributionFolio=APO-193-INT", JsonOptions);
        contribRep!.TotalContributionAmount.Should().Be(500m);

        var loanRep = await _client.GetFromJsonAsync<SavingsLoansReportResultLegacyDto>(
            $"/api/v1/employee-savings/legacy/loans-report?companyId={CompanyOne}&loanFolio=PRE-193-INT", JsonOptions);
        loanRep!.TotalPrincipalAmount.Should().Be(3000m);

        // L1045
        var calcRep = await _client.GetFromJsonAsync<OperatorAnnualTaxCalculationReportResultLegacyDto>(
            $"/api/v1/fiscal-confronta/legacy/operator-annual-tax-calculations?companyId={CompanyOne}&fiscalYear=2021&operatorSearch=193", JsonOptions);
        calcRep!.Items.Should().Contain(i => i.AdjustmentId == adjustmentId);

        var saveCalc = await _client.PostAsJsonAsync(
            $"/api/v1/fiscal-confronta/legacy/operator-annual-tax-calculations/save?companyId={CompanyOne}",
            new SaveOperatorAnnualTaxCalculationsLegacyRequest(CompanyOne, new[] { adjustmentId }, calcRep.QueryToken, "qa"));
        saveCalc.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
