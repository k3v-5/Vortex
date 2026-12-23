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
public class SubLotD01197EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01197EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/names-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/nss-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/salaries-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/fonacot-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fiscal-confronta/legacy/discount-value-confronta-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/freight-billing/legacy/customer-contra-receipts-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01197Screens()
    {
        int crId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            db.ImssConfrontaDiscrepancies.AddRange(
                new ImssConfrontaDiscrepancy
                {
                    CompanyId = CompanyOne,
                    BatchId = 1,
                    DiscrepancyFolio = "INT-NOM-197",
                    EmployeeNumber = "INT-197",
                    EmployeeFullName = "Integracion Confronta 197",
                    DiscrepancyType = "NAME_MISMATCH"
                },
                new ImssConfrontaDiscrepancy
                {
                    CompanyId = CompanyOne,
                    BatchId = 1,
                    DiscrepancyFolio = "INT-NSS-197",
                    EmployeeNumber = "INT-197",
                    EmployeeFullName = "Integracion Confronta 197",
                    DiscrepancyType = "NSS_MISMATCH"
                },
                new ImssConfrontaDiscrepancy
                {
                    CompanyId = CompanyOne,
                    BatchId = 1,
                    DiscrepancyFolio = "INT-SBC-197",
                    EmployeeNumber = "INT-197",
                    EmployeeFullName = "Integracion Confronta 197",
                    DiscrepancyType = "SBC_MISMATCH",
                    VarianceAmount = 75m
                },
                new ImssConfrontaDiscrepancy
                {
                    CompanyId = CompanyOne,
                    BatchId = 1,
                    DiscrepancyFolio = "INT-DESC-197",
                    EmployeeNumber = "INT-197",
                    EmployeeFullName = "Integracion Confronta 197",
                    DiscrepancyType = "VALOR_DESCUENTO_MISMATCH",
                    VarianceAmount = 120m
                });

            db.FonacotRetentionCredits.Add(new FonacotRetentionCredit
            {
                CompanyId = CompanyOne,
                CreditNumber = "FNC-INT-197",
                EmployeeId = 971,
                EmployeeNumber = "INT-197",
                EmployeeName = "Integracion Confronta 197",
                MonthlyRetentionAmount = 600m,
                OutstandingBalance = 3000m
            });

            var cr = new CustomerContraReceipt
            {
                CompanyId = CompanyOne,
                ContraReceiptFolio = "CR-INT-197",
                CustomerId = 972,
                CustomerName = "Cliente ContraRecibo Int 197",
                ReceiptDateUtc = nowUtc,
                ReceivedByName = "Mesa Control",
                Status = "ACTIVO"
            };
            cr.Invoices.Add(new CustomerContraReceiptInvoice
            {
                CompanyId = CompanyOne,
                FreightInvoiceId = 9721,
                InvoiceSeries = "F",
                InvoiceFolio = "9721",
                Subtotal = 5000m,
                VatAmount = 800m,
                RetentionVatAmount = 200m,
                TotalAmount = 5600m
            });
            db.CustomerContraReceipts.Add(cr);
            await db.SaveChangesAsync();
            crId = cr.Id;
        }

        // L1064-L1068
        (await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/names-confronta-report?companyId={CompanyOne}&employeeSearch=INT-197")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/nss-confronta-report?companyId={CompanyOne}&employeeSearch=INT-197")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/salaries-confronta-report?companyId={CompanyOne}&employeeSearch=INT-197")).StatusCode.Should().Be(HttpStatusCode.OK);

        var fonacotResp = await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/fonacot-confronta-report?companyId={CompanyOne}&employeeSearch=INT-197");
        fonacotResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var fonacot = await fonacotResp.Content.ReadFromJsonAsync<FonacotConfrontaReportResultLegacyDto>(JsonOptions);
        fonacot!.TotalOutstandingBalance.Should().BeGreaterOrEqualTo(3000m);

        (await _client.GetAsync($"/api/v1/fiscal-confronta/legacy/discount-value-confronta-report?companyId={CompanyOne}&employeeSearch=INT-197")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1069
        var crResp = await _client.GetAsync($"/api/v1/freight-billing/legacy/customer-contra-receipts-report?companyId={CompanyOne}&contraReceiptId={crId}");
        crResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var crReport = await crResp.Content.ReadFromJsonAsync<CustomerContraReceiptReportResultLegacyDto>(JsonOptions);
        crReport!.GrandTotalAmount.Should().Be(5600m);

        var delResp = await _client.DeleteAsync($"/api/v1/freight-billing/legacy/customer-contra-receipts-report/{crId}?companyId={CompanyOne}");
        delResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var delDto = await delResp.Content.ReadFromJsonAsync<DeleteCustomerContraReceiptResultLegacyDto>(JsonOptions);
        delDto!.Message.Should().Be("Contra-Recibo eliminado exitosamente.");
    }
}
