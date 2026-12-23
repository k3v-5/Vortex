using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave21LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave21Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2ToL24_CommercialGroupsWorkshopAccessoriesGovernanceFleetKmStatusTires_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var trip = new TripLog
        {
            CompanyId = CompanyOne,
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "BIT-21",
            Origin = "MTY",
            Destination = "GDL",
            ScheduledDepartureUtc = DateTime.UtcNow.Date,
            ScheduledArrivalUtc = DateTime.UtcNow.Date.AddDays(1),
            CurrentOdometer = 1000
        };
        ctx.TripLogs.Add(trip);
        await ctx.SaveChangesAsync();

        var comSvc = new CommercialAgreementsPricingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);
        (await comSvc.ManageBillingGroupOrDistributorRuleWave21Async(new CommercialBillingGroupOrRuleWave21Request(CompanyOne, "DELETE", null, "GRP-1", "Grupo 1")))
            .Error.Should().Be("Debe Seleccionar un registro a eliminar!.");
        (await comSvc.ManageBillingGroupOrDistributorRuleWave21Async(new CommercialBillingGroupOrRuleWave21Request(CompanyOne, "SAVE", null, "GRP-1", "Grupo Facturacion")))
            .IsSuccess.Should().BeTrue();

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        (await woSvc.ManageAccessoriesFixedAssetOrStoreWave21Async(new WorkshopAccessoriesFixedAssetStoreWave21Request(CompanyOne, "ACCESORIO_CAJA", "EXT-01", "Extinguidor", 2m)))
            .IsSuccess.Should().BeTrue();

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.ManageActionsLayoutBaseCatalogWave21Async(new GovernanceActionsLayoutBaseWave21Request(CompanyOne, "ACCIONES", "BTN-AUTH", "Autorizar")))
            .IsSuccess.Should().BeTrue();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.ManageOdometerUnitStatusOrTeamWave21Async(new FleetOdometerUnitStatusTeamWave21Request(CompanyOne, trip.Id, "DELETE_STATUS", null)))
            .Error.Should().Be("Debe Seleccionar un registro a eliminar!.");
        (await aoSvc.ManageOdometerUnitStatusOrTeamWave21Async(new FleetOdometerUnitStatusTeamWave21Request(CompanyOne, trip.Id, "UPDATE_KM", null, 1850, "ECO-21")))
            .IsSuccess.Should().BeTrue();

        var tireSvc = new TireManagementService(ctx, Mock.Of<ITenantContext>(), Mock.Of<ITenantPolicyProvider>());
        (await tireSvc.AssignTireAndRegisterInspectionWave21Async(new TireAssignmentInspectionWave21Request(CompanyOne, 1, "DOT-21", 1, "BUENA")))
            .Value.Should().Be("La inspeccion se realizó correctamente");

        new CommercialBillingGroupOrRuleWave21RequestValidator()
            .Validate(new CommercialBillingGroupOrRuleWave21Request(CompanyOne, "DELETE", null, "C", "N")).IsValid.Should().BeFalse();
    }
}
