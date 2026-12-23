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
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.GeneralLedger.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Application.Features.SubcontractorCarriers.Dtos;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave02EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave02EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        var gets = new[]
        {
            $"/api/v1/freight-orders/legacy/unlinked-invoice-orders-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/dispatched-without-po-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/orders-without-invoiced-amounts-report?companyId={CompanyOne}",
            $"/api/v1/subcontractor-carriers/legacy/carrier-orders-report?companyId={CompanyOne}",
            $"/api/v1/general-ledger/legacy/diot-preliminary-report?companyId={CompanyOne}&fiscalYear=2026&fiscalMonth=3",
            $"/api/v1/general-ledger/legacy/accounting-periods-admin?companyId={CompanyOne}",
            $"/api/v1/employee-savings/legacy/savings-fund-loans-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/aguinaldo-provisions-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/stamped-payroll-receipts-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-xml-stamping-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/workers-master-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/remittance-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/overdue-collected-balance-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/km-yield-summary-report?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/legacy/requisitions-by-user-report?companyId={CompanyOne}",
            $"/api/v1/employee-vacations/legacy/driver-incidents-summary-report?companyId={CompanyOne}",
            $"/api/v1/industrial-formulas-warehouse/legacy/revolturas-report?companyId={CompanyOne}",
            $"/api/v1/commercial-crm/legacy/followup-report?companyId={CompanyOne}",
            $"/api/v1/industrial-machinery/legacy/machinery-tracking-report?companyId={CompanyOne}",
            $"/api/v1/automated-reports-bi/legacy/generic-reports-runner/config?companyId={CompanyOne}&reportId=1",
            $"/api/v1/mobile-telephony/legacy/telephony-report?companyId={CompanyOne}",
            $"/api/v1/carta-porte/legacy/stamping-report?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/legacy/stamped-documents-report?companyId={CompanyOne}"
        };

        foreach (var route in gets)
            (await anon.GetAsync(route)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        (await anon.PostAsJsonAsync($"/api/v1/carta-porte/legacy/stamping-report/stamp?companyId={CompanyOne}", new StampCartaPorteOrdersWave02Request([1]))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/automated-reports-bi/legacy/ai-reports/query?companyId={CompanyOne}", new ExecuteAiReportQueryWave02Request("test"))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllWave02Screens()
    {
        int orderId;
        int invId;
        int cpId;
        int carrierId;
        int formulaId;
        int unitId;
        int maqOrderId;
        int repDefId;
        long cfdiDocId;
        var now = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-INT-W02", CustomerId = 3101, CustomerName = "Cliente Int W02", Status = FreightOrderStatus.EntregadoPendienteFacturar, FreightRateAmount = 0m, VatPercentage = 16m, VatRetentionPercentage = 4m, TotalAmount = 0m, OrderDateUtc = now, CreatedBy = "seed" };
            var maqOrder = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-MAQ-INT", CustomerId = 3102, CustomerName = "Cliente Maq Int", Status = FreightOrderStatus.EnTransito, FreightRateAmount = 5000m, OrderDateUtc = now, CreatedBy = "seed" };
            var inv = new FreightInvoice { CompanyId = CompanyOne, Serie = "FA", Folio = "FA-INT-W02", CustomerId = 3101, CustomerName = "Cliente Int W02", CustomerRfc = "XAXX010101000", FiscalUuid = "UUID-INT-W02", Status = FreightInvoiceStatus.Stamped, TimbradoAtUtc = now, TotalAmount = 11200m, CreatedBy = "seed" };
            var carrier = new SubcontractorCarrier { CompanyId = CompanyOne, Code = "TR-INT-W2", LegalName = "Transp Int W02 SA", Rfc = "TIW010101AAA", SctPermitNumber = "SCT-INT", Status = SubcontractorCarrierStatus.Active, SecurityHashSha256 = new string('C', 64), CreatedBy = "seed" };
            var cp = new CartaPorte31Comprobante { CompanyId = CompanyOne, Serie = "CP", Folio = "CP-INT-W02", AssignmentOrderFolio = "PED-INT-W02", CustomerId = 3101, CustomerLegalName = "Cliente Int W02", Status = CartaPorte31Status.Borrador, CreatedBy = "seed" };
            var formula = new IndustrialFormula { CompanyId = CompanyOne, Folio = "REV-INT-W2", Code = "R-INT", Name = "Mezcla Int", Quantity = 50m, Status = "PENDIENTE", StatusFormula = "PENDIENTE", CreatedAtUtc = now, CreatedBy = "seed" };
            var unit = new IndustrialMachineryUnit { CompanyId = CompanyOne, EconomicNumber = "MAQ-INT-01", MachineryType = "GRUA", HourlyRentalRate = 800m, CurrentHourMeter = 5m, Status = "ACTIVO", CreatedBy = "seed" };
            var repDef = new GenericReportDefinition { CompanyId = CompanyOne, Name = "REP_INT_W2", ReportTitle = "Reporte Int W2", ProcedureName = "stp_int", ParametersList = "Fecha:DATE", Status = "ACTIVO", CreatedBy = "seed" };
            var cfdiDoc = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "FA", Folio = "CFDI-W02", TipoComprobante = "I", RfcReceptor = "XAXX010101000", RazonSocialReceptor = "Cliente Int W02", FechaEmision = now, Total = 2320m, EstadoTimbrado = "Timbrado" };

            db.CustomerFreightOrders.AddRange(order, maqOrder);
            db.FreightInvoices.Add(inv);
            db.SubcontractorCarriers.Add(carrier);
            db.CartaPorteComprobantes.Add(cp);
            db.IndustrialFormulas.Add(formula);
            db.IndustrialMachineryUnits.Add(unit);
            db.GenericReportDefinitions.Add(repDef);
            db.CfdiBillingDocuments.Add(cfdiDoc);
            await db.SaveChangesAsync();

            db.FreightOrderItemProducts.Add(new FreightOrderItemProduct { FreightOrderId = order.Id, Description = "Tarima", Quantity = 5m, WeightKg = 250m, CreatedBy = "seed" });
            await db.SaveChangesAsync();

            orderId = order.Id;
            maqOrderId = maqOrder.Id;
            invId = inv.Id;
            carrierId = carrier.Id;
            cpId = cp.Id;
            formulaId = formula.Id;
            unitId = unit.Id;
            repDefId = repDef.Id;
            cfdiDocId = cfdiDoc.Id;
        }

        var gets = new[]
        {
            $"/api/v1/freight-orders/legacy/unlinked-invoice-orders-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/dispatched-without-po-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/orders-without-invoiced-amounts-report?companyId={CompanyOne}",
            $"/api/v1/subcontractor-carriers/legacy/carrier-orders-report?companyId={CompanyOne}",
            $"/api/v1/general-ledger/legacy/diot-preliminary-report?companyId={CompanyOne}&fiscalYear=2026&fiscalMonth=3",
            $"/api/v1/general-ledger/legacy/accounting-periods-admin?companyId={CompanyOne}",
            $"/api/v1/employee-savings/legacy/savings-fund-loans-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/aguinaldo-provisions-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/stamped-payroll-receipts-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-xml-stamping-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/workers-master-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/remittance-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/overdue-collected-balance-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/km-yield-summary-report?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/legacy/requisitions-by-user-report?companyId={CompanyOne}",
            $"/api/v1/employee-vacations/legacy/driver-incidents-summary-report?companyId={CompanyOne}",
            $"/api/v1/industrial-formulas-warehouse/legacy/revolturas-report?companyId={CompanyOne}",
            $"/api/v1/commercial-crm/legacy/followup-report?companyId={CompanyOne}",
            $"/api/v1/industrial-machinery/legacy/machinery-tracking-report?companyId={CompanyOne}",
            $"/api/v1/automated-reports-bi/legacy/generic-reports-runner/config?companyId={CompanyOne}&reportId={repDefId}",
            $"/api/v1/mobile-telephony/legacy/telephony-report?companyId={CompanyOne}",
            $"/api/v1/carta-porte/legacy/stamping-report?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/legacy/stamped-documents-report?companyId={CompanyOne}"
        };

        foreach (var route in gets)
            (await _client.GetAsync(route)).StatusCode.Should().Be(HttpStatusCode.OK, $"GET {route}");

        (await _client.PostAsJsonAsync($"/api/v1/freight-orders/legacy/orders-without-invoiced-amounts-report/update-amount?companyId={CompanyOne}", new UpdateOrderInvoicedAmountWave02Request(orderId, 10000m))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/freight-orders/legacy/unlinked-invoice-orders-report/link-invoice?companyId={CompanyOne}", new LinkOrderToInvoiceWave02Request(orderId, invId))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/subcontractor-carriers/legacy/carrier-orders-report/relate?companyId={CompanyOne}", new RelateOrderCarrierWave02Request(orderId, carrierId, 5000m))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/general-ledger/legacy/diot-preliminary-report/export-layout?companyId={CompanyOne}", new ExportDiotBatchLayoutWave02Request(2026, 3))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/industrial-formulas-warehouse/legacy/revolturas-report/{formulaId}/start?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/industrial-machinery/legacy/machinery-tracking-report/day-task?companyId={CompanyOne}", new SaveMachineryDayTaskWave02Request(unitId, maqOrderId, "T1", "Turno 1", now, 5m, 8m, 800m, 1, "Op Maq"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/industrial-machinery/legacy/machinery-tracking-report/operational-close?companyId={CompanyOne}", new MachineryOperationalCloseWave02Request(maqOrderId))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/industrial-machinery/legacy/machinery-tracking-report/reopen?companyId={CompanyOne}", new ReopenMachineryOrderWave02Request(maqOrderId))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/automated-reports-bi/legacy/generic-reports-runner/execute-and-chart?companyId={CompanyOne}", new ExecuteGenericReportChartWave02Request(repDefId, false))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/automated-reports-bi/legacy/ai-reports/query?companyId={CompanyOne}", new ExecuteAiReportQueryWave02Request("Cliente Int", "ORDERS"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/carta-porte/legacy/stamping-report/stamp?companyId={CompanyOne}", new StampCartaPorteOrdersWave02Request([orderId]))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/carta-porte/legacy/stamping-report/{cpId}/carrier-info?companyId={CompanyOne}", new UpdateCartaPorteCarrierInfoWave02Request("ABC123", "TPAF01", "SCT-99", "T3S2", "GNP", "POL-1"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/billing-cfdi/legacy/stamped-documents-report/export-package?companyId={CompanyOne}", new ExportStampedDocumentsPackageWave02Request([cfdiDocId]))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/billing-cfdi/legacy/stamped-documents-report/cancel?companyId={CompanyOne}", new CancelStampedInvoiceWave02Request(cfdiDocId))).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
