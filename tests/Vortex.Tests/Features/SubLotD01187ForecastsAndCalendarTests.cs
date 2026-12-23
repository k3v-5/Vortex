using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01187ForecastsAndCalendarTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01187_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1004_L1006_PreventiveTaskScheduleAndCalendarColors_ShouldMatchLegacyRules()
    {
        const int companyId = 1;
        await using var ctx = CreateDbContext();
        var mttoSvc = new FleetPreventiveMaintenanceService(ctx, Mock.Of<ITenantPolicyProvider>());
        var today = DateTime.UtcNow.Date;

        var plan = new PreventiveMaintenancePlan { CompanyId = companyId, PlanCode = "PM-A", PlanTitle = "Servicio A 25K", IsActive = true, CreatedBy = "seed" };
        ctx.PreventiveMaintenancePlans.Add(plan);
        await ctx.SaveChangesAsync();

        ctx.PreventivePlanTasks.Add(new PreventivePlanTask { CompanyId = companyId, PlanId = plan.Id, SystemId = 1, TaskCode = "T-01", TaskName = "Cambio Filtro", DisplaySequence = 1, CreatedBy = "seed" });
        ctx.PreventiveServiceForecasts.Add(new PreventiveServiceForecast { CompanyId = companyId, VehicleId = 44, EconomicNumber = "TR-44", PlanId = plan.Id, AlertStatus = "PROXIMO", RemainingDays = 5, RemainingKilometers = 800, NextServiceTargetDateUtc = today.AddDays(5) });
        ctx.PreventiveWorkshopAppointments.AddRange(
            new PreventiveWorkshopAppointment { CompanyId = companyId, AppointmentFolio = "CIT-1", VehicleId = 44, EconomicNumber = "TR-44", PlanId = plan.Id, ScheduledStartUtc = today.AddHours(9), ScheduledEndUtc = today.AddHours(11), AppointmentStatus = "CONFIRMADO" },
            new PreventiveWorkshopAppointment { CompanyId = companyId, AppointmentFolio = "CIT-2", VehicleId = 44, EconomicNumber = "TR-44", PlanId = plan.Id, ScheduledStartUtc = today.AddDays(-2), ScheduledEndUtc = today.AddDays(-2).AddHours(2), AppointmentStatus = "TERMINADO" });
        await ctx.SaveChangesAsync();

        var tasks = await mttoSvc.QueryPreventiveTaskScheduleLegacyAsync(companyId, vehicleId: 44);
        tasks.Value!.Should().ContainSingle(t => t.TaskCode == "T-01" && t.EconomicNumber == "TR-44");

        var cal = await mttoSvc.QueryPreventiveCalendarMonitorLegacyAsync(companyId, today.Year, today.Month, selectedDateUtc: today, vehicleId: 44);
        cal.Value!.VehiclePreventiveStatusSummary.Should().Contain("TR-44");
        cal.Value.MonthMarkers.Should().Contain(m => m.AppointmentFolio == "CIT-1" && m.RowColorHex == "#FFF68F");
        cal.Value.SelectedDayAppointments.Should().ContainSingle(d => d.AppointmentFolio == "CIT-1");
    }

    [Fact]
    public async Task L1005_L1007_L1008_CollectionAndPaymentForecasts_ShouldBucketAndFilterCorrectly()
    {
        const int companyId = 1;
        await using var ctx = CreateDbContext();
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        var colSvc = new CollectionsAndAgingService(ctx, Mock.Of<ITenantPolicyProvider>(), tenant.Object, NullLogger<CollectionsAndAgingService>.Instance);

        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.IsRuleActiveAsync(companyId, "MOSTRAR_FACTURAS_CONTRARECIBO_DEFAULT", default)).ReturnsAsync(true);
        var apSvc = new AccountsPayableService(ctx, policyMock.Object);
        var today = DateTime.UtcNow.Date;

        ctx.AccountsReceivableInvoices.AddRange(
            new AccountsReceivableInvoice { CompanyId = companyId, CustomerId = 10, CustomerName = "Alfa SA", InvoiceFolio = "F-10", IssuedAtUtc = today.AddDays(-20), DueDateUtc = today.AddDays(3), TotalAmount = 1000m, OutstandingBalance = 1000m, CreatedBy = "seed" },
            new AccountsReceivableInvoice { CompanyId = companyId, CustomerId = 20, CustomerName = "Beta Excluido", InvoiceFolio = "F-20", IssuedAtUtc = today.AddDays(-30), DueDateUtc = today.AddDays(-5), TotalAmount = 500m, OutstandingBalance = 500m, CreatedBy = "seed" });

        var cred = new BeneficiaryMaster { CompanyId = companyId, BeneficiaryCode = "P801", LegalName = "Acreedor SA", TaxId = "ACR010101AAA", IsVendor = false, IsCreditor = true };
        ctx.BeneficiaryMasters.Add(cred);
        await ctx.SaveChangesAsync();

        ctx.VendorInvoices.AddRange(
            new VendorInvoice { CompanyId = companyId, VendorId = cred.Id, VendorRfc = "ACR010101AAA", VendorLegalName = "Acreedor SA", Series = "P", Folio = "1", Uuid = Guid.NewGuid().ToString(), IssueDateUtc = today.AddDays(-40), DueDateUtc = today.AddDays(-10), Currency = "USD", TotalAmount = 800m, CurrentBalance = 800m, ContraReciboFolio = "CR-801" },
            new VendorInvoice { CompanyId = companyId, VendorId = 802, VendorRfc = "NOC010101BBB", VendorLegalName = "Sin ContraRecibo", Series = "P", Folio = "2", Uuid = Guid.NewGuid().ToString(), IssueDateUtc = today, DueDateUtc = today.AddDays(5), Currency = "MXN", TotalAmount = 400m, CurrentBalance = 400m });
        await ctx.SaveChangesAsync();

        var badInterval = await colSvc.QueryDynamicCollectionForecastLegacyAsync(companyId, intervalDays: 0);
        badInterval.ErrorCode.Should().Be("INVALID_INTERVAL");
        var dyn = await colSvc.QueryDynamicCollectionForecastLegacyAsync(companyId, cutoffDateUtc: today, intervalDays: 7, showDetail: true);
        dyn.Value!.GrandTotal.Should().Be(1500m);
        dyn.Value.DetailRows.Should().HaveCount(2);

        // Exclusion filter ExCliente removes "Beta Excluido"
        var proj = await colSvc.QueryScheduledCollectionsProjectionLegacyAsync(
            companyId, today.AddDays(-10), today.AddDays(10), "MES", excludeCustomers: "Beta Excluido");
        proj.Value!.GrandTotalAmount.Should().Be(1000m);

        // L1008 defaults onlyWithContraRecibo from rule -> filters out invoice without contra-recibo
        var payForecast = await apSvc.QueryVendorPaymentForecastLegacyAsync(companyId, includeSupplier: false, includeCreditor: true, includeDetail: true);
        payForecast.Value!.ContraReciboDefaultLocked.Should().BeTrue();
        payForecast.Value.TotalUsdSum.Should().Be(800m);
        payForecast.Value.Rango1Sum.Should().Be(800m);
        payForecast.Value.DetailRows.Should().ContainSingle(d => d.HasContraRecibo);
    }
}
