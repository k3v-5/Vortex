using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Application.Features.Accounting.Validators;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Features.FleetTeams.Validators;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0125ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private TollAndTagService CreateTollService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITollAndTagPolicy>(It.IsAny<int>())).Returns(new DefaultTollAndTagPolicy());
        return new TollAndTagService(
            db, pp.Object,
            new CreateHighwayTollBoothValidator(),
            new UpdateHighwayTollBoothValidator(),
            new CreateElectronicTollTagValidator(),
            new UpdateElectronicTollTagValidator(),
            new CreateTollRouteConfigValidator(),
            new UpdateTollRouteConfigValidator(),
            new CreateTollCrossRecordValidator(),
            new ReconcileTollCrossValidator(),
            new AssociateSatInvoiceUuidValidator(),
            new CreateTollDisputeClaimValidator(),
            new ResolveTollDisputeClaimValidator());
    }

    private FleetTeamAndCrewService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);

        return new FleetTeamAndCrewService(
            db, pp.Object, tenant.Object, NullLogger<FleetTeamAndCrewService>.Instance,
            new CreateOrUpdateFleetTeamCrewRequestValidator(),
            new CreateOrUpdateUnitStatusRequestValidator(),
            new RecordUnitStatusTransitionRequestValidator(),
            new CreateOrUpdateUnitGroupRequestValidator(),
            new CreateOrUpdateUnitCategoryRequestValidator(),
            new CreateOrUpdateForeignUnitRequestValidator(),
            new RegisterShiftLogRequestValidator(),
            new ModifyAssignedUnitOrOperatorRequestValidator());
    }

    [Fact]
    public async Task AbcCasetasAndCasetasCargadas_ValidateCrossingTypeAndDate_AndHandleBatchDelete()
    {
        using var db = CreateDbContext(nameof(AbcCasetasAndCasetasCargadas_ValidateCrossingTypeAndDate_AndHandleBatchDelete));
        var service = CreateTollService(db);

        var noCrossing = await service.SaveLegacyTollBoothAsync(new SaveLegacyTollBoothRequest(
            null, 1, "CAS-01", "Caseta Libramiento Norte", "Obs", "", true, 12, true, 1, "SCT-LN",
            50m, 110m, 180m, 230m, 290m, 340m, 390m, 440m, 490m, "casetas.u"));
        noCrossing.IsSuccess.Should().BeFalse();
        noCrossing.Error.Should().Be("Favor de seleccionar un tipo de cruce (Incorporación,Cruce,Salida).");

        var boothSaved = await service.SaveLegacyTollBoothAsync(new SaveLegacyTollBoothRequest(
            null, 1, "CAS-01", "Caseta Libramiento Norte", "Tramo 1", "Cruce", true, 12, true, 1, "SCT-LN",
            50m, 110m, 180m, 230m, 290m, 340m, 390m, 440m, 490m, "casetas.u"));
        boothSaved.IsSuccess.Should().BeTrue();
        boothSaved.Value.Message.Should().Be("Guardado Correctamente");
        boothSaved.Value.HasAgreement.Should().BeTrue();
        boothSaved.Value.HasTaxBreakdown.Should().BeTrue();

        var noDateCross = await service.SaveUnreconciledTollCrossAsync(new SaveUnreconciledTollCrossRequest(
            null, 1, "IAVE-9988", "T-202", null, "Caseta Libramiento Norte", "C-04", 290m, "C5", "PLZ-01", "SEQ-1", 1200m, "u"));
        noDateCross.IsSuccess.Should().BeFalse();
        noDateCross.Error.Should().Be("Capture la fecha");

        var c1 = await service.SaveUnreconciledTollCrossAsync(new SaveUnreconciledTollCrossRequest(
            null, 1, "IAVE-9988", "T-202", DateTime.UtcNow, "Caseta 1", "C-04", 290m, "C5", "PLZ-01", "SEQ-1", 1200m, "u"));
        var c2 = await service.SaveUnreconciledTollCrossAsync(new SaveUnreconciledTollCrossRequest(
            null, 1, "IAVE-9988", "T-202", DateTime.UtcNow, "Caseta 2", "C-02", 180m, "C5", "PLZ-02", "SEQ-2", 1020m, "u"));
        c1.IsSuccess.Should().BeTrue();
        c1.Value.Message.Should().Be("Caseta guardada correctamente");
        c2.IsSuccess.Should().BeTrue();

        var delBatch = await service.DeleteUnreconciledTollCrossBatchAsync(new[] { c1.Value.Id, c2.Value.Id }, 1, "u");
        delBatch.IsSuccess.Should().BeTrue();
        delBatch.Value.Should().Be("Caseta eliminada");

        var delBooth = await service.DeleteLegacyTollBoothAsync(boothSaved.Value.Id, 1, "u");
        delBooth.IsSuccess.Should().BeTrue();
        delBooth.Value.Should().Be("Eliminado Correctamente");
    }

    [Fact]
    public async Task AbcCatalogoCategoriaUnidad_ValidatesDescriptionAndReactivatesSoftDeletedByName()
    {
        using var db = CreateDbContext(nameof(AbcCatalogoCategoriaUnidad_ValidatesDescriptionAndReactivatesSoftDeletedByName));
        var service = CreateFleetService(db, 1);

        var emptyDesc = await service.SaveLegacyUnitCategoryAsync("CAT-01", "", true, null, 1, "fleet.u");
        emptyDesc.IsSuccess.Should().BeFalse();
        emptyDesc.Error.Should().Be("El campo Descripcion es requerido.");

        var created = await service.SaveLegacyUnitCategoryAsync("CAT-TRK", "Tractocamión Quinta Rueda", true, null, 1, "fleet.u");
        created.IsSuccess.Should().BeTrue();
        created.Value.Message.Should().Be("Guardado correctamente");

        var deleted = await service.DeleteLegacyUnitCategoryAsync(created.Value.Category.Id, 1, "fleet.u");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Eliminado correctamente");

        // Re-inserting same description reactivates previously deleted category ID cleanly
        var reactivated = await service.SaveLegacyUnitCategoryAsync("CAT-TRK", "Tractocamión Quinta Rueda", true, null, 1, "fleet.u");
        reactivated.IsSuccess.Should().BeTrue();
        reactivated.Value.Category.Id.Should().Be(created.Value.Category.Id);
        reactivated.Value.Category.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task AbcCatalogoConceptosSap_ValidatesRequiredFieldsAndBlocksUsedConceptUpdatesOrDeletes()
    {
        using var db = CreateDbContext(nameof(AbcCatalogoConceptosSap_ValidatesRequiredFieldsAndBlocksUsedConceptUpdatesOrDeletes));
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IErpAccountingPolicy>(It.IsAny<int>())).Returns(new DefaultErpAccountingPolicy());
        var service = new ErpAccountingService(db, pp.Object);

        (await service.SaveLegacySapConceptAsync(new SaveLegacySapConceptRequest(null, "", "C01", "Desc", null, null, null, null, "u"), 1))
            .Error.Should().Be("El tipo de concepto es obligatorio");
        (await service.SaveLegacySapConceptAsync(new SaveLegacySapConceptRequest(null, "GASTO", "", "Desc", null, null, null, null, "u"), 1))
            .Error.Should().Be("El codigo es obligatorio");
        (await service.SaveLegacySapConceptAsync(new SaveLegacySapConceptRequest(null, "GASTO", "C01", "", null, null, null, null, "u"), 1))
            .Error.Should().Be("El campo descripcion es obligatorio");

        var sapFree = await service.SaveLegacySapConceptAsync(new SaveLegacySapConceptRequest(null, "GASTO", "SAP-FREE", "Maniobra Libre", "601-01", "CC1", "W1", "Libre", "u"), 1);
        sapFree.IsSuccess.Should().BeTrue();
        sapFree.Value.Message.Should().Be("Guardado con exito");

        var delFree = await service.DeleteLegacySapConceptAsync(sapFree.Value.Id, 1, "u");
        delFree.IsSuccess.Should().BeTrue();
        delFree.Value.Should().Be("Se eliminó el Concepto correctamente.");

        var sapUsed = await service.SaveLegacySapConceptAsync(new SaveLegacySapConceptRequest(null, "GASTO", "SAP-USED-99", "Combustible Ruta", "501-01", "CC2", "C1", "Ruta", "u"), 1);
        db.InProcessAccountingVouchers.Add(new InProcessAccountingVoucher
        {
            CompanyId = 1,
            VoucherFolio = "POL-SAP-1",
            ConceptDescription = "Póliza cargo SAP-USED-99 ruta norte",
            Status = "APLICADA",
            IsBalanced = true
        });
        await db.SaveChangesAsync();

        var editBlocked = await service.SaveLegacySapConceptAsync(new SaveLegacySapConceptRequest(sapUsed.Value.Id, "GASTO", "SAP-USED-99", "Modificado", "501-01", "CC2", "C1", "M", "u"), 1);
        editBlocked.IsSuccess.Should().BeFalse();
        editBlocked.Error.Should().Be("El Concepto SAP ya ha sido utilizado. No es posible modificar");

        var delBlocked = await service.DeleteLegacySapConceptAsync(sapUsed.Value.Id, 1, "u");
        delBlocked.IsSuccess.Should().BeFalse();
        delBlocked.Error.Should().Be("El Concepto SAP ya ha sido utilizado. No es posible eliminar.");
    }

    [Fact]
    public async Task AbcCatalogoServiciosPatio_SavesAndDeletesPreventiveYardServiceIntervals()
    {
        using var db = CreateDbContext(nameof(AbcCatalogoServiciosPatio_SavesAndDeletesPreventiveYardServiceIntervals));
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<IYardYmsPolicy>(It.IsAny<int>())).Returns(new DefaultYardYmsPolicy());
        var service = new YardOperationsYmsService(db, pp.Object, NullLogger<YardOperationsYmsService>.Instance);

        var saved = await service.SaveLegacyParkingServiceAsync(new SaveLegacyParkingServiceRequest(
            null, "Lavado de Unidad y Chasis", "EVENTO", 5000, 10000, 500, 200, 450m, true, "patio.u"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Se guardó correctamente.");
        saved.Value.FirstService.Should().Be(5000);
        saved.Value.EveryService.Should().Be(10000);
        saved.Value.Alert1.Should().Be(500);
        saved.Value.Alert2.Should().Be(200);

        var delRes = await service.DeleteLegacyParkingServiceAsync(saved.Value.Id, "patio.u");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se eliminó correctamente.");
    }
}
