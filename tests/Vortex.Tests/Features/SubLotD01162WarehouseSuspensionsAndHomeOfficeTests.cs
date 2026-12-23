using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01162WarehouseSuspensionsAndHomeOfficeTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01162_WhWsPr_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L857_WarehouseEntries_ShouldBlockAuthWithoutPriceAndAllowWithPrice()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var govSvc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        var zeroPrice = await govSvc.UpsertWarehouseStockEntryHistoryLegacyAsync(new UpsertWarehouseStockEntryHistoryLegacyRequest(
            0, 1, 2, "Almacen Central", "ART-01", "Filtro Aceite", 5m, 10m, 0m, DateTime.UtcNow, "almacen"));
        zeroPrice.Value!.StockAfter.Should().Be(15m);

        var blocked = await govSvc.AuthorizeOrCancelWarehouseStockEntryLegacyAsync(
            new AuthorizeWarehouseStockEntryLegacyRequest(1, zeroPrice.Value.Id, true, "supervisor"));
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("MISSING_PRODUCT_PRICE");

        var priced = await govSvc.UpsertWarehouseStockEntryHistoryLegacyAsync(new UpsertWarehouseStockEntryHistoryLegacyRequest(
            zeroPrice.Value.Id, 1, 2, "Almacen Central", "ART-01", "Filtro Aceite", 5m, 10m, 250m, DateTime.UtcNow, "almacen"));
        var approved = await govSvc.AuthorizeOrCancelWarehouseStockEntryLegacyAsync(
            new AuthorizeWarehouseStockEntryLegacyRequest(1, priced.Value!.Id, true, "supervisor"));
        approved.IsSuccess.Should().BeTrue();
        approved.Value!.Status.Should().Be("ACTIVO");
    }

    [Fact]
    public async Task L858_And_L859_TrailerSuspensionsAndHomeOfficeAuth_ShouldEnforceToleranceAndDualStage()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var wsSvc = new WorkshopService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

        var susp = await wsSvc.UpsertTrailerSuspensionHistoryLegacyAsync(new UpsertTrailerSuspensionHistoryLegacyRequest(
            0, 1, "SUSP-10", "R-310", "NEUMATICA", 381m, 365m, "DESGASTADA", "OPERATIVO", 0.2m, "TECNICO", DateTime.UtcNow, "REVISION", "taller"));
        susp.IsSuccess.Should().BeTrue();
        susp.Value!.RideHeightVarianceMm.Should().Be(16m);
        susp.Value.RequiresAdjustment.Should().BeTrue();

        var payrollSvc = new PayrollService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

        var ho = await payrollSvc.UpsertHomeOfficeRequestLegacyAsync(new UpsertHomeOfficeRequestLegacyRequest(
            0, 1, "N-701", 701, "ANA PEREZ", DateTime.UtcNow, "09:00", "17:00", 8m, "admin"));
        var jefeAuth = await payrollSvc.ProcessHomeOfficeAuthorizationLegacyAsync(
            new ProcessHomeOfficeAuthorizationLegacyRequest(1, ho.Value!.Id, "JEFE", true, "jefe1"));
        jefeAuth.Value!.SupervisorApproved.Should().BeTrue();
        jefeAuth.Value.CanSupervisorRevoke.Should().BeTrue();
        jefeAuth.Value.CanSupervisorApprove.Should().BeFalse();

        var rhRevoke = await payrollSvc.ProcessHomeOfficeAuthorizationLegacyAsync(
            new ProcessHomeOfficeAuthorizationLegacyRequest(1, ho.Value.Id, "JEFE", false, "jefe1"));
        rhRevoke.Value!.SupervisorApproved.Should().BeFalse();
    }
}
