using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave12LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave12Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2103ToL2211_DispatchYardOrdersWorkshopStaffWarehouseSerialsFleetPartnersDistributors_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-1202", "SENCILLO", "MTY", "GDL");
        ctx.AssignmentOrders.Add(order);
        var fOrder = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-1202", OriginLocationName = "MTY", DestinationLocationName = "GDL", CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(fOrder);
        var wo = new WorkOrder(CompanyOne, "OT-1202", "PREVENTIVO", 1, "U-12", 1, "Taller", 50000, "Revision", "Obs", "seed");
        ctx.WorkOrders.Add(wo);
        var reqPart = new WorkOrderPartRequisition { CompanyId = CompanyOne, WorkOrderId = 1, ProductPartId = 1, ProductCode = "P-12", PartDescription = "Aceite", QuantityRequested = 4m, Status = "Pendiente", CreatedBy = "seed" };
        ctx.WorkOrderPartRequisitions.Add(reqPart);
        var unit = new Unit(0, "ALI-12", "1VIN1202000000001", "P-1202", "VOLVO", 2025, "PERMISIONARIO", CompanyOne);
        ctx.Units.Add(unit);
        var ben = new BeneficiaryMaster { CompanyId = CompanyOne, BeneficiaryCode = "DIST-12", LegalName = "Dist Centro", TaxId = "DCEN850101AAA", IsCustomer = true, CreatedBy = "seed" };
        ctx.BeneficiaryMasters.Add(ben);
        await ctx.SaveChangesAsync();

        var trip = new TripLog { CompanyId = CompanyOne, AssignmentOrderId = order.Id, AssignmentOrderFolio = order.Folio, TractorUnitId = unit.Id, TractorEconomicNumber = unit.EconomicNumber, DriverEmployeeId = 1, DriverFullName = "Pepe", CreatedBy = "seed" };
        ctx.TripLogs.Add(trip);
        ctx.BeneficiaryDistributorRelations.Add(new BeneficiaryDistributorRelation { CompanyId = CompanyOne, BeneficiaryId = ben.Id, DistributorCode = "D12", CommercialZone = "CENTRO", CommissionRatePercent = 6m, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Dispatch trailer/container size guards + route truncate + Yard dispatch
        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.AssignOperatorUnitAndTrailerToOrderWave12Async(CompanyOne, new AssignOperatorToOrderWave12Request(CompanyOne, order.Id, 1, unit.Id, null))).Error.Should().Be("Seleccione el remolque que transportará el pedido");
        (await aoSvc.AssignOperatorUnitAndTrailerToOrderWave12Async(CompanyOne, new AssignOperatorToOrderWave12Request(CompanyOne, order.Id, 1, unit.Id, "REM-1", true, "20FT"))).Error.Should().Be("El tamaño del contenedor no es correcto.");
        (await aoSvc.AssignOperatorUnitAndTrailerToOrderWave12Async(CompanyOne, new AssignOperatorToOrderWave12Request(CompanyOne, order.Id, 1, unit.Id, "REM-1", true, "53FT"))).IsSuccess.Should().BeTrue();
        (await aoSvc.TruncateTripRouteWithReasonWave12Async(CompanyOne, new TruncateTripRouteWave12Request(CompanyOne, trip.Id, "Bloqueo carretero"))).IsSuccess.Should().BeTrue();
        (await ctx.TripLogs.FirstAsync(t => t.Id == trip.Id)).IsTruncated.Should().BeTrue();

        var ymSvc = new YardManagementService(ctx, policy, tenant, NullLogger<YardManagementService>.Instance);
        (await ymSvc.DispatchOrCancelYardAssignmentWave12Async(CompanyOne, new YardDispatchOrCancelWave12Request(CompanyOne, order.Id, "DESPACHAR", "PATIO-MTY"))).IsSuccess.Should().BeTrue();

        // 2. FreightOrders CP delivery date + Cargo COFEPRIS/Customs
        var foSvc = new FreightOrderService(ctx, policy);
        (await foSvc.RecordCpDeliveryDateWave12Async(CompanyOne, new RecordCpDeliveryDateWave12Request(CompanyOne, fOrder.Id, now))).IsSuccess.Should().BeTrue();
        (await foSvc.UpsertOrderCargoOrPickupWave12Async(CompanyOne, new UpsertOrderCargoOrPickupWave12Request(CompanyOne, fOrder.Id, 1, "50101500", "Alimentos", 20m, 100m, "STCC-12"))).IsSuccess.Should().BeTrue();

        // 3. Workshop base staff assign & remove + Warehouse requisitions & product serials
        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        (await wkSvc.AssignOrRemoveBaseStaffWave12Async(CompanyOne, new AssignWorkshopBaseStaffWave12Request(CompanyOne, wo.Id, 99, 5, "Tec Luis"))).Value.Should().Be("Personal asigando.");
        (await wkSvc.AssignOrRemoveBaseStaffWave12Async(CompanyOne, new AssignWorkshopBaseStaffWave12Request(CompanyOne, wo.Id, 99, 5, "Tec Luis", true))).Value.Should().Be("Personal eliminado.");

        var whSvc = new WarehouseInventoryService(ctx, policy);
        (await whSvc.DecideRequisitionLineWave12Async(CompanyOne, new DecideWarehouseRequisitionLineWave12Request(CompanyOne, reqPart.Id, true, "Aprobado"))).IsSuccess.Should().BeTrue();
        (await whSvc.RegisterWarehouseProductOrSerialWave12Async(CompanyOne, new RegisterWarehouseProductOrSerialWave12Request(CompanyOne, 1, "PROD-12", "Sensor Nuevo", 3m, new List<string> { "S1", "S2", "S3" }))).IsSuccess.Should().BeTrue();

        // 4. Fleet partner agreements & Commercial distributor relations
        var flSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await flSvc.ConfigurePartnerAgreementUnitsWave12Async(CompanyOne, new ConfigurePartnerAgreementUnitsWave12Request(CompanyOne, ben.Id, new List<int> { unit.Id }, 78m))).Value.Should().Be(1);

        var comSvc = new CommercialAgreementsPricingService(ctx, policy, NullLogger<CommercialAgreementsPricingService>.Instance);
        (await comSvc.GetClientDistributorRelationsWave12Async(CompanyOne, ben.Id)).Value.Should().ContainSingle(d => d.DistributorCode == "D12");
    }
}
