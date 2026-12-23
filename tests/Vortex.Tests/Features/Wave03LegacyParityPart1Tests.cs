using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave03LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave03Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1160_L1161_L1175_L1187_PayrollWorkersCoverKardexRetroAndSeveranceToolReturn_ShouldMatchRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var emp = new Employee(0, CompanyOne, "EMP-W3-1", "Roberto", null, "Diaz", "Cruz", "DICR850101AAA", "DICR850101HDFNZL01", "OPERADOR", "rdiaz@vortex.mx", "5551112233");
        ctx.Employees.Add(emp);
        await ctx.SaveChangesAsync();

        ctx.EmployeeEmployments.Add(new EmployeeEmployment(emp.Id, now.AddYears(-2), "TRAFICO", "OPERADOR", "PLANTA", "DIURNO", "SEMANAL", 450m, 13500m, 3150m, 2m, "BBVA", "0101", "012180000101010101"));
        ctx.EmployeeSocialSecurities.Add(new EmployeeSocialSecurity(emp.Id, "99887766554", 470m, 470m, null, 0m, "605", "64000"));
        ctx.FixedAssets.Add(new FixedAsset { CompanyId = CompanyOne, AssetCode = "FA-1", Description = "Tracto", CurrentBookValue = 250000m, CreatedBy = "seed" });
        var period = new PayrollPeriod { CompanyId = CompanyOne, Code = "SEM-W3", PeriodType = "SEMANAL", FiscalYear = now.Year, PeriodNumber = 2, StartDate = now.AddDays(-7), EndDate = now, PaymentDate = now, Status = "ABIERTO", CreatedBy = "seed" };
        ctx.PayrollPeriods.Add(period);
        await ctx.SaveChangesAsync();

        ctx.PayrollReceipts.Add(new PayrollReceipt { CompanyId = CompanyOne, PayrollPeriodId = period.Id, EmployeeId = emp.Id, EmployeeNumber = emp.EmployeeNumber, EmployeeName = emp.FullName, Department = "TRAFICO", ReceiptDate = now, TotalPerceptions = 4000m, NetPay = 3600m, Status = "TIMBRADO", CreatedBy = "seed" });
        var loan = new AssignedToolLoanRecord { CompanyId = CompanyOne, WorkerId = emp.Id, WorkerName = emp.FullName, WarehouseId = 1, ToolId = 5, ToolName = "Llave Torque", BitacoraFolio = "BIT-W3-1", LoanDateUtc = now, AssignedQty = 2m, PendingReturnQty = 2m, CreatedBy = "seed" };
        ctx.AssignedToolLoanRecords.Add(loan);
        await ctx.SaveChangesAsync();

        var paySvc = new PayrollService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(), Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

        (await paySvc.QueryWorkersCoverReportWave03Async(CompanyOne, fullName: "Roberto")).Value!.TotalCount.Should().Be(1);
        (await paySvc.ExportWorkersCoverWave03Async(CompanyOne, new ExportWorkersCoverWave03Request([]))).Error.Should().Be("No se selecciono ningun trabajador.");
        (await paySvc.ExportWorkersCoverWave03Async(CompanyOne, new ExportWorkersCoverWave03Request([emp.Id]))).Value!.SelectedCount.Should().Be(1);
        (await paySvc.QueryWorkersKardexReportWave03Async(CompanyOne)).Value!.Items[0].TotalNetPaid.Should().Be(3600m);
        (await paySvc.QueryRetroactiveReportWave03Async(CompanyOne, now.Year)).Value!.Items[0].TotalAssetsBookValue.Should().Be(250000m);

        (await paySvc.ReturnSeveranceToolWave03Async(CompanyOne, new ReturnSeveranceToolWave03Request(loan.Id, 5m))).Error
            .Should().Be("Cantidad a ingresar en el almacén no es correcta");
        var ret = await paySvc.ReturnSeveranceToolWave03Async(CompanyOne, new ReturnSeveranceToolWave03Request(loan.Id, 1m, "tester"));
        ret.Value!.RemainingPendingQty.Should().Be(1m);
        ret.Value.Message.Should().Be("El registro de la herramienta actualizo correctamente");
    }

    [Fact]
    public async Task L1162_To_L1167_L1174_L1181_TreasuryFleetRoutes_ShouldFilterCancelAndComputeBalances()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var bank = new BankAccount(0, CompanyOne, "BBVA", "112233", "012180001122334455", "TRASP");
        ctx.BankAccounts.Add(bank);
        var unit = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-W3-01", Vin = "VINW30001", Plate = "PLW301", Brand = "Kenworth", ModelYear = 2024, UnitType = "TRACTO", Status = "ACTIVO", CreatedBy = "seed" };
        ctx.Units.Add(unit);
        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-W3-01", CustomerName = "Cliente Ruta", OriginLocationName = "MTY", DestinationLocationName = "Laredo", FreightRateAmount = 0m, TotalAmount = 0m, Status = FreightOrderStatus.EnTransito, OrderDateUtc = now, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order);
        var inv = new FreightInvoice { CompanyId = CompanyOne, Serie = "FA", Folio = "LIT-1", CustomerId = 1, CustomerName = "Cliente Litigio", TotalAmount = 10000m, Status = FreightInvoiceStatus.Stamped, CreatedBy = "seed" };
        ctx.FreightInvoices.Add(inv);
        var route = new MasterRoute { CompanyId = CompanyOne, RouteCode = "RT-1", RouteName = "MTY-NL", OriginLocationName = "MTY", DestinationLocationName = "Nuevo Laredo", TotalDistanceKm = 220m, IsActive = true, CreatedBy = "seed" };
        ctx.MasterRoutes.Add(route);
        await ctx.SaveChangesAsync();

        var mov = new BankMovement(0, CompanyOne, bank.Id, "TR-01", "TRASPASO", "TRASPASO", 8000m, "Traspaso cuentas", "REF-TR-1");
        ctx.BankMovements.Add(mov);
        ctx.CustomerPaymentApplicationItemRecords.Add(new CustomerPaymentApplicationItemRecord { AplicacionId = 1, FacturaId = inv.Id, SerieDR = "FA", FolioDR = "LIT-1", UuidFactura = "U1", MonedaDR = "MXN", ImpPagado = 3500m, CreatedBy = "seed" });
        ctx.ClientCommercialRoutes.Add(new ClientCommercialRoute { CompanyId = CompanyOne, MasterRouteId = route.Id, CustomerId = 1, CustomerName = "Cliente Ruta", AgreementFolio = "CONV-1", RatePerTrip = 12000m, IsActive = true, CreatedBy = "seed" });
        ctx.PendingVinBillingQueueRecords.Add(new PendingVinBillingQueueRecord { CompanyId = CompanyOne, ClienteId = 1, ClienteFactura = "Mazda", CorridorType = "BAJIO", FolioBitacora = "BIT-VIN-1", Vin = "3MZBP12345", Importe = 4500m, Moneda = "MXN", FechaOrdenUtc = now });
        await ctx.SaveChangesAsync();

        var trSvc = new TreasuryService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance, Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(), Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.QueryAccountTransfersReportWave03Async(CompanyOne)).Value!.TotalCount.Should().Be(1);
        (await trSvc.CancelAccountTransferWave03Async(CompanyOne, mov.Id, "tester")).Value!.Status.Should().Be("CANCELADO");
        (await trSvc.CancelAccountTransferWave03Async(CompanyOne, mov.Id, "tester")).Error.Should().Be("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        (await trSvc.QueryInvoiceLitigationBalancesWave03Async(CompanyOne)).Value!.TotalOutstanding.Should().Be(6500m);

        var flSvc = new FleetMasterService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance, Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(), Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await flSvc.ExportUnitsMasterWave03Async(CompanyOne, new ExportUnitsMasterWave03Request([]))).Error.Should().Be("No se selecciono ningun registro.");
        (await flSvc.UpdateTripControlDeskStatusWave03Async(CompanyOne, new UpdateTripControlDeskStatusWave03Request(order.Id, "LIBERADO"))).Value!.BillingStatus.Should().Be("LIBERADO");
        (await flSvc.QueryVinsBillingReportWave03Async(CompanyOne)).Value!.TotalAmount.Should().Be(4500m);
        (await flSvc.QueryBusinessUnitsSummaryWave03Async(CompanyOne)).Value!.TotalUnits.Should().Be(1);

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.QueryClientRoutesBrowseWave03Async(CompanyOne)).Value!.Should().ContainSingle(r => r.RouteName == "MTY-NL");
    }

    [Fact]
    public async Task L1168_To_L1173_L1182_L1203_ProcurementAndViaticos_ShouldConvertToPoAndLoanAgreement()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var pr1 = new PurchaseRequisition { CompanyId = CompanyOne, Folio = "REQ-W3-1", RequestedByEmployeeId = 1, RequestedByEmployeeName = "Ana", Department = "TALLER", EstimatedSubtotal = 2000m, EstimatedTotal = 2320m, Status = RequisitionStatus.Aprobada, CreatedBy = "seed" };
        var wr1 = new WarehouseRequisition { CompanyId = CompanyOne, RequisitionFolio = "SOL-W3-1", WarehouseId = 1, RequestedBy = "Luis", TotalEstimatedCost = 1500m, RequisitionStatus = "PENDIENTE", CreatedBy = "seed" };
        var wr2 = new WarehouseRequisition { CompanyId = CompanyOne, RequisitionFolio = "SOL-W3-2", WarehouseId = 1, RequestedBy = "Luis", TotalEstimatedCost = 500m, RequisitionStatus = "PENDIENTE", CreatedBy = "seed" };
        var poAuth = new PurchaseOrder(CompanyOne, "OC-AUTH-1", 10, "Prov Auth", 1, "Ana", 1, "ALMACEN", "TALLER", "MXN", null, "seed");
        poAuth.SetApprovalStatus(true, true, "admin", "OK", "admin");
        var adv = new TripAdvanceRequest { CompanyId = CompanyOne, AdvanceFolio = "VIA-W3-1", OperatorEmployeeId = 77, OperatorName = "Op Viatico", TotalRequestedAmount = 3000m, RequestDateUtc = now, CreatedBy = "seed" };
        ctx.PurchaseRequisitions.Add(pr1);
        ctx.WarehouseRequisitions.AddRange(wr1, wr2);
        ctx.PurchaseOrders.Add(poAuth);
        ctx.TripAdvanceRequests.Add(adv);
        await ctx.SaveChangesAsync();
        ctx.TripExpenseVouchers.Add(new TripExpenseVoucherExpense { CompanyId = CompanyOne, TripAdvanceRequestId = adv.Id, ExpenseCategory = "CASETAS", IsFiscalCfdi = true, TotalAmount = 1200m, IsDeductible = true, ExpenseDateUtc = now, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var poSvc = new PurchaseOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<PurchaseOrderService>.Instance);
        (await poSvc.GeneratePoFromRequisitionsWave03Async(CompanyOne, new GeneratePoFromRequisitionsWave03Request([], 10, "Prov"))).Error.Should().Be("No se Genero Orden de Compra");
        (await poSvc.GeneratePoFromRequisitionsWave03Async(CompanyOne, new GeneratePoFromRequisitionsWave03Request([wr1.Id, wr2.Id], 10, "Prov", SingleOrderMode: true, Source: "SOLICITUD_ALMACEN"))).Error
            .Should().Be("No se puede generar generar una OC con solicitudes diferentes.");
        (await poSvc.AddRequisitionItemsToPoWave03Async(CompanyOne, new AddRequisitionItemsToPoWave03Request(poAuth.Id, [pr1.Id]))).Error
            .Should().Be("La Orden de Compra fue Autorizada , favor de revisar");
        (await poSvc.DecidePartsRequisitionWave03Async(CompanyOne, wr1.Id, new DecidePartsRequisitionWave03Request("AUTHORIZE", PerformedBy: "admin"))).Value!.Message
            .Should().Be("Autorizado.");
        (await poSvc.GeneratePoFromRequisitionsWave03Async(CompanyOne, new GeneratePoFromRequisitionsWave03Request([pr1.Id], 10, "Prov Ref", Source: "REQUISICION"))).Value!.ConvertedCount
            .Should().Be(1);

        var trAdvSvc = new TripAdvanceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripAdvanceService>.Instance);
        (await trAdvSvc.QueryViaticosBalancesSummaryWave03Async(CompanyOne)).Value!.GrandPendingBalance.Should().Be(1800m);
        (await trAdvSvc.ConvertViaticosBalanceToAgreementWave03Async(CompanyOne, new ConvertViaticosToAgreementWave03Request(77, "Op Viatico", 1800m, 3, "tester"))).Value!.Message
            .Should().Be("El convenio fue creado correctamente");
    }
}
