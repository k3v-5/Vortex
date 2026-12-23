using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01103TelephonyAndReeferParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static MobileTelephonyService CreateTelephonyService(VortexDbContext db, int cid) =>
        new(
            db,
            Mock.Of<ITenantContext>(t => t.CurrentCompanyId == cid && t.CurrentUser == "tester"),
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<MobileTelephonyService>.Instance);

    private static ReeferColdChainService CreateReeferService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<ReeferColdChainService>.Instance);

    [Fact]
    public async Task L500_AbcTelefoniaCuenta_Should_NormalizeUpper_PreventDuplicate_AndBlockDeleteWhenChipLinked()
    {
        using var db = CreateDb("D01103_Cuenta");
        const int cid = 41;
        var service = CreateTelephonyService(db, cid);

        var saved = await service.SaveCorporateAccountLegacyAsync(new(
            0, cid, "cta-00981", "cuenta madre flotilla", true, "telcel", 50000m, "activo", "nota", "ana"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.AccountNumber.Should().Be("CTA-00981");
        saved.Value.AccountDescription.Should().Be("CUENTA MADRE FLOTILLA");
        saved.Value.IsParentAccount.Should().BeTrue();

        var duplicate = await service.SaveCorporateAccountLegacyAsync(new(
            0, cid, "cta-00981", "otra", false, "telcel", 1000m, "activo", null, "ana"));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("CONFLICT");

        var updated = await service.SaveCorporateAccountLegacyAsync(new(
            saved.Value.Id, cid, "cta-00981", "cuenta madre actualizada", false, "att", 75000.25m, "activo", null, "ana"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.CreditLimitAmount.Should().Be(75000.25m);
        updated.Value.IsParentAccount.Should().BeFalse();

        var chip = new MobileTelephonySimChip
        {
            CompanyId = cid,
            SimCardIccid = "895202000000123",
            PhoneNumber = "5512345678",
            CorporateAccountId = saved.Value.Id,
            CorporateAccountNumber = "CTA-00981"
        };
        db.MobileTelephonySimChips.Add(chip);
        await db.SaveChangesAsync();

        var blocked = await service.DeleteCorporateAccountLegacyAsync(cid, saved.Value.Id, "ana");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");

        chip.IsDeleted = true;
        await db.SaveChangesAsync();

        var deleted = await service.DeleteCorporateAccountLegacyAsync(cid, saved.Value.Id, "ana");
        deleted.IsSuccess.Should().BeTrue();

        var missing = await service.GetCorporateAccountByIdLegacyAsync(cid, saved.Value.Id);
        missing.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task L501_AbcTelefoniaEquipos_Should_RejectFuturePurchaseDate_UpdateAllFields_AndBlockDeleteWhenAssigned()
    {
        using var db = CreateDb("D01103_Equipos");
        const int cid = 42;
        var service = CreateTelephonyService(db, cid);

        var futureDate = await service.SaveDeviceLegacyAsync(new(
            0, cid, "samsung", "galaxy a55", "358899001122334", "sn-1", "128gb", true,
            "exynos", "32mp", "50mp", 8999.90m, DateTime.UtcNow.AddDays(3), "telcel", "disponible",
            "SMARTPHONE", "Android 14", 100, "aa:bb", true, null, "luis"));
        futureDate.IsSuccess.Should().BeFalse();

        var created = await service.SaveDeviceLegacyAsync(new(
            0, cid, "samsung", "galaxy a55", "358899001122334", "sn-1", "128gb", true,
            "exynos", "32mp", "50mp", 8999.90m, DateTime.UtcNow.Date.AddDays(-2), "telcel", "disponible",
            "SMARTPHONE", "Android 14", 100, "aa:bb", true, null, "luis"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Imei.Should().Be("358899001122334");
        created.Value.Processor.Should().Be("EXYNOS");

        var updated = await service.SaveDeviceLegacyAsync(new(
            created.Value.Id, cid, "samsung", "galaxy a55 pro", "358899001122999", "sn-1-up", "256gb", false,
            "snapdragon", "40mp", "64mp", 9499.50m, DateTime.UtcNow.Date, "mayorista", "disponible",
            "SMARTPHONE", "Android 15", 98, "cc:dd", false, "editado", "luis"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Imei.Should().Be("358899001122999");
        updated.Value.SerialNumber.Should().Be("SN-1-UP");
        updated.Value.Processor.Should().Be("SNAPDRAGON");
        updated.Value.CommercialValue.Should().Be(9499.50m);

        var assignment = new MobileTelephonyAssignment
        {
            CompanyId = cid,
            AssignmentFolio = "ASG-100",
            DeviceId = created.Value.Id,
            EmployeeId = 10,
            EmployeeFullName = "OPERADOR UNO",
            Status = "ENTREGADO"
        };
        db.MobileTelephonyAssignments.Add(assignment);
        await db.SaveChangesAsync();

        var blocked = await service.DeleteDeviceLegacyAsync(cid, created.Value.Id, "luis");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");

        assignment.Status = "DEVUELTO";
        await db.SaveChangesAsync();

        var deleted = await service.DeleteDeviceLegacyAsync(cid, created.Value.Id, "luis");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L502_AbcTelefoniaPlan_Should_RejectNegativeRent_PreventDuplicate_AndBlockDeleteWhenLinked()
    {
        using var db = CreateDb("D01103_Planes");
        const int cid = 43;
        var service = CreateTelephonyService(db, cid);

        var negative = await service.SaveDataPlanLegacyAsync(new(
            0, cid, "plan invalido", "ilimitados", "ilimitados", "ilimitados", "15gb", -10m,
            "activo", true, 512, null, "marta"));
        negative.IsSuccess.Should().BeFalse();

        var saved = await service.SaveDataPlanLegacyAsync(new(
            0, cid, "flotilla 20gb", "ilimitados", "ilimitados", "ilimitados", "20gb", 499.95m,
            "activo", true, 512, "tarifa base", "marta"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.PlanName.Should().Be("FLOTILLA 20GB");
        saved.Value.MonthlyRentPrice.Should().Be(499.95m);

        var duplicate = await service.SaveDataPlanLegacyAsync(new(
            0, cid, "FLOTILLA 20GB", null, null, null, null, 200m, null, false, 256, null, "marta"));
        duplicate.IsSuccess.Should().BeFalse();

        var chip = new MobileTelephonySimChip
        {
            CompanyId = cid,
            SimCardIccid = "895202000000999",
            PhoneNumber = "5588997766",
            DataPlanId = saved.Value.Id
        };
        db.MobileTelephonySimChips.Add(chip);
        await db.SaveChangesAsync();

        var blocked = await service.DeleteDataPlanLegacyAsync(cid, saved.Value.Id, "marta");
        blocked.IsSuccess.Should().BeFalse();

        chip.IsDeleted = true;
        await db.SaveChangesAsync();

        var deleted = await service.DeleteDataPlanLegacyAsync(cid, saved.Value.Id, "marta");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L503_AbcTermografosReefer_Should_ManageSubTypeClasses_SubTypes_AndBlockReeferDeleteWhenInActiveTrip()
    {
        using var db = CreateDb("D01103_Reefer");
        const int cid = 44;
        var service = CreateReeferService(db);

        var cls = await service.SaveUnitSubTypeClassLegacyAsync(new(0, cid, "caja refrigerada 53", "activo", "carlos"), cid, "carlos");
        cls.IsSuccess.Should().BeTrue();
        cls.Value!.Name.Should().Be("CAJA REFRIGERADA 53");

        var subType = await service.SaveReeferUnitSubTypeLegacyAsync(new(
            0, cid, "thermo king dual zone", 30000, cls.Value.Id, true, true, "activo", "carlos"), cid, "carlos");
        subType.IsSuccess.Should().BeTrue();
        subType.Value!.IsRefrigerated.Should().BeTrue();
        subType.Value.SubTypeClassName.Should().Be("CAJA REFRIGERADA 53");

        var classBlocked = await service.DeleteUnitSubTypeClassLegacyAsync(cls.Value.Id, cid, "carlos");
        classBlocked.IsSuccess.Should().BeFalse();

        var asset = await service.CreateReeferUnitAssetAsync(new(
            "RF-901", "SN-RF-901", "THERMO_KING", "S-700", 2024, "R-452A", 2,
            120.5m, "CR-501", 200m, "861234567890123", "nota"), cid, "carlos");
        asset.IsSuccess.Should().BeTrue();

        var updatedAsset = await service.UpdateReeferUnitAssetLegacyAsync(new(
            asset.Value!.Id, cid, "rf-901b", "sn-rf-901b", "carrier", "vector 8600mt", 2025,
            "r-452a", 2, 150.25m, 20.5m, "cr-502", 220m, "861234567890123", "EN_RUTA",
            DateTime.UtcNow.Date, 500m, "ok", "carlos"), cid, "carlos");
        updatedAsset.IsSuccess.Should().BeTrue();
        updatedAsset.Value!.EquipmentCode.Should().Be("RF-901B");

        var activeTrip = new ColdChainTripOrder
        {
            CompanyId = cid,
            AssignmentOrderId = 500,
            AssignmentOrderFolio = "OA-500",
            ReeferUnitAssetId = asset.Value.Id,
            ReeferEquipmentCode = "RF-901B",
            ColdChainStatus = "OPTIMA"
        };
        db.ColdChainTripOrders.Add(activeTrip);
        await db.SaveChangesAsync();

        var assetBlocked = await service.DeleteReeferUnitAssetLegacyAsync(asset.Value.Id, cid, "carlos");
        assetBlocked.IsSuccess.Should().BeFalse();

        activeTrip.ColdChainStatus = "FINALIZADA";
        await db.SaveChangesAsync();

        (await service.DeleteReeferUnitAssetLegacyAsync(asset.Value.Id, cid, "carlos")).IsSuccess.Should().BeTrue();
        (await service.DeleteReeferUnitSubTypeLegacyAsync(subType.Value.Id, cid, "carlos")).IsSuccess.Should().BeTrue();
        (await service.DeleteUnitSubTypeClassLegacyAsync(cls.Value.Id, cid, "carlos")).IsSuccess.Should().BeTrue();
    }
}
