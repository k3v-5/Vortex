using System;
using System.Linq;
using System.Text;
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

public class SubLotD01102TelephonyParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static MobileTelephonyService CreateService(VortexDbContext db, int cid = 1) =>
        new(
            db,
            Mock.Of<ITenantContext>(t => t.CurrentCompanyId == cid && t.CurrentUser == "tester"),
            Mock.Of<ITenantPolicyProvider>(),
            NullLogger<MobileTelephonyService>.Instance);

    [Fact]
    public async Task L497_AbcTelefoniaAccesorios_Should_NormalizeUpper_PreventDuplicateSerial_AndBlockDeleteWhenAssigned()
    {
        using var db = CreateDb("D01102_Accesorios");
        const int cid = 31;
        var service = CreateService(db, cid);

        var created = await service.SaveAccessoryLegacyAsync(new(
            0, cid, "cargador", "motorola", "sn-acc-001", "nuevo", "cargador turbo 30w",
            459.50m, "distribuidor norte", DateTime.UtcNow.Date, null, null, "nota", "usr"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.AccessoryType.Should().Be("CARGADOR");
        created.Value.Brand.Should().Be("MOTOROLA");
        created.Value.SerialNumber.Should().Be("SN-ACC-001");
        created.Value.CommercialValue.Should().Be(459.50m);

        var duplicateSerial = await service.SaveAccessoryLegacyAsync(new(
            0, cid, "FUNDA", "OTRA", "SN-ACC-001", "NUEVO", "DUPLICADO",
            100m, "PROV", DateTime.UtcNow.Date, null, null, null, "usr"));
        duplicateSerial.IsSuccess.Should().BeFalse();

        var updated = await service.SaveAccessoryLegacyAsync(new(
            created.Value.Id, cid, "cargador", "motorola", "sn-acc-001", "usado", "actualizado",
            399.99m, "distribuidor", DateTime.UtcNow.Date, "ASIGNADO", null, null, "usr"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.CommercialValue.Should().Be(399.99m);

        var blocked = await service.DeleteAccessoryLegacyAsync(cid, created.Value.Id, "usr");
        blocked.IsSuccess.Should().BeFalse();
        blocked.Error.Should().Contain("asignado");

        var free = await service.SaveAccessoryLegacyAsync(new(
            created.Value.Id, cid, "cargador", "motorola", "sn-acc-001", "bueno", "liberado",
            399.99m, "distribuidor", DateTime.UtcNow.Date, "DISPONIBLE", null, null, "usr"));
        free.IsSuccess.Should().BeTrue();

        var deleted = await service.DeleteAccessoryLegacyAsync(cid, created.Value.Id, "usr");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L498_AbcTelefoniaAsignacion_Should_ManageDeviceChipSwap_Accessories_Documents_AndCascadeRelease()
    {
        using var db = CreateDb("D01102_Asignacion");
        const int cid = 32;
        var emp = new Employee(1, cid, "EMP-32", "Raul", null, "Castro", null, "CASR880101XXX", "CASR880101HNLXXX01", "SUPERVISOR", "r@vortex.test", "8110000032");
        var device = new MobileTelephonyDevice { CompanyId = cid, Brand = "SAMSUNG", Model = "A54", Imei = "356999000111222", SerialNumber = "DEV-1", CommercialValue = 7500m, Status = "DISPONIBLE" };
        var chip = new MobileTelephonySimChip { CompanyId = cid, SimCardIccid = "895202000000000001", PhoneNumber = "8112345678", CarrierCompany = "TELCEL", BillingCutoffDay = 15, Status = "DISPONIBLE" };
        db.Employees.Add(emp);
        db.MobileTelephonyDevices.Add(device);
        db.MobileTelephonySimChips.Add(chip);
        await db.SaveChangesAsync();

        var service = CreateService(db, cid);
        var acc = await service.SaveAccessoryLegacyAsync(new(0, cid, "MANOS LIBRES", "JBL", "ACC-32", "NUEVO", "AUDIFONOS", 650m, "TIENDA", DateTime.UtcNow.Date, null, null, null, "usr"));
        acc.IsSuccess.Should().BeTrue();

        var assigned = await service.SaveAssignmentLegacyAsync(new(
            0, cid, emp.Id, chip.Id, device.Id, false, null, null, DateTime.UtcNow.Date, "ACTIVO", "Entrega inicial", "usr"));
        assigned.IsSuccess.Should().BeTrue();
        (await db.MobileTelephonyDevices.FindAsync(device.Id))!.Status.Should().Be("ASIGNADO");
        (await db.MobileTelephonySimChips.FindAsync(chip.Id))!.Status.Should().Be("ASIGNADO");

        var addAcc = await service.AddAccessoryToAssignmentLegacyAsync(new(cid, assigned.Value!.Id, acc.Value!.Id, "usr"));
        addAcc.IsSuccess.Should().BeTrue();
        (await db.MobileTelephonyAccessories.FindAsync(acc.Value.Id))!.Status.Should().Be("ASIGNADO");

        var tinyDoc = await service.UploadAssignmentDocumentLegacyAsync(new(cid, assigned.Value.Id, "RESPONSIVA", "tiny.bin", Convert.ToBase64String(new byte[] { 1, 2 }), "usr"));
        tinyDoc.IsSuccess.Should().BeFalse();

        var payload = Encoding.UTF8.GetBytes("PDF_RESPONSIVA_FIRMADA_D01102");
        var okDoc = await service.UploadAssignmentDocumentLegacyAsync(new(cid, assigned.Value.Id, "RESPONSIVA", "responsiva.pdf", Convert.ToBase64String(payload), "usr"));
        okDoc.IsSuccess.Should().BeTrue();

        var download = await service.DownloadAssignmentDocumentLegacyAsync(cid, assigned.Value.Id, okDoc.Value!.Id);
        download.IsSuccess.Should().BeTrue();
        download.Value!.Content.Should().Equal(payload);

        var detachDevice = await service.DetachDeviceFromAssignmentLegacyAsync(cid, assigned.Value.Id, "usr");
        detachDevice.IsSuccess.Should().BeTrue();
        (await db.MobileTelephonyDevices.FindAsync(device.Id))!.Status.Should().Be("DISPONIBLE");

        var deleted = await service.DeleteAssignmentLegacyAsync(cid, assigned.Value.Id, "usr");
        deleted.IsSuccess.Should().BeTrue();
        (await db.MobileTelephonySimChips.FindAsync(chip.Id))!.Status.Should().Be("DISPONIBLE");
        (await db.MobileTelephonyAccessories.FindAsync(acc.Value.Id))!.Status.Should().Be("DISPONIBLE");
    }

    [Fact]
    public async Task L499_AbcTelefoniaChip_Should_ManageCarrierCatalog_FullUpdate_DuplicateGuard_AndAssignedDeleteBlock()
    {
        using var db = CreateDb("D01102_Chips");
        const int cid = 33;
        var service = CreateService(db, cid);

        var carrier = await service.SaveCarrierCompanyLegacyAsync(new(0, cid, "TEL", "Telcel"));
        carrier.IsSuccess.Should().BeTrue();
        carrier.Value!.CarrierName.Should().Be("TELCEL");

        var chip1 = await service.SaveSimChipLegacyAsync(new(
            0, cid, null, "895202111111111111", "8180001122", "101", "TELCEL", 10, "CTA-1", "PADRE-1", DateTime.UtcNow.Date, null, null, null, null, null, true, "Chip 1", "usr"));
        chip1.IsSuccess.Should().BeTrue();

        var chip2 = await service.SaveSimChipLegacyAsync(new(
            0, cid, null, "895202222222222222", "8180003344", "102", "TELCEL", 12, "CTA-1", "PADRE-1", DateTime.UtcNow.Date, null, null, null, null, null, false, "Chip 2", "usr"));
        chip2.IsSuccess.Should().BeTrue();

        var dupPhone = await service.SaveSimChipLegacyAsync(new(
            chip2.Value!.Id, cid, null, "895202222222222222", "8180001122", "102", "TELCEL", 12, "CTA-1", "PADRE-1", DateTime.UtcNow.Date, null, null, null, null, null, false, "Dup", "usr"));
        dupPhone.IsSuccess.Should().BeFalse();

        var edited = await service.SaveSimChipLegacyAsync(new(
            chip1.Value!.Id, cid, null, "895202999999999999", "8180005566", "105", "AT&T", 20, "CTA-2", "PADRE-2", DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddMonths(12), null, null, "ASIGNADO", "internet.att", true, "Editado", "usr"));
        edited.IsSuccess.Should().BeTrue();
        edited.Value!.PhoneNumber.Should().Be("8180005566");

        var deleteBlocked = await service.DeleteSimChipLegacyAsync(cid, chip1.Value.Id, "usr");
        deleteBlocked.IsSuccess.Should().BeFalse();

        var deleteOk = await service.DeleteSimChipLegacyAsync(cid, chip2.Value.Id, "usr");
        deleteOk.IsSuccess.Should().BeTrue();
    }
}
