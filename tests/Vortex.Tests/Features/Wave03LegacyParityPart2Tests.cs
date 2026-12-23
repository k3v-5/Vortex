using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave03LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave03Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1183_To_L1191_L1193_OutboundTrackingWorkOrdersAndYard_ShouldGroupAndUpdateTrailers()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var d1 = new WarehouseOutboundDispatch { CompanyId = CompanyOne, WarehouseStoreId = 1, DispatchFolio = "SAL-W3-1", VehicleEconomicNumber = "TR-50", RequestedByEmployeeName = "Juan", DispatchDateUtc = now, TotalCostValue = 1200m, Status = WarehouseDispatchStatus.Despachado, CreatedBy = "seed" };
        ctx.WarehouseOutboundDispatches.Add(d1);
        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-SEG-1", CustomerName = "Cliente Seg", ContainerNumber = "CONT-1", Status = FreightOrderStatus.EnTransito, OrderDateUtc = now, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order);
        var woExt = new WorkOrder(CompanyOne, "OT-EXT-1", "EXTERNO", 1, "TR-50", 2, "Taller Externo SA", 10000, "Falla motor", null, "seed");
        woExt.SetCosts(1500m, 2500m, 4000m);
        ctx.WorkOrders.Add(woExt);
        var ym = new InternalYardHostlerMovementRecord { CompanyId = CompanyOne, Folio = "PAT-1", YardName = "Patio MTY", TrailerOrContainerCode = "REM-01", OriginSpot = "A1", DestinationSpot = "B2", HostlerUnitCode = "H1", MovementType = "ACOMODO", Status = "PENDIENTE", CreatedBy = "seed" };
        var tr = new InternationalTransferMovementLegRecord { CompanyId = CompanyOne, OrderId = 10, Trailer1Code = "TRL-01", OriginLocalityName = "Laredo", DestinationLocalityName = "NLD", SegmentDescription = "Cruce", SegmentStatus = "EN_CURSO", CreatedBy = "seed" };
        var sr = new YardServiceMonitorLegacyRecord { CompanyId = CompanyOne, YardName = "Patio MTY", UnitEconomicNumber = "REM-02", ServiceCode = "SRV-1", ServiceTypeName = "Lavado", TotalCost = 350m, AlertLevel = "VERDE", ExecutionDateUtc = now, CreatedBy = "seed" };
        ctx.InternalYardHostlerMovementRecords.Add(ym);
        ctx.InternationalTransferMovementLegRecords.Add(tr);
        ctx.YardServiceMonitorLegacyRecords.Add(sr);
        await ctx.SaveChangesAsync();
        ctx.WarehouseOutboundItems.Add(new WarehouseOutboundItem { WarehouseOutboundDispatchId = d1.Id, ProductCode = "P-1", Description = "Banda", QuantityDispatched = 1m });
        await ctx.SaveChangesAsync();

        var whSvc = new WarehouseInventoryService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await whSvc.QueryWarehouseOutboundMasterReportWave03Async(CompanyOne, "UNIT")).Value!.Groups[0].GroupKey.Should().Be("TR-50");

        var frSvc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());
        var trackUpd = await frSvc.UpdateTripTrackingLogisticsWave03Async(CompanyOne, order.Id, new UpdateTripTrackingLogisticsWave03Request(ContainerNumber: "CONT-99", PerformedBy: "tester"));
        trackUpd.Value!.Message.Should().Be("Datos guardados correctamente");

        var woSvc = new WorkOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<WorkOrderService>.Instance);
        (await woSvc.QueryExternalMaintenanceTrackingWave03Async(CompanyOne)).Value!.TotalEstimatedCost.Should().Be(4000m);

        var yardSvc = new YardOperationsService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateYardBayTerminalDto>>(), Mock.Of<IValidator<UpdateYardBayTerminalDto>>(), Mock.Of<IValidator<CreateYardBaySlotDto>>(), Mock.Of<IValidator<UpdateYardBaySlotDto>>(), Mock.Of<IValidator<AssignSlotOccupantDto>>(), Mock.Of<IValidator<CreateYardGateAccessDto>>(), Mock.Of<IValidator<CreateYardMovementOrderDto>>(), Mock.Of<IValidator<StartMovementOrderDto>>(), Mock.Of<IValidator<CompleteMovementOrderDto>>(), Mock.Of<IValidator<CreateYardManeuverRateDto>>());
        (await yardSvc.UpdateYardMovementTrailerWave03Async(CompanyOne, ym.Id, new UpdateTrackingTrailerWave03Request("REM-99"))).Value!.Message
            .Should().Be("Se actualizó el remolque correctamente.");
        (await yardSvc.UpdateTransferMovementTrailerWave03Async(CompanyOne, tr.Id, new UpdateTrackingTrailerWave03Request("TRL-99"))).Value!.TrailerCode.Should().Be("TRL-99");
        (await yardSvc.UpdateServiceRequestTrailerWave03Async(CompanyOne, sr.Id, new UpdateTrackingTrailerWave03Request("REM-88"))).Value!.TrailerCode.Should().Be("REM-88");
    }

    [Fact]
    public async Task L1194_To_L1204_TicketsPacSeriesOwnersInsurancesTiresAndAccidents_ShouldMatchLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var tk1 = new ServiceDeskTicket { CompanyId = CompanyOne, TicketFolio = "TK-W3-1", Title = "Error timbrado", TicketType = "SOPORTE", SystemModuleCategory = "FACTURACION", Status = "EN_REVISION", ReportedAtUtc = now, CreatedBy = "seed" };
        var tkIt = new ServiceDeskTicket { CompanyId = CompanyOne, TicketFolio = "TK-TI-1", Title = "Mouse", TicketType = "TI", SystemModuleCategory = "TI", Status = "RESUELTO", ReportedAtUtc = now.AddDays(-5), CreatedBy = "seed" };
        ctx.ServiceDeskTickets.AddRange(tk1, tkIt);
        ctx.CfdiBillingDocuments.Add(new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "FA", Folio = "PAC-1", TipoComprobante = "I", RfcReceptor = "XAXX010101000", RazonSocialReceptor = "Cliente PAC", FechaEmision = now, Total = 1160m, EstadoTimbrado = "Timbrado", PacTimbrado = "Finkok" });
        var ownerTrip = new OwnerPayTripDispatchOrderRecord { CompanyId = CompanyOne, OrderId = 20, UnitNumber = "PROP-1", OrderStatus = "ACTIVO", TripStartDateUtc = now };
        ctx.OwnerPayTripDispatchOrderRecords.Add(ownerTrip);
        ctx.VehicleInsurancePolicies.Add(new VehicleInsurancePolicy { CompanyId = CompanyOne, InsuranceCompanyName = "Qualitas", PolicyNumber = "POL-EXP-1", UnitId = 1, UnitNumber = "TR-01", EffectiveStartDateUtc = now.AddYears(-2), EffectiveEndDateUtc = now.AddDays(-10), InsuredAmount = 900000m, PolicyStatus = "VENCIDA", CreatedBy = "seed" });
        ctx.TireMasters.AddRange(
            new TireMaster { CompanyId = CompanyOne, Folio = "LL-R", EconomicNumber = "E1", CurrentTreadDepthMm = 2.5m, CreatedBy = "seed" },
            new TireMaster { CompanyId = CompanyOne, Folio = "LL-Y", EconomicNumber = "E2", CurrentTreadDepthMm = 5.0m, CreatedBy = "seed" },
            new TireMaster { CompanyId = CompanyOne, Folio = "LL-G", EconomicNumber = "E3", CurrentTreadDepthMm = 12.0m, CreatedBy = "seed" });
        var sin = new AccidentSiniestroRecord { CompanyId = CompanyOne, SiniestroFolio = "SIN-W3-1", InsuranceReportNumber = "REP-99", UnitEconomicNumber = "TR-01", OperatorName = "Op Sin", IncidentDateUtc = now, HighwayLocationDescription = "Km 45", SiniestroType = "COLISION", SiniestroSeverity = "MEDIA", HasInjuries = true, CreatedBy = "seed" };
        ctx.AccidentSiniestroRecords.Add(sin);
        ctx.DocumentFolioSeries.Add(new DocumentFolioSeries { CompanyId = CompanyOne, SeriesType = "FACTURA", SeriesCode = "FA", InitialNumber = 1, CurrentNumber = 50, DocumentType = "I", Status = "ACTIVO", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();
        ctx.SiniestroAdjusterAssessments.Add(new SiniestroAdjusterAssessment { CompanyId = CompanyOne, AccidentSiniestroRecordId = sin.Id, AdjusterFullName = "Ajustador 1", TotalEstimatedLossAmount = 45000m, DeductiblePayableAmount = 5000m, ResponsibilityVerdict = "TERCERO", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var sdSvc = new ServiceDeskService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await sdSvc.TransitionTicketWave03Async(CompanyOne, tk1.Id, new TransitionTicketWave03Request("CANCEL_REVIEW"))).Value!.Message.Should().Be("Revisión cancelada.");
        (await sdSvc.TransitionTicketWave03Async(CompanyOne, tk1.Id, new TransitionTicketWave03Request("SEND_VORTEX"))).Value!.Message.Should().Be("Ticket enviado a Vortex.");
        (await sdSvc.AutoCloseItTicketsWave03Async(CompanyOne, 3, "tester")).Value!.ClosedCount.Should().Be(1);

        var billSvc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance, Mock.Of<ITenantPolicyProvider>());
        (await billSvc.QueryPacStampingFollowupWave03Async(CompanyOne, pacProvider: "Finkok")).Value!.TotalCount.Should().Be(1);
        (await billSvc.ListDocumentSeriesLegacyAsync(CompanyOne)).Value!.Should().ContainSingle(s => s.SeriesCode == "FA");

        var flSvc = new FleetMasterService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance, Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(), Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await flSvc.CancelOwnerGeneratedTripWave03Async(CompanyOne, ownerTrip.Id)).Value!.Status.Should().Be("CANCELADO");
        (await flSvc.QueryUnitInsurancesMonitorWave03Async(CompanyOne, onlyExpired: true)).Value!.ExpiredCount.Should().Be(1);

        var tireSvc = new TireLifecycleService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<TireLifecycleService>.Instance, Mock.Of<IValidator<CreateTireMasterRequest>>(), Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.MountTireRequest>>(), Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.UnmountTireRequest>>(), Mock.Of<IValidator<RecordTireLifecycleInspectionRequest>>(), Mock.Of<IValidator<CreateRetreadOrderRequest>>(), Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.ReceiveRetreadOrderRequest>>(), Mock.Of<IValidator<ScrapTireRequest>>());
        var semaforo = await tireSvc.QueryTiresTrafficLightWave03Async(CompanyOne, "ROJO");
        semaforo.Value!.RedCount.Should().Be(1);
        semaforo.Value.YellowCount.Should().Be(1);
        semaforo.Value.GreenCount.Should().Be(1);

        var insSvc = new CargoInsuranceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CargoInsuranceService>.Instance);
        (await insSvc.QueryRoadAccidentsBrowserWave03Async(CompanyOne)).Value!.WithInjuriesCount.Should().Be(1);
        (await insSvc.GetRoadAccidentDetailWave03Async(CompanyOne, sin.Id)).Value!.TotalEstimatedLossAmount.Should().Be(45000m);
    }
}
