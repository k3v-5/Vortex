using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01203LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01203_{Guid.NewGuid():N}")
            .Options);

    private static CustomerPaymentApplicationService CreateCustomerPaymentService(VortexDbContext ctx) => new(
        ctx,
        NullLogger<CustomerPaymentApplicationService>.Instance,
        Mock.Of<IValidator<RegisterCustomerBankDepositRequest>>(),
        Mock.Of<IValidator<ReconcileDepositSpeiRequest>>(),
        Mock.Of<IValidator<CreateCustomerPaymentApplicationRequest>>(),
        Mock.Of<IValidator<GeneratePaymentComplementRepRequest>>());

    private static VendorAccountsPayableMatchingService CreateApMatchingService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>());

    private static ExtraordinaryExpenseService CreateExtraordinaryService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        NullLogger<ExtraordinaryExpenseService>.Instance);

    private static OccupationalHealthService CreateOccupationalHealthService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateDriverMedicalExamDto>>(),
        Mock.Of<IValidator<AddMedicalExamCriterionDto>>(),
        Mock.Of<IValidator<CreateDrugAlcoholTestDto>>(),
        Mock.Of<IValidator<CreateOccupationalDisabilityDto>>(),
        Mock.Of<IValidator<AuthorizeDisabilityDto>>(),
        Mock.Of<IValidator<CreateFatigueAssessmentDto>>(),
        Mock.Of<IValidator<CreateConsultationPrescriptionDto>>());

    [Fact]
    public async Task L1100_L1101_PaidInvoicesAndClientPaymentsRep_ShouldFilterByRepAndCancelCorrectly()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var invWithRep = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "REP-2031",
            CustomerId = 301,
            CustomerName = "Cliente Con REP SA",
            CustomerRfc = "CCR010101AA1",
            Subtotal = 10000m,
            VatAmount = 1600m,
            TotalAmount = 11600m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "UUID-INV-2031"
        };
        var invNoRep = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "REP-2032",
            CustomerId = 302,
            CustomerName = "Cliente Sin REP SA",
            CustomerRfc = "CSR010101AA1",
            Subtotal = 5000m,
            VatAmount = 800m,
            TotalAmount = 5800m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "UUID-INV-2032"
        };
        ctx.FreightInvoices.AddRange(invWithRep, invNoRep);

        var dep = new CustomerBankDepositRecord
        {
            CompanyId = CompanyOne,
            Folio = "DEP-203",
            BeneficiarioId = 301,
            ClienteNombre = "Cliente Con REP SA",
            BancoNombre = "BBVA",
            FechaDeposito = nowUtc,
            ImporteTotal = 17400m,
            ImporteAplicado = 17400m,
            SaldoDisponible = 0m,
            Estatus = "Aplicado",
            CreatedBy = "seed"
        };
        ctx.CustomerBankDepositRecords.Add(dep);
        await ctx.SaveChangesAsync();

        var app1 = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            DepositoId = dep.Id,
            Folio = "APP-2031",
            BeneficiarioId = 301,
            ClienteNombre = "Cliente Con REP SA",
            FechaAplicacion = nowUtc,
            MontoTotalAplicado = 11600m,
            SaldoRestanteDeposito = 5800m,
            Estatus = "Aplicado",
            CreatedBy = "seed"
        };
        var app2 = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            DepositoId = dep.Id,
            Folio = "APP-2032",
            BeneficiarioId = 302,
            ClienteNombre = "Cliente Sin REP SA",
            FechaAplicacion = nowUtc,
            MontoTotalAplicado = 5800m,
            SaldoRestanteDeposito = 0m,
            Estatus = "Aplicado",
            CreatedBy = "seed"
        };
        ctx.CustomerPaymentApplicationRecords.AddRange(app1, app2);
        await ctx.SaveChangesAsync();

        ctx.CustomerPaymentApplicationItemRecords.AddRange(
            new CustomerPaymentApplicationItemRecord
            {
                AplicacionId = app1.Id,
                FacturaId = invWithRep.Id,
                SerieDR = "F",
                FolioDR = "REP-2031",
                UuidFactura = "UUID-INV-2031",
                ImpSaldoAnt = 11600m,
                ImpPagado = 11600m,
                ImpSaldoInsoluto = 0m,
                ImporteIva16 = 1600m,
                RetencionIva4 = 400m
            },
            new CustomerPaymentApplicationItemRecord
            {
                AplicacionId = app2.Id,
                FacturaId = invNoRep.Id,
                SerieDR = "F",
                FolioDR = "REP-2032",
                UuidFactura = "UUID-INV-2032",
                ImpSaldoAnt = 5800m,
                ImpPagado = 5800m,
                ImpSaldoInsoluto = 0m,
                ImporteIva16 = 800m,
                RetencionIva4 = 200m
            });

        var rep = new CfdiPaymentComplementRep
        {
            CompanyId = CompanyOne,
            AplicacionId = app1.Id,
            Folio = "CP-2031",
            RfcEmisor = "VTX010101VTX",
            NombreEmisor = "Vortex Logistics",
            RfcReceptor = "CCR010101AA1",
            NombreReceptor = "Cliente Con REP SA",
            MontoTotal = 11600m,
            UuidSat = "UUID-CP-2031",
            EstatusTimbrado = "Timbrado"
        };
        ctx.CfdiPaymentComplementReps.Add(rep);
        await ctx.SaveChangesAsync();

        var svc = CreateCustomerPaymentService(ctx);

        var allPaid = await svc.QueryPaidInvoicesVsRepReportLegacyAsync(CompanyOne, complementStatusFilter: -1);
        allPaid.IsSuccess.Should().BeTrue();
        allPaid.Value!.RowCount.Should().Be(2);
        allPaid.Value.WithRepCount.Should().Be(1);
        allPaid.Value.PendingRepCount.Should().Be(1);
        allPaid.Value.TotalPaidAmount.Should().Be(17400m);

        var pendingOnly = await svc.QueryPaidInvoicesVsRepReportLegacyAsync(CompanyOne, complementStatusFilter: 0);
        pendingOnly.Value!.Items.Should().ContainSingle(i => i.Folio == "REP-2032" && !i.HasPaymentComplementRep);

        var clientRepReport = await svc.QueryClientPaymentsRepReportLegacyAsync(CompanyOne, statusFilter: 1);
        clientRepReport.IsSuccess.Should().BeTrue();
        clientRepReport.Value!.RowCount.Should().Be(1);
        clientRepReport.Value.SumAmountPaid.Should().Be(11600m);
        clientRepReport.Value.SumPaidVat.Should().Be(1600m);

        var invalidCancel = await svc.CancelClientPaymentRepLegacyAsync(new CancelClientPaymentRepLegacyRequest(CompanyOne, 0));
        invalidCancel.IsSuccess.Should().BeFalse();
        invalidCancel.Error.Should().Be("¡Para Cancelar timbrado es necesario seleccionar por lo menos un Complemento de Pago!");

        var cancelRes = await svc.CancelClientPaymentRepLegacyAsync(new CancelClientPaymentRepLegacyRequest(CompanyOne, rep.Id, "02", "admin"));
        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value!.ResultingStatus.Should().Be("Cancelado");

        var canceledFilter = await svc.QueryClientPaymentsRepReportLegacyAsync(CompanyOne, statusFilter: 3);
        canceledFilter.Value!.Items.Should().ContainSingle(i => i.ComplementRepId == rep.Id);
    }

    [Fact]
    public async Task L1102_VendorInvoicesComplianceReport_ShouldFilterAndToggleApplicableStatus()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var inv = new VendorPayableInvoice
        {
            CompanyId = CompanyOne,
            BeneficiaryId = 310,
            VendorRfc = "PRV2030101AA1",
            VendorName = "Proveedor Cumplimiento 203",
            InvoiceSeries = "VP",
            InvoiceFolio = "2031",
            UuidFiscal = "UUID-VP-2031",
            IssueDate = nowUtc,
            DueDate = nowUtc.AddDays(15),
            ReceptionDate = nowUtc,
            Currency = "MXN",
            Subtotal = 3000m,
            TaxIva = 480m,
            TotalAmount = 3480m,
            CurrentBalance = 3480m,
            PaidAmount = 0m,
            Status = "REGISTERED",
            HasPdf = true,
            HasXml = true,
            CreatedBy = "seed"
        };
        ctx.VendorPayableInvoices.Add(inv);
        await ctx.SaveChangesAsync();

        var svc = CreateApMatchingService(ctx);
        var report = await svc.QueryVendorInvoicesComplianceReportLegacyAsync(CompanyOne, hasPdf: true, vendorName: "Cumplimiento");
        report.IsSuccess.Should().BeTrue();
        report.Value!.RowCount.Should().Be(1);
        report.Value.TotalAmountMxn.Should().Be(3480m);

        var markNoApply = await svc.ToggleVendorInvoiceApplicableStatusLegacyAsync(new ToggleVendorInvoiceApplicableLegacyRequest(CompanyOne, inv.Id, true, "admin"));
        markNoApply.IsSuccess.Should().BeTrue();
        markNoApply.Value!.ResultingStatus.Should().Be("NO_APLICA");
        markNoApply.Value.Message.Should().Be("La Factura No Aplica");

        var activate = await svc.ToggleVendorInvoiceApplicableStatusLegacyAsync(new ToggleVendorInvoiceApplicableLegacyRequest(CompanyOne, inv.Id, false, "admin"));
        activate.IsSuccess.Should().BeTrue();
        activate.Value!.ResultingStatus.Should().Be("REGISTERED");
        activate.Value.Message.Should().Be("El Registro fue activado");
    }

    [Fact]
    public async Task L1103_L1104_ExtraordinaryStampingAndExpensesReport_ShouldStampSignAndValidate()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var receipt = new ExtraordinaryPayrollReceiptRecord
        {
            CompanyId = CompanyOne,
            ReceiptFolio = "REC-203-01",
            EmployeeId = 320,
            EmployeeName = "Operador Nomina Ext 203",
            EmployeeNumber = "EMP-203",
            IssueDate = nowUtc,
            TotalPerceptions = 2500m,
            TotalDeductions = 250m,
            NetAmount = 2250m,
            ReasonDescription = "Maniobra extraordinaria puerto",
            Status = "PENDING_AUTHORIZATION",
            CreatedBy = "seed"
        };
        ctx.ExtraordinaryPayrollReceiptRecords.Add(receipt);

        var master = new ExtraordinaryExpenseReceiptMaster
        {
            CompanyId = CompanyOne,
            ReceiptFolio = "GER-203-01",
            ReceiptDateUtc = nowUtc,
            DriverEmployeeId = 321,
            DriverFullName = "Chofer Gastos 203",
            TractorUnitCode = "TR-203",
            TripFolio = "VJ-203",
            SubtotalAmountMxn = 1000m,
            TaxesAmountMxn = 160m,
            TotalAmountMxn = 1160m,
            Status = "PENDIENTE",
            CreatedBy = "operador203"
        };
        ctx.ExtraordinaryExpenseReceiptMasters.Add(master);
        await ctx.SaveChangesAsync();

        var svc = CreateExtraordinaryService(ctx);

        var badStamp = await svc.StampOrCancelExtraordinaryPayrollReceiptLegacyAsync(new StampOrCancelExtraordinaryReceiptLegacyRequest(CompanyOne, 0));
        badStamp.IsSuccess.Should().BeFalse();
        badStamp.Error.Should().Be("Seleccione al menos una liquidación para continuar");

        var stampRes = await svc.StampOrCancelExtraordinaryPayrollReceiptLegacyAsync(new StampOrCancelExtraordinaryReceiptLegacyRequest(CompanyOne, receipt.Id, false, "admin"));
        stampRes.IsSuccess.Should().BeTrue();
        stampRes.Value!.Status.Should().Be("STAMPED");
        stampRes.Value.CfdiUuid.Should().NotBeNullOrWhiteSpace();

        var stampingReport = await svc.QueryExtraordinaryReceiptsStampingReportLegacyAsync(CompanyOne, folio: "REC-203");
        stampingReport.Value!.StampedCount.Should().Be(1);
        stampingReport.Value.TotalNetAmount.Should().Be(2250m);

        var expReport = await svc.QueryExtraordinaryExpensesReportLegacyAsync(CompanyOne, createdByUser: "operador203");
        expReport.Value!.RowCount.Should().Be(1);
        expReport.Value.GrandTotalAmountMxn.Should().Be(1160m);

        var signed = await svc.SignExtraordinaryExpenseReceiptLegacyAsync(CompanyOne, master.Id, "supervisor");
        signed.IsSuccess.Should().BeTrue();
        signed.Value!.Status.Should().Be("FIRMADO");
        signed.Value.DigitalSignatureSha256.Should().HaveLength(64);
    }

    [Fact]
    public async Task L1105_MedicalHistoryReport_ShouldCombineExamsAndHistoryAndFilterByAge()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.DriverMedicalExams.Add(new DriverMedicalExam
        {
            CompanyId = CompanyOne,
            EmployeeId = 330,
            EmployeeFullName = "Operador Medico 203",
            Age = 41,
            ExamDateUtc = nowUtc,
            ExamFolio = "MED-203-01",
            MedicalFitnessResult = MedicalFitnessStatus.FitForDuty,
            ClinicalObservations = "Apto sin restricciones"
        });
        ctx.EmployeeMedicalHistories.Add(new EmployeeMedicalHistoryRecord
        {
            CompanyId = CompanyOne,
            EmployeeId = 330,
            EmployeeName = "Operador Medico 203",
            ElaborationDateUtc = nowUtc,
            ElaborationTime = "10:15",
            Status = "COMPLETO",
            Notes = "Historia clinica inicial"
        });
        await ctx.SaveChangesAsync();

        var svc = CreateOccupationalHealthService(ctx);

        var combined = await svc.QueryMedicalHistoryReportLegacyAsync(CompanyOne, operatorName: "Operador Medico 203");
        combined.IsSuccess.Should().BeTrue();
        combined.Value!.RowCount.Should().Be(2);
        combined.Value.Items.Should().Contain(x => x.SourceKind == "EXAM");
        combined.Value.Items.Should().Contain(x => x.SourceKind == "HISTORY");

        var filteredByAge = await svc.QueryMedicalHistoryReportLegacyAsync(CompanyOne, operatorName: "Operador Medico 203", age: 41);
        filteredByAge.Value!.RowCount.Should().Be(1);
        filteredByAge.Value.Items.Should().OnlyContain(x => x.SourceKind == "EXAM" && x.Age == 41);
    }
}
