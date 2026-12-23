using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave01LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave01Part2_{Guid.NewGuid():N}")
            .Options);

    private static EmployeeService CreateEmployeeService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IValidator<CreateEmployeeRequest>>(),
        Mock.Of<IValidator<UpdateEmployeeRequest>>(),
        Mock.Of<IValidator<AddEmployeeIncidentRequest>>(),
        Mock.Of<IValidator<CalculatePayrollRequest>>());

    [Fact]
    public async Task L1119_To_L1122_L1125_L1126_PayrollConceptDeductionIntegrationTaxOrigin_ShouldMatchLegacy()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var period = new PayrollPeriod { CompanyId = CompanyOne, Code = "SEM-22", PeriodType = "SEMANAL", FiscalYear = nowUtc.Year, PeriodNumber = 22, StartDate = nowUtc.AddDays(-7), EndDate = nowUtc, PaymentDate = nowUtc, Status = "TIMBRADO", CreatedBy = "seed" };
        ctx.PayrollPeriods.Add(period);
        await ctx.SaveChangesAsync();

        var receipt = new PayrollReceipt { CompanyId = CompanyOne, PayrollPeriodId = period.Id, EmployeeId = 710, EmployeeNumber = "EMP-710", EmployeeName = "Operador Fiscal 710", Folio = "REC-710", ReceiptDate = nowUtc, NetPay = 4500m, PaymentReference = "TOK-W01", Status = "TIMBRADO", CreatedBy = "seed" };
        ctx.PayrollReceipts.Add(receipt);
        await ctx.SaveChangesAsync();

        ctx.PayrollReceiptItems.Add(new PayrollReceiptItem { CompanyId = CompanyOne, PayrollReceiptId = receipt.Id, ItemType = "PERCEPCION", ConceptCode = "P001", SatCode = "001", Description = "Sueldo", Amount = 5000m, TaxedAmount = 5000m, ExemptAmount = 0m, CreatedBy = "seed" });
        ctx.EmployeeLoans.Add(new EmployeeLoan { CompanyId = CompanyOne, EmployeeId = 710, EmployeeNumber = "EMP-710", EmployeeName = "Operador Fiscal 710", Folio = "PREST-710", LoanType = "Descuento Uniforme", RequestDate = nowUtc, PrincipalAmount = 2000m, InstallmentAmount = 200m, TotalRepaid = 600m, RemainingBalance = 1400m, Status = "ACTIVO", AuthorizedBy = "RH", CreatedBy = "seed" });
        ctx.DriverPayrollSettlements.Add(new DriverPayrollSettlement { CompanyId = CompanyOne, SettlementFolio = "LIQ-710", PeriodNumber = 22, DriverEmployeeId = 710, DriverFullName = "Operador Fiscal 710", DriverRfc = "OPF7100101AA1", SettlementDateUtc = nowUtc, TotalPerceptions = 9000m, TotalDeductions = 1200m, TaxWithholdings = 900m, NetFiscalAmount = 6500m, NetNonFiscalAmount = 1300m, NetPayableAmount = 7800m, BankLayoutToken = "TOK-W01", Status = DriverPayrollSettlementStatus.Authorized });
        await ctx.SaveChangesAsync();

        var empSvc = CreateEmployeeService(ctx);

        (await empSvc.QueryPayrollConceptsReportLegacyAsync(CompanyOne, conceptCode: "P001", fiscalOnly: true)).Value!.TotalTaxedMxn.Should().Be(5000m);
        (await empSvc.QueryPayrollScheduledDeductionsReportLegacyAsync(CompanyOne, employeeName: "Operador Fiscal")).Value!.TotalRemainingBalanceMxn.Should().Be(1400m);
        (await empSvc.QueryPayrollSettlementIntegrationReportLegacyAsync(CompanyOne, periodFrom: 22, periodTo: 22)).Value!.TotalNetPayableMxn.Should().Be(7800m);
        (await empSvc.QueryOperatorsByTaxTypeReportLegacyAsync(CompanyOne, deductionOrTaxFilter: "FISCAL")).Value!.TotalTaxWithholdingsMxn.Should().Be(900m);

        var origins = await empSvc.QueryReceiptsOriginReportLegacyAsync(CompanyOne, calculationToken: "TOK-W01");
        origins.Value!.RowCount.Should().Be(2);
        origins.Value.Items.Should().Contain(i => i.OriginKind == "NOMINA");
        origins.Value.Items.Should().Contain(i => i.OriginKind == "LIQUIDACION");
    }

    [Fact]
    public async Task L1123_L1124_DebitNotesClosedPeriodGuardAndCreditNotesRebuildPdf_ShouldEnforceLegacy()
    {
        await using var ctx = CreateDbContext();
        var closedMonth = new DateTime(2025, 11, 15, 12, 0, 0, DateTimeKind.Utc);
        var openMonth = new DateTime(2025, 12, 15, 12, 0, 0, DateTimeKind.Utc);

        ctx.GeneralLedgerPeriods.AddRange(
            new GeneralLedgerPeriod { CompanyId = CompanyOne, FiscalYear = 2025, FiscalMonth = 11, StartDate = new DateTime(2025, 11, 1, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2025, 11, 30, 0, 0, 0, DateTimeKind.Utc), Status = GeneralLedgerPeriodStatus.Closed, CreatedBy = "seed" },
            new GeneralLedgerPeriod { CompanyId = CompanyOne, FiscalYear = 2025, FiscalMonth = 12, StartDate = new DateTime(2025, 12, 1, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc), Status = GeneralLedgerPeriodStatus.Open, CreatedBy = "seed" });

        var dnClosed = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "NCAR", Folio = "101", TipoComprobante = "ND", RfcReceptor = "CLI010101AA1", RazonSocialReceptor = "Cliente Nota Cargo", Moneda = "MXN", Subtotal = 1000m, Total = 1160m, EstadoTimbrado = "Cancelado", FechaEmision = closedMonth };
        var dnOpen = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "NCAR", Folio = "102", TipoComprobante = "ND", RfcReceptor = "CLI010101AA1", RazonSocialReceptor = "Cliente Nota Cargo", Moneda = "MXN", Subtotal = 2000m, Total = 2320m, EstadoTimbrado = "Cancelado", FechaEmision = openMonth };
        ctx.CfdiBillingDocuments.AddRange(dnClosed, dnOpen);

        var cn = new CreditNote { CompanyId = CompanyOne, Serie = "NC", Folio = "W01", CustomerId = 801, CustomerName = "Cliente NC", CustomerRfc = "CNC010101AA1", Currency = "MXN", Subtotal = 500m, VatAmount = 80m, RetentionVatAmount = 20m, TotalAmount = 560m, AvailableBalance = 560m, FiscalUuid = "UUID-NC-W01", Status = CreditNoteStatus.Stamped, CreatedAtUtc = DateTime.UtcNow };
        ctx.CreditNotes.Add(cn);
        await ctx.SaveChangesAsync();

        var cfdiSvc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance, Mock.Of<ITenantPolicyProvider>());
        var queryDn = await cfdiSvc.QueryDebitNotesReportLegacyAsync(CompanyOne, startDateUtc: new DateTime(2025, 11, 1, 0, 0, 0, DateTimeKind.Utc), endDateUtc: new DateTime(2025, 12, 31, 0, 0, 0, DateTimeKind.Utc));
        queryDn.Value!.RowCount.Should().Be(2);

        var blocked = await cfdiSvc.RecoverCancelledDebitNotePolicyLegacyAsync(new RecoverCancelledDebitNotePolicyLegacyRequest(CompanyOne, dnClosed.Id, "admin"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.Error.Should().Be("El registro no fue Reactivado! verifique los periodos contables ");

        var recovered = await cfdiSvc.RecoverCancelledDebitNotePolicyLegacyAsync(new RecoverCancelledDebitNotePolicyLegacyRequest(CompanyOne, dnOpen.Id, "admin"));
        recovered.IsSuccess.Should().BeTrue();
        recovered.Value!.NewEstadoTimbrado.Should().Be("TimbradoSAT");

        var cnSvc = new CreditNoteAndRepService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CreditNoteAndRepService>.Instance);
        var cnReport = await cnSvc.QueryCreditNotesReportLegacyAsync(CompanyOne, folio: "W01");
        cnReport.Value!.SumTotalMxn.Should().Be(560m);

        var rebuilt = await cnSvc.RebuildCreditNotePdfManifestLegacyAsync(CompanyOne, cn.Id, "admin");
        rebuilt.IsSuccess.Should().BeTrue();
        rebuilt.Value!.FileName.Should().Be("NC-NC-W01.pdf");
    }

    [Fact]
    public async Task L1127_L1128_L1129_ClientPaymentsStampingApConfirmationsAndOrderDelay_ShouldMatchLegacy()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var dep = new CustomerBankDepositRecord { CompanyId = CompanyOne, Folio = "DEP-W01", BeneficiarioId = 901, ClienteNombre = "Cliente Pagos W01", BancoNombre = "BBVA", ReferenciaSpei = "SPEI-W01", FechaDeposito = nowUtc, ImporteTotal = 3480m, Estatus = "Aplicado", CreatedBy = "seed" };
        ctx.CustomerBankDepositRecords.Add(dep);
        await ctx.SaveChangesAsync();

        var app = new CustomerPaymentApplicationRecord { CompanyId = CompanyOne, DepositoId = dep.Id, Folio = "APP-W01", BeneficiarioId = 901, ClienteNombre = "Cliente Pagos W01", FechaAplicacion = nowUtc, MontoTotalAplicado = 3480m, Estatus = "Aplicado", CreatedBy = "seed" };
        ctx.CustomerPaymentApplicationRecords.Add(app);
        await ctx.SaveChangesAsync();

        var rep = new CfdiPaymentComplementRep { CompanyId = CompanyOne, AplicacionId = app.Id, Folio = "CP-W01", RfcEmisor = "VTX010101VTX", NombreEmisor = "Vortex Logistics", RfcReceptor = "CPW010101AA1", NombreReceptor = "Cliente Pagos W01", MontoTotal = 3480m, EstatusTimbrado = "Pendiente" };
        ctx.CfdiPaymentComplementReps.Add(rep);

        var vInv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 902, VendorRfc = "PRV010101AA1", VendorName = "Proveedor Confirma", InvoiceSeries = "P", InvoiceFolio = "902", IssueDate = nowUtc, DueDate = nowUtc.AddDays(10), ReceptionDate = nowUtc, Subtotal = 1000m, TaxIva = 160m, TotalAmount = 1160m, CurrentBalance = 0m, PaidAmount = 1160m, Status = "PAGADA", CreatedBy = "seed" };
        ctx.VendorPayableInvoices.Add(vInv);
        await ctx.SaveChangesAsync();

        ctx.VendorPayablePaymentApplications.Add(new VendorPayablePaymentApplication { CompanyId = CompanyOne, VendorPayableInvoiceId = vInv.Id, PaymentReference = "CONF-W01", TreasuryTransactionFolio = "TES-W01", PaymentDate = nowUtc, AppliedAmount = 1160m, AppliedAmountMxn = 1160m, Status = "CONFIRMADO", CreatedBy = "seed" });

        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-OP-W01", CustomerId = 903, CustomerName = "Cliente Op", OriginLocationName = "CDMX", DestinationLocationName = "GDL", AssignedTractorCode = "TR-903", OrderDateUtc = nowUtc, FreightRateAmount = 8000m, TotalAmount = 9280m, Status = FreightOrderStatus.EnTransito, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order);
        await ctx.SaveChangesAsync();

        var paySvc = new CustomerPaymentApplicationService(ctx, NullLogger<CustomerPaymentApplicationService>.Instance, Mock.Of<IValidator<RegisterCustomerBankDepositRequest>>(), Mock.Of<IValidator<ReconcileDepositSpeiRequest>>(), Mock.Of<IValidator<CreateCustomerPaymentApplicationRequest>>(), Mock.Of<IValidator<GeneratePaymentComplementRepRequest>>());
        var emptyStamp = await paySvc.ExecuteBatchClientPaymentRepActionLegacyAsync(new BatchClientPaymentRepActionLegacyRequest(CompanyOne, Array.Empty<int>(), "STAMP"));
        emptyStamp.IsSuccess.Should().BeFalse();
        emptyStamp.Error.Should().Be("¡Para timbrar es necesario seleccionar por lo menos un Complemento de Pago!");

        var stampOk = await paySvc.ExecuteBatchClientPaymentRepActionLegacyAsync(new BatchClientPaymentRepActionLegacyRequest(CompanyOne, new[] { rep.Id }, "STAMP", "admin"));
        stampOk.IsSuccess.Should().BeTrue();
        stampOk.Value!.Message.Should().Be("¡Proceso de Timbrado Completado! ");

        var listRep = await paySvc.QueryClientPaymentsStampingReportLegacyAsync(CompanyOne, reference: "SPEI-W01");
        listRep.Value!.TotalMontoMxn.Should().Be(3480m);

        var apSvc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());
        var apRes = await apSvc.QueryApPaymentConfirmationsReportLegacyAsync(CompanyOne, paymentReference: "CONF-W01");
        apRes.Value!.TotalAppliedMxn.Should().Be(1160m);

        var foSvc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());
        var obsRes = await foSvc.SaveOrderDelayObservationLegacyAsync(new SaveOrderDelayObservationLegacyRequest(CompanyOne, order.Id, "Retardo caseta Queretaro", "despacho"));
        obsRes.IsSuccess.Should().BeTrue();
        obsRes.Value!.Notes.Should().Be("Retardo caseta Queretaro");
    }
}
