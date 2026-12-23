using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0143ParityTests
{
    private const int TenantAlpha = 1;
    private const int TenantBeta = 2;

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    private static EcmTelematicsAndGpsService CreateEcmService(VortexDbContext db, int companyId = TenantAlpha)
    {
        var mockTenant = new Mock<ITenantContext>();
        mockTenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        mockTenant.Setup(t => t.CurrentUser).Returns("TESTER");

        return new EcmTelematicsAndGpsService(
            db,
            mockTenant.Object,
            Array.Empty<IEcmTelematicsAndGpsPolicy>(),
            new RegisterEcmDownloadRequestValidator(),
            new ReviewEcmAuditRequestValidator(),
            new AuthorizeExtractionCostRequestValidator(),
            new LogCriticalEngineEventRequestValidator(),
            new RegisterExternalGpsHardwareRequestValidator(),
            new RequestHardwareReplacementRequestValidator(),
            new ConfirmHardwareInstallationRequestValidator(),
            new UploadEcmAttachmentRequestValidator(),
            NullLogger<EcmTelematicsAndGpsService>.Instance
        );
    }

    [Fact]
    public async Task SaveEcmTelematicsDownloadLegacy_ValidatesRequiredBase_And_PersistsSuccessfully()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateEcmService(db);

        // Validation: UserBaseId <= 0 must fail with "Base es necesario."
        var invalidReq = new SaveEcmTelematicsDownloadLegacyRequest(
            null, 101, 201, null, DateTime.UtcNow, 95.5m, 3.5m, 120.0m, 10.0m, 245.0m,
            1500.0m, 1510.0m, 10.0m, 245.0m, 3200.0m, 1490.0m, 2.14m, 24.50m,
            false, 150000, 45.0m, 71.1m, 0, 500.0m, TenantAlpha, "TESTER"
        );
        var invalidRes = await service.SaveEcmTelematicsDownloadLegacyAsync(invalidReq);
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Be("Base es necesario.");

        // Valid Request
        var validReq = invalidReq with { UserBaseId = 5 };
        var validRes = await service.SaveEcmTelematicsDownloadLegacyAsync(validReq);
        validRes.IsSuccess.Should().BeTrue();
        validRes.Value.Id.Should().BeGreaterThan(0);
        validRes.Value.FuelEfficiency.Should().Be(2.14m);
        validRes.Value.UserBaseId.Should().Be(5);

        var inDb = await db.EcmTelematicsDownloadRecords.FirstOrDefaultAsync(d => d.Id == validRes.Value.Id);
        inDb.Should().NotBeNull();
        inDb!.Status.Should().Be("ACTIVO");
        inDb.UnitId.Should().Be(101);
    }

    [Fact]
    public async Task DeleteEcmTelematicsDownloadLegacy_SoftDeletes_And_ReturnsLegacyMessage()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateEcmService(db);

        var entity = new EcmTelematicsDownloadRecord
        {
            CompanyId = TenantAlpha,
            UnitId = 55,
            DriverId = 88,
            UserBaseId = 2,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TESTER"
        };
        db.EcmTelematicsDownloadRecords.Add(entity);
        await db.SaveChangesAsync();

        var deleteRes = await service.DeleteEcmTelematicsDownloadLegacyAsync(TenantAlpha, entity.Id, "TESTER");
        deleteRes.IsSuccess.Should().BeTrue();
        deleteRes.Value.Should().Be("Descarga ECM eliminada con éxito.");

        var deleted = await db.EcmTelematicsDownloadRecords.IgnoreQueryFilters().FirstOrDefaultAsync(d => d.Id == entity.Id);
        deleted.Should().NotBeNull();
        deleted!.IsDeleted.Should().BeTrue();
        deleted.Status.Should().Be("ELIMINADO");
    }

    [Fact]
    public async Task LinkAndUnlinkEcmDieselCharge_ManagesLinks_And_ReturnsCanonicalMessages()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateEcmService(db);

        var linkReq = new LinkEcmDieselChargeLegacyRequest(301, 12, 55, TenantAlpha, "TESTER");
        var linkRes = await service.LinkEcmDieselChargeLegacyAsync(linkReq);
        linkRes.IsSuccess.Should().BeTrue();
        linkRes.Value.Should().Be("Relación de carga y descarga guardada correctamente.");

        var linkInDb = await db.EcmFuelChargeLinkRecords.FirstOrDefaultAsync(l => l.DieselChargeId == 301);
        linkInDb.Should().NotBeNull();
        int linkId = linkInDb!.Id;

        var unlinkRes = await service.UnlinkEcmDieselChargeLegacyAsync(TenantAlpha, linkId, "TESTER");
        unlinkRes.IsSuccess.Should().BeTrue();
        unlinkRes.Value.Should().Be($"El registro <b>{linkId}</b> fue eliminado de los asignados!.");

        var unlinked = await db.EcmFuelChargeLinkRecords.IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == linkId);
        unlinked.Should().NotBeNull();
        unlinked!.IsDeleted.Should().BeTrue();
        unlinked.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task SaveMeasurementDeviceLegacy_ValidatesRequiredFields_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var service = CreateEcmService(db);

        // Required name
        var emptyName = new SaveMeasurementDeviceLegacyRequest(null, "", "Termómetro digital", "°C", TenantAlpha, "TESTER");
        var res1 = await service.SaveMeasurementDeviceLegacyAsync(emptyName);
        res1.IsSuccess.Should().BeFalse();
        res1.Error.Should().Be("El campo <b>Nombre</b> es requerido.");

        // Required description
        var emptyDesc = new SaveMeasurementDeviceLegacyRequest(null, "TERM-01", "", "°C", TenantAlpha, "TESTER");
        var res2 = await service.SaveMeasurementDeviceLegacyAsync(emptyDesc);
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Be("El campo <b>Descripción</b> es requerido.");

        // Required unit of measure
        var emptyUom = new SaveMeasurementDeviceLegacyRequest(null, "TERM-01", "Termómetro digital", "", TenantAlpha, "TESTER");
        var res3 = await service.SaveMeasurementDeviceLegacyAsync(emptyUom);
        res3.IsSuccess.Should().BeFalse();
        res3.Error.Should().Be("El campo <b>Unidad de Medida</b> es requerido.");

        // Valid save
        var validReq = new SaveMeasurementDeviceLegacyRequest(null, "TERM-01", "Termómetro digital", "°C", TenantAlpha, "TESTER");
        var saveRes = await service.SaveMeasurementDeviceLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.Nombre.Should().Be("TERM-01");

        // Delete
        var delRes = await service.DeleteMeasurementDeviceLegacyAsync(TenantAlpha, saveRes.Value.Id, "TESTER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Registro eliminado correctamente");

        var deleted = await db.MeasurementDeviceCatalogRecords.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Id == saveRes.Value.Id);
        deleted.Should().NotBeNull();
        deleted!.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task FuelDieselPriceLegacy_Saves_Updates_Lists_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var mockPolicy = new Mock<ITenantPolicyProvider>();
        var service = new FuelAndDieselService(db, mockPolicy.Object, NullLogger<FuelAndDieselService>.Instance);

        // Negative cost validation
        var negReq = new SaveFuelDieselPriceLegacyRequest(null, "DIESEL", -1.5m, 22.0m, DateTime.UtcNow, 10, "PEMEX", TenantAlpha, "TESTER");
        var negRes = await service.SaveFuelDieselPriceLegacyAsync(negReq);
        negRes.IsSuccess.Should().BeFalse();
        negRes.Error.Should().Be("El costo no puede ser negativo.");

        // Valid insert
        var validReq = new SaveFuelDieselPriceLegacyRequest(null, "DIESEL", 24.50m, 21.80m, DateTime.UtcNow, 10, "PEMEX", TenantAlpha, "TESTER");
        var saveRes = await service.SaveFuelDieselPriceLegacyAsync(validReq);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Id.Should().BeGreaterThan(0);
        saveRes.Value.CostoInterior.Should().Be(24.50m);
        saveRes.Value.CostoFrontera.Should().Be(21.80m);

        // List active prices
        var listRes = await service.GetFuelDieselPricesLegacyAsync(TenantAlpha);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].Id.Should().Be(saveRes.Value.Id);

        // Soft delete
        var delRes = await service.DeleteFuelDieselPriceLegacyAsync(TenantAlpha, saveRes.Value.Id, "TESTER");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("¡El registro se ha eliminado!");

        var deleted = await db.FuelDieselCostPriceRecords.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == saveRes.Value.Id);
        deleted.Should().NotBeNull();
        deleted!.IsDeleted.Should().BeTrue();
        deleted.Status.Should().Be("ELIMINADO");
    }
}
