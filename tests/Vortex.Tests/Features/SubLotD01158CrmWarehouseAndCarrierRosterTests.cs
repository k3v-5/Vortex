using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01158CrmWarehouseAndCarrierRosterTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01158CrmWh_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static CommercialAgreementsPricingService CreatePricingService(VortexDbContext db) =>
        new(db, new Mock<ITenantPolicyProvider>().Object, NullLogger<CommercialAgreementsPricingService>.Instance);

    private static CorporateGovernanceService CreateGovService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        return new CorporateGovernanceService(db, new Mock<ITenantPolicyProvider>().Object, tenantMock.Object, NullLogger<CorporateGovernanceService>.Instance);
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(1);
        return new FleetMasterService(
            db, new Mock<ITenantPolicyProvider>().Object, tenantMock.Object, NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());
    }

    [Fact]
    public async Task L830AndL833_CrmCompaniesAndPermitCarrierRoster_ShouldFilterAndDetectExpiredInsurance()
    {
        await using var db = CreateDb();
        var crmSvc = CreatePricingService(db);
        var fleetSvc = CreateFleetService(db);

        var co = await crmSvc.SaveCrmCompanyLegacyAsync(new SaveCrmCompanyDirectoryLegacyRequest(
            1, 0, "Logistica Bajio", "Logistica Bajio SA", "LBA101010AA1", 2, "CLIENTE PROSPECTO",
            "Automotriz", "4491112233", "ventas@bajio.mx", null, "Referido", "Ejecutivo MTY", "ACTIVA", "Laura", "admin"));
        co.IsSuccess.Should().BeTrue();

        var listCrm = await crmSvc.ListCrmCompaniesLegacyAsync(1, taxRfc: "LBA101010AA1");
        listCrm.Value.Should().ContainSingle(c => c.CommercialName == "Logistica Bajio");

        await fleetSvc.UpsertPermitCarrierEquipmentLegacyAsync(new UpsertPermitCarrierEquipmentLegacyRequest(
            1, "PERM-01", "AB1234", "2024", "T3-S2", "Raul Gomez", "LIC-9988", "REM-1", "Qualitas", "POL-100",
            DateTime.UtcNow.AddDays(-3), "ACTIVO", "admin"));

        var roster = await fleetSvc.ListPermitCarrierEquipmentRosterLegacyAsync(1, filter: "PERM-01");
        roster.IsSuccess.Should().BeTrue();
        roster.Value.Should().ContainSingle(r => r.IsInsuranceExpired && r.DriverLicenseNumber == "LIC-9988");
    }

    [Fact]
    public async Task L831_WarehousePurchaseEntries_ShouldBlockReturnWhenCxPPolicyAppliedAndComputeUniqueOrders()
    {
        await using var db = CreateDb();
        var svc = CreateGovService(db);

        var applied = await svc.UpsertWarehousePurchaseEntryLegacyAsync(new UpsertWarehousePurchaseEntryLegacyRequest(
            1, "OC-100", "Refacciones Norte", "FIL-01", "Filtro Aceite", "T-01", 3, "Almacen Central",
            "FAC-99", DateTime.UtcNow, 10m, 10m, "ENTREGADO", true, "admin"));

        var editable = await svc.UpsertWarehousePurchaseEntryLegacyAsync(new UpsertWarehousePurchaseEntryLegacyRequest(
            1, "OC-101", "Llantera Sur", "LL-22", "Llanta 295/75R22.5", "T-02", 3, "Almacen Central",
            null, DateTime.UtcNow, 8m, 5m, "PARCIALMENTE ENTREGADO", false, "admin"));

        var query = await svc.QueryWarehousePurchaseEntriesLegacyAsync(1, onlyPending: false);
        query.Value!.UniqueOrdersCount.Should().Be(2);

        var blocked = await svc.ReturnWarehouseEntryToPendingLegacyAsync(1, applied.Value!.Id, "admin");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CXP_POLICY_APPLIED");

        var returned = await svc.ReturnWarehouseEntryToPendingLegacyAsync(1, editable.Value!.Id, "admin");
        returned.IsSuccess.Should().BeTrue();
        returned.Value!.EntryStatus.Should().Be("AUTORIZADA");
        returned.Value.PendingDiffQty.Should().Be(8m);
    }
}
