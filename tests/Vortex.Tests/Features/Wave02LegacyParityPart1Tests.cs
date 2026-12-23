using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.GeneralLedger.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Features.SubcontractorCarriers.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave02LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave02Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1130_L1131_L1132_FreightOrdersBillingReports_ShouldQueryLinkReleaseAndRecalculateVat()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var order1 = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-W2-1", AssignmentOrderId = 501, AssignmentOrderFolio = "BIT-W2-1", CustomerId = 10, CustomerName = "Cliente Alfa", Status = FreightOrderStatus.EntregadoPendienteFacturar, CustomerPurchaseOrder = string.Empty, FreightRateAmount = 0m, VatPercentage = 16m, VatRetentionPercentage = 4m, TotalAmount = 0m, OrderDateUtc = now, CreatedBy = "seed" };
        var inv1 = new FreightInvoice { CompanyId = CompanyOne, Serie = "FA", Folio = "FA-W2-1", CustomerId = 10, CustomerName = "Cliente Alfa", CustomerRfc = "XAXX010101000", FiscalUuid = "UUID-W2-1", Status = FreightInvoiceStatus.Stamped, TimbradoAtUtc = now, TotalAmount = 11200m, CreatedBy = "seed" };
        var cp1 = new CartaPorte31Comprobante { CompanyId = CompanyOne, Serie = "CP", Folio = "CP-W2-1", AssignmentOrderId = 501, AssignmentOrderFolio = "BIT-W2-1", CustomerId = 10, CustomerLegalName = "Cliente Alfa", Status = CartaPorte31Status.Borrador, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order1);
        ctx.FreightInvoices.Add(inv1);
        ctx.CartaPorteComprobantes.Add(cp1);
        await ctx.SaveChangesAsync();

        var svc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());

        (await svc.QueryUnlinkedInvoiceOrdersWave02Async(CompanyOne)).Value!.TotalCount.Should().Be(1);
        (await svc.QueryDispatchedOrdersWithoutPoWave02Async(CompanyOne)).Value!.TotalCount.Should().Be(1);
        (await svc.QueryOrdersWithoutInvoicedAmountsWave02Async(CompanyOne)).Value!.TotalCount.Should().Be(1);

        var upd = await svc.UpdateOrderInvoicedAmountWave02Async(CompanyOne, new UpdateOrderInvoicedAmountWave02Request(order1.Id, 10000m, "tester"));
        upd.IsSuccess.Should().BeTrue();
        upd.Value!.Message.Should().Be("El pedido se actualizo correctamente");
        upd.Value.VatAmount.Should().Be(1600m);
        upd.Value.VatRetentionAmount.Should().Be(400m);
        upd.Value.TotalAmount.Should().Be(11200m);

        var link = await svc.LinkOrderToInvoiceWave02Async(CompanyOne, new LinkOrderToInvoiceWave02Request(order1.Id, inv1.Id, "tester"));
        link.IsSuccess.Should().BeTrue();
        link.Value!.Message.Should().Be("El pedido se ha ligado correctamente");

        var rel = await svc.ReleaseOrderCartaPorteWave02Async(CompanyOne, new ReleaseOrderCartaPorteWave02Request(order1.Id, cp1.Id, "tester"));
        rel.IsSuccess.Should().BeTrue();
        rel.Value!.Message.Should().Be("La CartaPorte se ha liberado correctamente");
        rel.Value.ReleasedCount.Should().Be(1);
    }

    [Fact]
    public async Task L1133_SubcontractorCarrierOrders_ShouldEnforceGuardsRelateAuthorizeAndCancel()
    {
        await using var ctx = CreateDbContext();
        var carrier = new SubcontractorCarrier { CompanyId = CompanyOne, Code = "TR-01", LegalName = "Transportes Beta SA", Rfc = "TBE010101AAA", SctPermitNumber = "SCT-1", Status = SubcontractorCarrierStatus.Active, SecurityHashSha256 = new string('A', 64), CreatedBy = "seed" };
        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-CAR-1", OriginLocationName = "MTY", DestinationLocationName = "GDL", TotalAmount = 10000m, CreatedBy = "seed" };
        ctx.SubcontractorCarriers.Add(carrier);
        ctx.CustomerFreightOrders.Add(order);
        await ctx.SaveChangesAsync();

        var svc = new SubcontractorCarrierService(
            ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<SubcontractorCarrierService>.Instance,
            Mock.Of<IValidator<CreateSubcontractorCarrierRequest>>(), Mock.Of<IValidator<UpdateSubcontractorCarrierRequest>>(),
            Mock.Of<IValidator<CreateSubcontractorBankAccountRequest>>(), Mock.Of<IValidator<AssignSubcontractorVehicleRequest>>(),
            Mock.Of<IValidator<CreateSubcontractorTripAgreementRequest>>(), Mock.Of<IValidator<RequestSubcontractorAdvanceRequest>>(),
            Mock.Of<IValidator<ReconcileTripInvoiceRequest>>());

        (await svc.RelateOrderCarrierWave02Async(CompanyOne, new RelateOrderCarrierWave02Request(order.Id, 0, 5000m))).Error
            .Should().Be("Para relacionar, debe de seleccionar primero un transportista.");
        (await svc.RelateOrderCarrierWave02Async(CompanyOne, new RelateOrderCarrierWave02Request(order.Id, carrier.Id, 0m))).Error
            .Should().Be("Para relacionar, debe de agregar un importe mayor a cero.");

        var rel = await svc.RelateOrderCarrierWave02Async(CompanyOne, new RelateOrderCarrierWave02Request(order.Id, carrier.Id, 5000m));
        rel.IsSuccess.Should().BeTrue();
        rel.Value!.TotalAgreedAmount.Should().Be(5600m);

        var auth = await svc.AuthorizeCarrierOrderWave02Async(CompanyOne, rel.Value.AgreementId, "tester");
        auth.IsSuccess.Should().BeTrue();
        auth.Value!.Status.Should().Be("Authorized");

        var cancel = await svc.CancelCarrierOrderWave02Async(CompanyOne, rel.Value.AgreementId, "tester");
        cancel.IsSuccess.Should().BeTrue();
        cancel.Value!.Status.Should().Be("Cancelled");
        (await svc.QueryCarrierOrdersReportWave02Async(CompanyOne, carrier.Id)).Value!.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task L1134_L1144_DiotPreliminaryAndAccountingPeriodsAdmin_ShouldValidateAndCalculate()
    {
        await using var ctx = CreateDbContext();
        var badRec = new DiotVendorOperationRecord { CompanyId = CompanyOne, FiscalYear = 2026, FiscalMonth = 3, VendorId = 1, VendorName = "Prov Sin RFC", VendorRfc = "ABC", BasePaidAt16Vat = 1000m, TotalPaidAmount = 1160m, CreatedBy = "seed" };
        ctx.DiotVendorOperationRecords.Add(badRec);
        ctx.AccountingPeriods.Add(new AccountingPeriod { CompanyId = CompanyOne, FiscalYear = 2026, PeriodNumber = 3, StartDateUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), EndDateUtc = new DateTime(2026, 3, 31, 0, 0, 0, DateTimeKind.Utc), Status = "ABIERTO" });
        await ctx.SaveChangesAsync();

        var svc = new GeneralLedgerService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateJournalEntryCommand>>(),
            Mock.Of<IValidator<ApplyJournalEntryCommand>>(), Mock.Of<IValidator<CancelJournalEntryCommand>>(),
            Mock.Of<IValidator<CreateAccountingAccountCommand>>(), Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(),
            Mock.Of<IValidator<GenerateDiotLayoutCommand>>());

        (await svc.QueryDiotPreliminaryWave02Async(CompanyOne, null, 3)).Error.Should().Be("Debe seleccionar un año para la consulta");
        (await svc.QueryDiotPreliminaryWave02Async(CompanyOne, 2026, null)).Error.Should().Be("Debe seleccionar un mes para la consulta");
        (await svc.QueryDiotPreliminaryWave02Async(CompanyOne, 2026, 3)).Value!.InconsistencyCount.Should().Be(1);

        var blocked = await svc.ExportDiotBatchLayoutWave02Async(CompanyOne, new ExportDiotBatchLayoutWave02Request(2026, 3));
        blocked.Error.Should().Be("Existe una inconsistencia en la información. Favor de Revisar los datos y completar los campos faltantes");

        badRec.VendorRfc = "PROV850101ABC";
        await ctx.SaveChangesAsync();

        var exported = await svc.ExportDiotBatchLayoutWave02Async(CompanyOne, new ExportDiotBatchLayoutWave02Request(2026, 3, PerformedBy: "tester"));
        exported.IsSuccess.Should().BeTrue();
        exported.Value!.FileName.Should().Be("BATCH_DIOT.txt");
        exported.Value.LayoutContent.Should().Contain("04|85|PROV850101ABC||Prov Sin RFC|1000|");

        (await svc.ListAccountingPeriodsAdminLegacyAsync(CompanyOne, 2026)).Value!.Rows.Count.Should().Be(1);
    }

    [Fact]
    public async Task L1135_L1136_L1137_L1138_L1143_SavingsPayrollAndTreasuryReports_ShouldMatchLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        ctx.SavingsLoans.Add(new SavingsLoan { CompanyId = CompanyOne, LoanFolio = "PREST-W2-1", SavingsAccountId = 1, EmployeeId = 20, EmployeeFullName = "Luis Herrera", LoanType = "ORDINARIO", DeductionPeriodicity = "SEMANAL", PrincipalAmount = 4000m, TotalAmountPayable = 4400m, TotalAmountPaid = 1400m, InstallmentAmount = 440m, TermInstallmentsCount = 10, LoanDateUtc = now, MaturityDateUtc = now.AddMonths(3), Status = "ACTIVO", CreatedBy = "seed" });
        ctx.AnnualBonusCalculations.Add(new AnnualBonusCalculation { CompanyId = CompanyOne, FiscalYear = 2026, EmployeeId = 20, EmployeeNumber = "EMP-20", EmployeeFullName = "Luis Herrera", GrossBonusAmount = 6000m, ExemptBonusAmount = 3000m, TaxableBonusAmount = 3000m, IsrWithholdingAmount = 400m, NetBonusAmountToPay = 5600m, Status = "CALCULADO", CreatedBy = "seed" });
        var period = new PayrollPeriod { CompanyId = CompanyOne, Code = "SEM-01", PeriodType = "SEMANAL", FiscalYear = 2026, PeriodNumber = 1, StartDate = now.AddDays(-7), EndDate = now, PaymentDate = now, Status = "ABIERTO", CreatedBy = "seed" };
        ctx.PayrollPeriods.Add(period);
        await ctx.SaveChangesAsync();

        var receipt = new PayrollReceipt { CompanyId = CompanyOne, PayrollPeriodId = period.Id, EmployeeId = 20, EmployeeNumber = "EMP-20", EmployeeName = "Luis Herrera", Department = "LOGISTICA", Series = "NOM", Folio = "REC-W2-1", ReceiptDate = now, NetPay = 3500m, Status = "PENDIENTE", CreatedBy = "seed" };
        ctx.PayrollReceipts.Add(receipt);
        var inv = new FreightInvoice { CompanyId = CompanyOne, Folio = "FAC-W2-9", CustomerId = 1, CustomerName = "Cliente Delta", TotalAmount = 5000m, Status = FreightInvoiceStatus.Stamped, TimbradoAtUtc = now.AddDays(-45), CreatedAtUtc = now.AddDays(-45), CreatedBy = "seed" };
        ctx.FreightInvoices.Add(inv);
        await ctx.SaveChangesAsync();
        ctx.CustomerPaymentApplicationItemRecords.Add(new CustomerPaymentApplicationItemRecord { AplicacionId = 1, FacturaId = inv.Id, SerieDR = "FA", FolioDR = inv.Folio, UuidFactura = "U1", MonedaDR = "MXN", ImpPagado = 2000m, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var savSvc = new EmployeeSavingsService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateSavingsFundCycleDto>>(), Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(), Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(), Mock.Of<IValidator<CreateSavingsContributionDto>>(), Mock.Of<IValidator<RequestSavingsLoanDto>>(), Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(), Mock.Of<IValidator<DisburseSavingsLoanDto>>(), Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        var savRes = await savSvc.QuerySavingsFundLoansByFilterWave02Async(CompanyOne, "Luis");
        savRes.Value!.TotalRemainingBalance.Should().Be(3000m);

        var paySvc = new PayrollService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(), Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.QueryAguinaldoProvisionsWave02Async(CompanyOne, 2026)).Value!.TotalNet.Should().Be(5600m);
        (await paySvc.StampPayrollReceiptsWave02Async(CompanyOne, new StampPayrollReceiptsWave02Request([receipt.Id], "tester"))).Value!.Message.Should().Be("Recibo Generados.");
        (await paySvc.QueryStampedPayrollReceiptsWave02Async(CompanyOne, folio: "REC-W2-1")).Value!.Items[0].Status.Should().Be("TIMBRADO");

        var trSvc = new TreasuryService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance, Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(), Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.QueryRemittanceReportWave02Async(CompanyOne)).Value!.Message.Should().Be("No se encontraron registros.");
        var aging = await trSvc.QueryOverdueCollectedBalanceWave02Async(CompanyOne, now, 30);
        aging.Value!.TotalOutstanding.Should().Be(3000m);
        aging.Value.Items[0].AgingBucket.Should().Be("31-60");
    }

    [Fact]
    public async Task L1139_L1140_L1141_L1142_FleetWarehouseIncidentsAndRevolturas_ShouldAggregateAndStart()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        ctx.FuelLoads.Add(new FuelLoad { CompanyId = CompanyOne, Folio = "COMB-1", UnitEconomicNumber = "TR-100", Liters = 200m, PricePerLiter = 25m, LoadDateUtc = now, CreatedBy = "seed" });
        ctx.TripProfitabilities.Add(new TripProfitabilityAnalysis { CompanyId = CompanyOne, TripFolio = "VJ-100", TractorUnitCode = "TR-100", TotalDistanceKm = 700m, CreatedAtUtc = now, CreatedBy = "seed" });
        ctx.EmployeeWorkIncidents.Add(new EmployeeWorkIncident { CompanyId = CompanyOne, Folio = "INC-1", EmployeeId = 1, EmployeeNumber = "E1", EmployeeFullName = "Operador 1", IncidentTypeId = 1, IncidentTypeCode = "FALTA", IncidentTypeName = "Falta", IncidentDate = now, DaysCount = 2, Status = IncidentStatus.Aprobada, CreatedBy = "seed" });
        var disp = new WarehouseOutboundDispatch { CompanyId = CompanyOne, WarehouseStoreId = 1, DispatchFolio = "REQ-1", RequestedByEmployeeName = "Ana", VehicleEconomicNumber = "TR-100", DispatchDateUtc = now, TotalCostValue = 900m, Status = WarehouseDispatchStatus.Despachado, CreatedBy = "seed" };
        ctx.WarehouseOutboundDispatches.Add(disp);
        var formula = new IndustrialFormula { CompanyId = CompanyOne, Folio = "REV-1", Code = "R-01", Name = "Mezcla A", Quantity = 100m, Status = "PENDIENTE", StatusFormula = "PENDIENTE", CreatedAtUtc = now, CreatedBy = "seed" };
        ctx.IndustrialFormulas.Add(formula);
        await ctx.SaveChangesAsync();
        ctx.WarehouseOutboundItems.Add(new WarehouseOutboundItem { WarehouseOutboundDispatchId = disp.Id, ProductCode = "FIL-01", Description = "Filtro Aceite", QuantityDispatched = 2m });
        await ctx.SaveChangesAsync();

        var fleetSvc = new FleetMasterService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance, Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(), Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await fleetSvc.QueryKmYieldSummaryReportWave02Async(CompanyOne)).Value!.OverallKmPerLiter.Should().Be(3.5m);

        var vacSvc = new EmployeeVacationIncidentService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<EmployeeVacationIncidentService>.Instance, Mock.Of<IValidator<CreateOrUpdateVacationLeaveBalanceRequest>>(), Mock.Of<IValidator<CreateVacationLeaveRequestDto>>(), Mock.Of<IValidator<ApproveVacationLeaveRequestDto>>(), Mock.Of<IValidator<RejectVacationLeaveRequestDto>>(), Mock.Of<IValidator<CreateVacationNonTakenSettlementRequest>>(), Mock.Of<IValidator<CreateWorkIncidentTypeRequest>>(), Mock.Of<IValidator<CreateEmployeeWorkIncidentRequest>>(), Mock.Of<IValidator<CreateOfficialHolidayRequest>>());
        (await vacSvc.QueryDriverIncidentsSummaryWave02Async(CompanyOne)).Value!.TotalDays.Should().Be(2);

        var whSvc = new WarehouseInventoryService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await whSvc.QueryRequisitionsByUserWave02Async(CompanyOne, "SURTIDOS", articleSearch: "Filtro")).Value!.TotalCount.Should().Be(1);

        var revSvc = new IndustrialFormulasWarehouseService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await revSvc.StartRevolturaProcessWave02Async(CompanyOne, formula.Id, "tester")).Value!.StatusFormula.Should().Be("EN_PROCESO");
        (await revSvc.StartRevolturaProcessWave02Async(CompanyOne, formula.Id, "tester")).IsSuccess.Should().BeFalse();
    }
}
