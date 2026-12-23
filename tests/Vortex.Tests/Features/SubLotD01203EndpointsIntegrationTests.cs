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
public class SubLotD01203EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01203EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/customer-payment-applications/legacy/paid-invoices-vs-rep-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/customer-payment-applications/legacy/client-payments-rep-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/customer-payment-applications/legacy/client-payments-rep-report/cancel?companyId={CompanyOne}", new CancelClientPaymentRepLegacyRequest(CompanyOne, 203))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/vendor-invoices-compliance-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/vendor-invoices-compliance-report/toggle-applicable?companyId={CompanyOne}", new ToggleVendorInvoiceApplicableLegacyRequest(CompanyOne, 203, true))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-receipts-stamping-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-receipts-stamping-report/stamp-or-cancel?companyId={CompanyOne}", new StampOrCancelExtraordinaryReceiptLegacyRequest(CompanyOne, 203))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-expenses-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-expenses-report/203/sign?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/occupational-health/legacy/medical-history-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01203Screens()
    {
        int repId;
        int vendorInvId;
        int receiptId;
        int masterId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var freightInv = new FreightInvoice
            {
                CompanyId = CompanyOne,
                Serie = "F",
                Folio = "INT-203",
                CustomerId = 2301,
                CustomerName = "Cliente Int 203",
                CustomerRfc = "CLI2030101AA1",
                Subtotal = 2000m,
                VatAmount = 320m,
                TotalAmount = 2320m,
                Status = FreightInvoiceStatus.Stamped,
                FiscalUuid = "UUID-FREIGHT-203"
            };
            db.FreightInvoices.Add(freightInv);

            var dep = new CustomerBankDepositRecord
            {
                CompanyId = CompanyOne,
                Folio = "DEP-INT-203",
                BeneficiarioId = 2301,
                ClienteNombre = "Cliente Int 203",
                BancoNombre = "BBVA",
                FechaDeposito = nowUtc,
                ImporteTotal = 2320m,
                ImporteAplicado = 2320m,
                SaldoDisponible = 0m,
                Estatus = "Aplicado",
                CreatedBy = "seed"
            };
            db.CustomerBankDepositRecords.Add(dep);
            await db.SaveChangesAsync();

            var appRec = new CustomerPaymentApplicationRecord
            {
                CompanyId = CompanyOne,
                DepositoId = dep.Id,
                Folio = "APP-INT-203",
                BeneficiarioId = 2301,
                ClienteNombre = "Cliente Int 203",
                FechaAplicacion = nowUtc,
                MontoTotalAplicado = 2320m,
                SaldoRestanteDeposito = 0m,
                Estatus = "Aplicado",
                CreatedBy = "seed"
            };
            db.CustomerPaymentApplicationRecords.Add(appRec);
            await db.SaveChangesAsync();

            db.CustomerPaymentApplicationItemRecords.Add(new CustomerPaymentApplicationItemRecord
            {
                AplicacionId = appRec.Id,
                FacturaId = freightInv.Id,
                SerieDR = "F",
                FolioDR = "INT-203",
                UuidFactura = "UUID-FREIGHT-203",
                ImpSaldoAnt = 2320m,
                ImpPagado = 2320m,
                ImpSaldoInsoluto = 0m,
                ImporteIva16 = 320m,
                RetencionIva4 = 80m
            });

            var rep = new CfdiPaymentComplementRep
            {
                CompanyId = CompanyOne,
                AplicacionId = appRec.Id,
                Folio = "CP-INT-203",
                RfcEmisor = "VTX010101VTX",
                NombreEmisor = "Vortex Logistics",
                RfcReceptor = "CLI2030101AA1",
                NombreReceptor = "Cliente Int 203",
                MontoTotal = 2320m,
                UuidSat = "UUID-REP-INT-203",
                EstatusTimbrado = "Timbrado"
            };
            db.CfdiPaymentComplementReps.Add(rep);

            var vendorInv = new VendorPayableInvoice
            {
                CompanyId = CompanyOne,
                BeneficiaryId = 2302,
                VendorRfc = "PRV2030101BB2",
                VendorName = "Proveedor Int 203",
                InvoiceSeries = "VP",
                InvoiceFolio = "INT-203",
                UuidFiscal = "UUID-VP-INT-203",
                IssueDate = nowUtc,
                DueDate = nowUtc.AddDays(15),
                ReceptionDate = nowUtc,
                Currency = "MXN",
                Subtotal = 1000m,
                TaxIva = 160m,
                TotalAmount = 1160m,
                CurrentBalance = 1160m,
                PaidAmount = 0m,
                Status = "REGISTERED",
                HasPdf = true,
                HasXml = true,
                CreatedBy = "admin"
            };
            db.VendorPayableInvoices.Add(vendorInv);

            var receipt = new ExtraordinaryPayrollReceiptRecord
            {
                CompanyId = CompanyOne,
                ReceiptFolio = "REC-INT-203",
                EmployeeId = 2303,
                EmployeeName = "Operador Ext Int 203",
                EmployeeNumber = "EMP-INT-203",
                IssueDate = nowUtc,
                TotalPerceptions = 1500m,
                TotalDeductions = 100m,
                NetAmount = 1400m,
                ReasonDescription = "Gasto extraordinario integracion",
                Status = "PENDING_AUTHORIZATION",
                CreatedBy = "admin"
            };
            db.ExtraordinaryPayrollReceiptRecords.Add(receipt);

            var master = new ExtraordinaryExpenseReceiptMaster
            {
                CompanyId = CompanyOne,
                ReceiptFolio = "GER-INT-203",
                ReceiptDateUtc = nowUtc,
                DriverEmployeeId = 2304,
                DriverFullName = "Chofer Gastos Int 203",
                TractorUnitCode = "TR-INT-203",
                TripFolio = "VJ-INT-203",
                SubtotalAmountMxn = 600m,
                TaxesAmountMxn = 96m,
                TotalAmountMxn = 696m,
                Status = "PENDIENTE",
                CreatedBy = "admin"
            };
            db.ExtraordinaryExpenseReceiptMasters.Add(master);

            db.DriverMedicalExams.Add(new DriverMedicalExam
            {
                CompanyId = CompanyOne,
                EmployeeId = 2305,
                EmployeeFullName = "Operador Med Int 203",
                Age = 39,
                ExamDateUtc = nowUtc,
                ExamFolio = "MED-INT-203",
                MedicalFitnessResult = MedicalFitnessStatus.FitForDuty,
                ClinicalObservations = "Apto integracion"
            });

            await db.SaveChangesAsync();
            repId = rep.Id;
            vendorInvId = vendorInv.Id;
            receiptId = receipt.Id;
            masterId = master.Id;
        }

        // L1100 & L1101
        (await _client.GetAsync($"/api/v1/customer-payment-applications/legacy/paid-invoices-vs-rep-report?companyId={CompanyOne}&folio=INT-203")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/customer-payment-applications/legacy/client-payments-rep-report?companyId={CompanyOne}&invoiceFolio=INT-203")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/customer-payment-applications/legacy/client-payments-rep-report/cancel?companyId={CompanyOne}", new CancelClientPaymentRepLegacyRequest(CompanyOne, repId, "03"))).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1102
        (await _client.GetAsync($"/api/v1/accounts-payable/invoices/legacy/vendor-invoices-compliance-report?companyId={CompanyOne}&folio=INT-203")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/vendor-invoices-compliance-report/toggle-applicable?companyId={CompanyOne}", new ToggleVendorInvoiceApplicableLegacyRequest(CompanyOne, vendorInvId, true))).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1103 & L1104
        (await _client.GetAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-receipts-stamping-report?companyId={CompanyOne}&folio=REC-INT-203")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-receipts-stamping-report/stamp-or-cancel?companyId={CompanyOne}", new StampOrCancelExtraordinaryReceiptLegacyRequest(CompanyOne, receiptId, false))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-expenses-report?companyId={CompanyOne}&driverName=Chofer")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/extraordinary-expenses/legacy/extraordinary-expenses-report/{masterId}/sign?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1105
        (await _client.GetAsync($"/api/v1/occupational-health/legacy/medical-history-report?companyId={CompanyOne}&operatorName=Operador")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
