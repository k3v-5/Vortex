using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01173WorkshopAndConsolidationsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01173A_{Guid.NewGuid():N}")
            .Options);

    private static WorkshopService CreateWorkshopService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
        Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
        Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
        Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

    [Fact]
    public async Task L920_And_L921_WorkshopMasterBitacoraAndOpenOrders_ShouldFilterExclusionsAndPreserveSeverity()
    {
        await using var ctx = CreateDbContext();
        var workshop = CreateWorkshopService(ctx);
        var today = DateTime.UtcNow.Date;

        await workshop.SaveWorkshopMasterBitacoraRecordLegacyAsync(new(
            1, "OT-920A", "TALLER MTY", "TR-10", "Afinacion Mayor", "PREVENTIVO", "MES", 2m, 4800m, today, "taller"));
        await workshop.SaveWorkshopMasterBitacoraRecordLegacyAsync(new(
            1, "OT-920B", "TALLER NLD", "TR-11", "Siniestro Eje", "CORRECTIVO", "MES", 1m, 9200m, today, "taller"));

        var report = await workshop.QueryWorkshopMasterBitacoraReportLegacyAsync(
            1, null, null, null, "TALLER", null, "NLD", null, null, null, null, null, null, "IMPORTE");
        report.IsSuccess.Should().BeTrue();
        report.Value!.Items.Should().ContainSingle(x => x.WorkOrderFolio == "OT-920A");
        report.Value.GrandTotalCostAmount.Should().Be(4800m);

        var openOrder = await workshop.SaveOpenMaintenanceOrderMonitorLegacyAsync(new(
            1, 9210, "TR-10", "TALLER MTY", "Fuga neumatica", today, 7, "Red", "White", 10, "taller"));
        openOrder.IsSuccess.Should().BeTrue();

        var openList = await workshop.QueryOpenMaintenanceOrdersMonitorLegacyAsync(1, 9210);
        openList.IsSuccess.Should().BeTrue();
        openList.Value!.Should().ContainSingle(x => x.RowBackColorName == "Red" && x.RowForeColorName == "White");
    }

    [Fact]
    public async Task L922_VinTripConsolidations_ShouldFilterByVinAndSeries()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        await gov.SaveVinTripConsolidationLegacyAsync(new(
            1, 5501, 2026, "BIT-5501", "ASG-5501", "Nissan", "Aguascalientes", "Altamira", 18500m, "CONSOLIDADO", null, "ops"));
        await gov.SaveVinTripConsolidationLegacyAsync(new(
            1, 5502, 2026, "BIT-5502", "ASG-5502", "Honda", "Celaya", "Veracruz", 21000m, "CONSOLIDADO", null, "ops"));

        var byVin = await gov.QueryVinTripConsolidationsLegacyAsync(1, 5501, 2026);
        byVin.IsSuccess.Should().BeTrue();
        byVin.Value!.Should().ContainSingle(x => x.BitacoraFolio == "BIT-5501" && x.CustomerName == "Nissan");
    }
}
