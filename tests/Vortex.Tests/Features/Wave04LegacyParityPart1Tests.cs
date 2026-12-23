using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.FuelDiesel.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave04LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave04Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1205_L1212_L1221_L1241_FreightChargesLoadPlanAndRoutes_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var order = new CustomerFreightOrder
        {
            CompanyId = CompanyOne, Folio = "PED-W4-01", AssignmentOrderId = 401,
            OriginLocationName = "MTY", DestinationLocationName = "Laredo",
            FreightRateAmount = 10000m, VatPercentage = 16m, VatRetentionPercentage = 4m,
            TotalAmount = 11200m, Status = FreightOrderStatus.EnTransito, OrderDateUtc = now, CreatedBy = "seed"
        };
        ctx.CustomerFreightOrders.Add(order);
        ctx.CustomerCommercialAgreements.Add(new CustomerCommercialAgreement
        {
            CompanyId = CompanyOne, AgreementFolio = "CONV-01", CustomerId = 1, CustomerName = "ACME",
            EffectiveStartDate = now.AddDays(-10), ExpirationDate = now.AddDays(30), Status = "VIGENTE", CreatedBy = "seed"
        });
        ctx.MasterRoutes.Add(new MasterRoute
        {
            CompanyId = CompanyOne, RouteCode = "RT-W4", RouteName = "MTY-NL",
            OriginLocationName = "MTY", DestinationLocationName = "Laredo", TotalDistanceKm = 220m, IsActive = true, CreatedBy = "seed"
        });
        ctx.TripRouteDetailTollRecords.Add(new TripRouteDetailTollRecord
        {
            CompanyId = CompanyOne, BitacoraId = 401, SegmentName = "MTY-NL",
            TollBoothName = "Sabinas", Amount = 450m, HasAgreement = true, CreatedBy = "seed"
        });
        await ctx.SaveChangesAsync();

        var svc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());

        var chg = await svc.SubmitOrderNewChargeAuthWave04Async(CompanyOne,
            new SubmitOrderNewChargeAuthWave04Request(order.Id, "EST", "Estadia", 1000m, 16m));
        chg.Value!.VatAmount.Should().Be(160m);
        chg.Value.TotalAmount.Should().Be(1160m);
        (await svc.GetOrderNewChargesAuthGridWave04Async(CompanyOne, order.Id)).Value!.TotalAmountSum.Should().Be(1160m);

        (await svc.UploadLoadPlanBatchWave04Async(CompanyOne, new UploadLoadPlanWave04Request([]))).Error
            .Should().Be("El proceso no produjo ningún resultado, favor de contactar a soporte.");
        var lpBad = await svc.UploadLoadPlanBatchWave04Async(CompanyOne, new UploadLoadPlanWave04Request([
            new UploadLoadPlanRowWave04Item("NO-EXISTE", 1, "C", "MTY", "Laredo", "TR1", "U1", now, now.AddHours(6), "BK1", "PO1")
        ]));
        lpBad.Error.Should().Contain("Los siguientes Convenios no se encontraron:");

        var lpOk = await svc.UploadLoadPlanBatchWave04Async(CompanyOne, new UploadLoadPlanWave04Request([
            new UploadLoadPlanRowWave04Item("CONV-01", 1, "ACME", "MTY", "Laredo", "TR1", "U1", now, now.AddHours(6), "BK1", "PO1")
        ]));
        lpOk.Value!.InsertedCount.Should().Be(1);

        var addSeg = await svc.AddAssignmentRouteSegmentWave04Async(CompanyOne,
            new AddAssignmentRouteSegmentWave04Request(401, "VIA-401", 1, "Tramo Sabinas", "CARGADO", 110m, true, 110m, 0m));
        addSeg.Value!.Message.Should().Be("Cambios Guardados");
        (await svc.GetRouteSegmentsBrowserWave04Async(CompanyOne, onlyCritical: true)).Value!.TotalKms.Should().Be(110m);

        var overview = await svc.GetAssignmentRouteOverviewWave04Async(CompanyOne, 401);
        overview.Value!.Tolls.Should().HaveCount(1);
        (await svc.DeleteAssignmentRouteTollWave04Async(CompanyOne, overview.Value.Tolls[0].Id)).Value!.Message
            .Should().Be("Caseta Eliminada Correctamente.");
        (await svc.UpdateAssignmentOrderTariffWave04Async(CompanyOne, new UpdateAssignmentTariffWave04Request(order.Id, 12000m)))
            .Value!.Message.Should().Be("Cambios Guardados");
    }

    [Fact]
    public async Task L1206_L1207_L1209_L1210_L1211_L1216_SavingsReportsCfdiAndCartaPorte_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var company = new Company { BusinessName = "Vortex", TradeName = "Vortex", Rfc = "VTX260101AAA", CompanyCode = "VTX", IsActive = true, CreatedBy = "seed" };
        ctx.Companies.Add(company);
        await ctx.SaveChangesAsync();
        var cid = company.Id;

        var emp = new Employee(0, cid, "EMP-W4", "Luis", null, "Gomez", "Paz", "GOPL900101AAA", "GOPL900101HDFNZL01", "OP", "luis@vortex.mx", "5550001122");
        ctx.Employees.Add(emp);
        await ctx.SaveChangesAsync();

        var acct = new EmployeeSavingsAccount { CompanyId = cid, AccountNumber = "CA-1", EmployeeId = emp.Id, EmployeeFullName = emp.FullName, EnrollmentDateUtc = now, Status = "ACTIVO", CreatedBy = "seed" };
        ctx.EmployeeSavingsAccounts.Add(acct);
        ctx.GenericReportExecutionLogs.Add(new GenericReportExecutionLog { CompanyId = cid, ReportKey = "REP-1", ReportName = "Operacion", ExecutedBy = "admin", ExecutedAtUtc = now, OutputFormat = "XLSX", Status = "COMPLETADO", CreatedBy = "seed" });
        ctx.GeneralLedgerPeriods.Add(new GeneralLedgerPeriod { CompanyId = cid, FiscalYear = 2026, FiscalMonth = 1, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 1, 31), Status = GeneralLedgerPeriodStatus.Closed, IsBillingClosed = true, CreatedBy = "seed" });
        var cp = new CartaPorte31Comprobante { CompanyId = cid, Folio = "CP-W4-1", Serie = "CP", AssignmentOrderFolio = "BIT-1", CustomerRfc = "XAXX010101000", CustomerLegalName = "Cliente", TractorUnitCode = "U1", TractorLicensePlate = "123AA", Status = CartaPorte31Status.Borrador, CreatedBy = "seed" };
        ctx.CartaPorteComprobantes.Add(cp);
        await ctx.SaveChangesAsync();

        var savSvc = new EmployeeSavingsService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateSavingsFundCycleDto>>(), Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(), Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(), Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(), Mock.Of<IValidator<CreateSavingsContributionDto>>(), Mock.Of<IValidator<RequestSavingsLoanDto>>(), Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(), Mock.Of<IValidator<DisburseSavingsLoanDto>>(), Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        (await savSvc.CreateSavingsLoanRequestWave04Async(cid, new CreateSavingsLoanRequestWave04Request(999999, 5000m, 10, 5m))).Error
            .Should().Be("Trabajador sin cuenta de caja de ahorro activa.");
        var loan = await savSvc.CreateSavingsLoanRequestWave04Async(cid, new CreateSavingsLoanRequestWave04Request(emp.Id, 6000m, 6, 10m));
        loan.Value!.TotalAmountPayable.Should().Be(6600m);
        (await savSvc.GetSavingsLoanRequestsBrowserWave04Async(cid, emp.Id)).Value!.TotalPrincipal.Should().Be(6000m);

        var repSvc = new AutomatedReportsBiService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<AutomatedReportsBiService>.Instance, Mock.Of<IValidator<CreateAutomatedReportScheduleRequest>>(), Mock.Of<IValidator<EnqueueAsyncReportRequest>>(), Mock.Of<IValidator<CreateGraphicDashboardGroupRequest>>(), Mock.Of<IValidator<CreateGraphicDashboardItemRequest>>(), Mock.Of<IValidator<CreateAnalyticsMetricRequest>>(), Mock.Of<IValidator<QueueNotificationMessageRequest>>(), Mock.Of<IValidator<ExecuteBiInsightQueryRequest>>());
        (await repSvc.GetAsyncReportsQueueWave04Async(cid)).Value!.TotalCount.Should().Be(1);

        var cfdiSvc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance, Mock.Of<ITenantPolicyProvider>());
        var wrongEmisor = await cfdiSvc.UploadExternalCfdiWave04Async(cid, new UploadExternalCfdiWave04Request("E", "1", "I", "U-1", "OTRO990101AAA", "Otro", "CLI010101AAA", "Cli", new DateTime(2026, 3, 5), 1000m, 160m, 0m, 1160m));
        wrongEmisor.Error.Should().Be("Factura no pertenece al Emisor VTX260101AAA");

        var closedPeriod = await cfdiSvc.UploadExternalCfdiWave04Async(cid, new UploadExternalCfdiWave04Request("E", "2", "I", "U-2", "VTX260101AAA", "Vortex", "CLI010101AAA", "Cli", new DateTime(2026, 1, 15), 1000m, 160m, 0m, 1160m));
        closedPeriod.Error.Should().Be("El periodo contable se encuentra cerrado para el comprobante fiscal.");

        var missingRel = await cfdiSvc.UploadExternalCfdiWave04Async(cid, new UploadExternalCfdiWave04Request("E", "3", "E", "U-3", "VTX260101AAA", "Vortex", "CLI010101AAA", "Cli", new DateTime(2026, 3, 5), 500m, 80m, 0m, 580m, RelatedUuid: "MISSING-UUID"));
        missingRel.Error.Should().Be("MISSING-UUID No se encuentra registrado en sistema. Favor de Revisar ");

        var okCfdi = await cfdiSvc.UploadExternalCfdiWave04Async(cid, new UploadExternalCfdiWave04Request("E", "4", "I", "UUID-OK-1", "VTX260101AAA", "Vortex", "CLI010101AAA", "Cli", new DateTime(2026, 3, 5), 1000m, 160m, 0m, 1160m));
        okCfdi.IsSuccess.Should().BeTrue();
        (await cfdiSvc.GetUploadedExternalCfdisWave04Async(cid)).Value!.TotalAmount.Should().Be(1160m);

        var cpSvc = new CartaPorte31Service(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CartaPorte31Service>.Instance, Mock.Of<IValidator<CreateCartaPorteComprobanteDto>>(), Mock.Of<IValidator<UpdateCartaPorteStatusDto>>(), Mock.Of<IValidator<AddCartaPorteLocationDto>>(), Mock.Of<IValidator<AddCartaPorteStretchDto>>(), Mock.Of<IValidator<AddCartaPorteGoodItemDto>>(), Mock.Of<IValidator<StampCartaPorte31Dto>>(), Mock.Of<IValidator<CancelCartaPorte31Dto>>(), Mock.Of<IValidator<ReorderCartaPorteStretchesDto>>());
        (await cpSvc.StampClassicCartaPorteWave04Async(cid, new StampClassicCartaPorteWave04Request(cp.Id))).Error
            .Should().Be("Confioguracion de timbrado no puso ser encontrada. Contacte a soporte");

        ctx.CompanyBillingConfigs.Add(new CompanyBillingConfig { CompanyId = cid, CartaPorteVersion = "3.1", InvoiceSeries = "FA", CartaPorteSeries = "CP" });
        await ctx.SaveChangesAsync();
        var stampedCp = await cpSvc.StampClassicCartaPorteWave04Async(cid, new StampClassicCartaPorteWave04Request(cp.Id));
        stampedCp.Value!.Status.Should().Be(CartaPorte31Status.TimbradoSat.ToString());
        stampedCp.Value.StampingAttempts.Should().Be(1);
    }

    [Fact]
    public async Task L1213_L1214_L1215_L1222_L1224_L1225_L1226_L1234_L1236_L1238_WarehouseFuelReefer_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var wh = new WarehouseStore { CompanyId = CompanyOne, Code = "ALM-1", Name = "Almacen Central", WarehouseType = WarehouseStoreType.GeneralRefacciones, IsActive = true, CreatedBy = "seed" };
        ctx.WarehouseStores.Add(wh);
        var req = new WarehouseRequisition { CompanyId = CompanyOne, RequisitionFolio = "REQ-W4", WarehouseId = 1, RequestedBy = "Juan", Priority = "ALTA", RequisitionStatus = "PENDIENTE", TotalEstimatedCost = 500m, CreatedBy = "seed" };
        ctx.WarehouseRequisitions.Add(req);
        ctx.FuelStorageTanks.AddRange(
            new FuelStorageTank { CompanyId = CompanyOne, TankCode = "TK-A", TankName = "Urea Norte", YardLocationId = 1, YardLocationName = "MTY", FuelType = "UREA", TotalCapacityLiters = 5000m, CurrentVolumeLiters = 200m, Status = "ACTIVO", CreatedBy = "seed" },
            new FuelStorageTank { CompanyId = CompanyOne, TankCode = "TK-B", TankName = "Urea Sur", YardLocationId = 2, YardLocationName = "CDMX", FuelType = "UREA", TotalCapacityLiters = 5000m, CurrentVolumeLiters = 100m, Status = "ACTIVO", CreatedBy = "seed" });
        ctx.DieselFuelVouchers.Add(new DieselFuelVoucher { CompanyId = CompanyOne, Folio = "VD-1", UnitId = 1, UnitCode = "T-10", DriverId = 1, DriverFullName = "Pedro", StationId = 1, StationName = "Pemex", FuelType = "DIESEL", AuthorizedLiters = 250m, EstimatedTotalAmount = 6000m, Status = FuelVoucherStatus.Emitido, CreatedBy = "seed" });
        ctx.RouteFuelVouchers.Add(new RouteFuelVoucher { CompanyId = CompanyOne, VoucherFolio = "VR-1", TripAssignmentFolio = "B-1", UnitId = 1, EconomicNumber = "T-10", OperatorId = 1, OperatorName = "Pedro", ExternalStationId = 1, StationName = "Estacion", StationBrandCode = "PMX", LocationDescription = "Ruta", AuthorizedLiters = 120m, MaxAuthorizedAmount = 3000m, Status = "EMITIDO", CreatedBy = "seed" });
        ctx.ReeferTemperatureTelemetries.Add(new ReeferTemperatureTelemetry { CompanyId = CompanyOne, ColdChainTripOrderId = 1, ReeferUnitAssetId = 1, ReeferEquipmentCode = "RF-101", TelemetryTimestampUtc = now, SetPointCelsius = -18m, ReturnAirTempCelsius = -12m, DischargeAirTempCelsius = -15m, AmbientTempCelsius = 25m, OperatingMode = "CONTINUOUS", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var reqItem = new WarehouseRequisitionItem { CompanyId = CompanyOne, RequisitionId = req.Id, PartItemId = 1, PartNumber = "FIL-01", Description = "Filtro", RequestedQuantity = 4m, DispatchedQuantity = 0m, UnitCost = 100m, LineTotal = 400m, ItemStatus = "PENDIENTE", CreatedBy = "seed" };
        ctx.WarehouseRequisitionItems.Add(reqItem);
        var stock = new WarehouseStockItem { CompanyId = CompanyOne, WarehouseStoreId = wh.Id, ProductCode = "FIL-01", Description = "Filtro", ProductCategory = "REFACCIONES", UnitOfMeasure = "PZA", CurrentPhysicalStock = 10m, AvailableStock = 10m, AverageUnitCost = 150m, CreatedBy = "seed" };
        ctx.WarehouseStockItems.Add(stock);
        await ctx.SaveChangesAsync();

        var whSvc = new WarehouseInventoryService(ctx, Mock.Of<ITenantPolicyProvider>());
        var fulfill = await whSvc.FulfillRequisitionWave04Async(CompanyOne, new FulfillRequisitionWave04Request(req.Id, [new FulfillRequisitionItemWave04Row(reqItem.Id, 4m)]));
        fulfill.Value!.NewStatus.Should().Be("SURTIDA_TOTAL");

        (await whSvc.CreateInterWarehouseTransferWave04Async(CompanyOne, new CreateInterWarehouseTransferWave04Request((int)wh.Id, 2, "Sur", null, [new InterWarehouseTransferLineWave04(stock.Id, 2m)])))
            .Error.Should().Be("Debe seleccionar un trabajador.");
        (await whSvc.CreateInterWarehouseTransferWave04Async(CompanyOne, new CreateInterWarehouseTransferWave04Request((int)wh.Id, 2, "Sur", 10, [])))
            .Error.Should().Be("Debe seleccionar al menos un registro.");
        var trOk = await whSvc.CreateInterWarehouseTransferWave04Async(CompanyOne, new CreateInterWarehouseTransferWave04Request((int)wh.Id, 2, "Sur", 10, [new InterWarehouseTransferLineWave04(stock.Id, 3m)]));
        trOk.Value!.TotalQuantityTransferred.Should().Be(3m);
        (await whSvc.GetInventoryValuationWave04Async(CompanyOne, wh.Id)).Value!.TotalValuationAmount.Should().Be(1050m);

        var tanks = await ctx.FuelStorageTanks.ToListAsync();
        var fuelSvc = new FuelDieselService(ctx, Mock.Of<ITenantContext>(), Mock.Of<ITenantPolicyProvider>());
        (await fuelSvc.TransferUreaWarehouseLitersWave04Async(CompanyOne, new UreaWarehouseTransferWave04Request(tanks[0].Id, tanks[1].Id, 0m, now))).Error
            .Should().Be("Debe seleccionar al menos un litro para poder hacer el traspaso entre almacenes");
        (await fuelSvc.TransferUreaWarehouseLitersWave04Async(CompanyOne, new UreaWarehouseTransferWave04Request(tanks[0].Id, tanks[1].Id, 50m, null))).Error
            .Should().Be("Debe seleccionar una fecha valida para el traspaso");
        (await fuelSvc.TransferUreaWarehouseLitersWave04Async(CompanyOne, new UreaWarehouseTransferWave04Request(tanks[0].Id, tanks[1].Id, 999m, now))).Error
            .Should().Be("El traspaso de litros sobre pasa los litros en almacen por favor verifiquelo e intentelo de nuevo.");

        var uOk = await fuelSvc.TransferUreaWarehouseLitersWave04Async(CompanyOne, new UreaWarehouseTransferWave04Request(tanks[0].Id, tanks[1].Id, 60m, now));
        uOk.Value!.SourceRemainingLiters.Should().Be(140m);
        uOk.Value.DestinationNewLiters.Should().Be(160m);

        var stc = await fuelSvc.CreateSelfConsumptionTransferWave04Async(CompanyOne, new CreateSelfConsumptionTransferWave04Request(1, 2, "Patio 2", 40m, now));
        (await fuelSvc.ConfirmSelfConsumptionTransferWave04Async(CompanyOne, new ConfirmSelfConsumptionTransferWave04Request(stc.Value!.Id, 40m))).Value!.Status.Should().Be("CONFIRMADO");
        (await fuelSvc.DeleteSelfConsumptionTransferWave04Async(CompanyOne, stc.Value.Id)).IsSuccess.Should().BeTrue();
        (await fuelSvc.GetDieselVouchersBitacoraWave04Async(CompanyOne)).Value!.Should().HaveCount(1);
        (await fuelSvc.GetRouteFuelVouchersBrowserWave04Async(CompanyOne)).Value!.Should().HaveCount(1);

        var reeferSvc = new ReeferColdChainService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<ReeferColdChainService>.Instance);
        var tel = await reeferSvc.GetTemperatureTelemetryBrowserWave04Async(CompanyOne);
        tel.Value!.OutOfRangeCount.Should().Be(1);
    }
}
