using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01100FleetAndWageParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    [Fact]
    public async Task L485_AbcSuspensionNeumaticaRemolque_Should_SaveEvaluatePolicyUpdateAndSoftDelete()
    {
        using var db = CreateDb("D01100_Suspension");
        const long cid = 61;
        var service = new TrailerAirBrakeAndSuspensionService(
            db,
            new ITrailerAirBrakeAndSuspensionPolicy[] { new DefaultTrailerAirBrakeAndSuspensionPolicy() },
            NullLogger<TrailerAirBrakeAndSuspensionService>.Instance);

        var inserted = await service.SaveSuspensionCalibrationLegacyAsync(
            cid,
            new SaveSuspensionCalibrationLegacyRequest(
                null, cid, null, "REM-6101", "NeumaticaHendrickson", 381.0m, 382.0m, "BUENA", "OPERATIVO", 0.1m, "TEC-UNO"),
            "TEC-UNO");

        inserted.IsSuccess.Should().BeTrue();
        inserted.Value!.ActionResult.Should().Be(1);
        inserted.Value.Calibration.Status.Should().Be("CALIBRADA");
        db.TrailerBrakeAuditLogs.Count(a => a.EntityId == inserted.Value.Calibration.Id && a.Action == "CALIBRACION_SUSPENSION").Should().Be(1);

        var updated = await service.SaveSuspensionCalibrationLegacyAsync(
            cid,
            new SaveSuspensionCalibrationLegacyRequest(
                inserted.Value.Calibration.Id, cid, null, "REM-6101", "NeumaticaHendrickson", 381.0m, 415.0m, "BUENA", "OPERATIVO", 0.2m, "TEC-DOS"),
            "TEC-DOS");

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.ActionResult.Should().Be(0);
        updated.Value.Calibration.Status.Should().Be("REQUIERE_NIVELACION");
        db.TrailerBrakeAuditLogs.Count(a => a.EntityId == inserted.Value.Calibration.Id && a.Action == "ACTUALIZACION_CALIBRACION_SUSPENSION").Should().Be(1);

        var deleted = await service.DeleteSuspensionCalibrationLegacyAsync(cid, inserted.Value.Calibration.Id, "SUP61");
        deleted.IsSuccess.Should().BeTrue();
        var record = await db.SuspensionCalibrations.IgnoreQueryFilters().FirstAsync(s => s.Id == inserted.Value.Calibration.Id);
        record.IsDeleted.Should().BeTrue();
        record.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public async Task L486_AbcTabuladorPagoOperador_Should_RejectWhitespaceAndDuplicates_AndBlockDeleteWithActiveRules()
    {
        using var db = CreateDb("D01100_WageScale");
        const int cid = 62;
        var service = new OperatorCompensationService(db, Mock.Of<ITenantPolicyProvider>());

        var validator = new SaveOperatorWageScaleLegacyRequestValidator();
        (await validator.ValidateAsync(new SaveOperatorWageScaleLegacyRequest(null, cid, "   ", "Desc", null, null, null, "ADM")))
            .IsValid.Should().BeFalse();

        var whitespaceFail = await service.SaveWageScaleLegacyAsync(
            cid, new SaveOperatorWageScaleLegacyRequest(null, cid, "   ", "Tarifa", null, null, null, "ADM"), "ADM");
        whitespaceFail.IsSuccess.Should().BeFalse();

        var inserted = await service.SaveWageScaleLegacyAsync(
            cid,
            new SaveOperatorWageScaleLegacyRequest(null, cid, "Tabulador Foraneo 2026", "Tarifa por kilometro recorrido", "TAB-FOR-26", "KILOMETER", new DateTime(2026, 1, 1), "ADM"),
            "ADM");
        inserted.IsSuccess.Should().BeTrue();
        inserted.Value!.ActionResult.Should().Be(1);
        var scaleId = inserted.Value.WageScale.Id;

        var duplicateFail = await service.SaveWageScaleLegacyAsync(
            cid,
            new SaveOperatorWageScaleLegacyRequest(null, cid, "tabulador foraneo 2026", "Otro", null, null, null, "ADM"),
            "ADM");
        duplicateFail.IsSuccess.Should().BeFalse();
        duplicateFail.Error.Should().Be("Ya existe un tabulador con el mismo nombre.");

        var updated = await service.SaveWageScaleLegacyAsync(
            cid,
            new SaveOperatorWageScaleLegacyRequest(scaleId, cid, "Tabulador Foraneo Premium", "Tarifa actualizada", null, null, null, "ADM"),
            "ADM");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.ActionResult.Should().Be(0);
        updated.Value.WageScale.Name.Should().Be("Tabulador Foraneo Premium");

        var rule = new OperatorWageMatrixRule
        {
            CompanyId = cid,
            WageScaleId = scaleId,
            RuleName = "Tramo 0-500",
            MinKilometers = 0,
            MaxKilometers = 500,
            LoadedRatePerKmPrimaryOperator = 4.20m,
            EffectiveFrom = new DateTime(2026, 1, 1),
            IsActive = true
        };
        db.OperatorWageMatrixRules.Add(rule);
        await db.SaveChangesAsync();

        var blockedDelete = await service.DeleteWageScaleLegacyAsync(cid, scaleId, "ADM");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("No se puede eliminar el tabulador porque tiene reglas de tarifa asociadas.");

        rule.IsDeleted = true;
        await db.SaveChangesAsync();

        var deletedOk = await service.DeleteWageScaleLegacyAsync(cid, scaleId, "ADM");
        deletedOk.IsSuccess.Should().BeTrue();
        (await service.GetWageScaleLegacyByIdAsync(cid, scaleId)).IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task L487_AbcTalachas_Should_SaveRepairCatalog_EnforceMutualPaymentRule_AndSoftDelete()
    {
        using var db = CreateDb("D01100_Talachas");
        const int cid = 63;

        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<ITireLifecycleTelemetryPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTireLifecycleTelemetryPolicy());
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.SetupGet(t => t.CurrentCompanyId).Returns(cid);

        var service = new TireLifecycleTelemetryService(
            db,
            policyMock.Object,
            tenantCtx.Object,
            Mock.Of<IValidator<CreateTireAxleSchemePositionDto>>(),
            Mock.Of<IValidator<CreateTireModelDesignDto>>(),
            Mock.Of<IValidator<CreateTireSpecificationDto>>(),
            Mock.Of<IValidator<MountTireRequestDto>>(),
            Mock.Of<IValidator<DismountTireRequestDto>>(),
            Mock.Of<IValidator<CreateTireDamageDiagnosisDto>>(),
            Mock.Of<IValidator<CreateRoadsideEmergencyServiceDto>>(),
            Mock.Of<IValidator<CreateRetreadBatchItemDto>>());

        var repairType = await service.SaveTirePatchRepairTypeLegacyAsync(
            cid, new SaveTirePatchRepairTypeRequest(null, cid, "PARCHE FRIO", "Vulcanizado en frio", 450m, "SUP63"), "SUP63");
        repairType.IsSuccess.Should().BeTrue();

        var dupRepairType = await service.SaveTirePatchRepairTypeLegacyAsync(
            cid, new SaveTirePatchRepairTypeRequest(null, cid, "parche frio", "Duplicado", 450m, "SUP63"), "SUP63");
        dupRepairType.IsSuccess.Should().BeFalse();

        var validator = new SaveTireRoadsideRepairLegacyRequestValidator();
        var bothCheckedReq = new SaveTireRoadsideRepairLegacyRequest(
            null, cid, 90, "Talachera Km 120", 15, "Operador Norte", "LL-9001", "TR-100", 3,
            "Carretera 57 Km 120", DateTime.UtcNow, repairType.Value!.Id, null, 650m,
            "evidencia.jpg", "AQIDBA==", true, true, "SUP63");

        (await validator.ValidateAsync(bothCheckedReq)).IsValid.Should().BeFalse();
        var mutualFail = await service.SaveRoadsideRepairLegacyAsync(cid, bothCheckedReq, "SUP63");
        mutualFail.IsSuccess.Should().BeFalse();
        mutualFail.Error.Should().Be("No se puede marcar simultáneamente reembolso a operador y pago a proveedor.");

        var validReq = bothCheckedReq with { OperatorReimbursement = false, SupplierPayment = true };
        var saved = await service.SaveRoadsideRepairLegacyAsync(cid, validReq, "SUP63");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.ActionResult.Should().Be(1);
        saved.Value.Repair.ServiceFolio.Should().StartWith("TAL-");
        saved.Value.Repair.RepairTypeName.Should().Be("PARCHE FRIO");
        saved.Value.Repair.HasEvidencePhoto.Should().BeTrue();
        saved.Value.Repair.SupplierPayment.Should().BeTrue();
        saved.Value.Repair.DigitalSealSha256.Should().NotBeNullOrWhiteSpace();

        var updated = await service.SaveRoadsideRepairLegacyAsync(
            cid,
            validReq with { Id = saved.Value.Repair.Id, Cost = 720m, RouteLocation = "Carretera 57 Km 124" },
            "SUP63");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.ActionResult.Should().Be(0);
        updated.Value.Repair.Cost.Should().Be(720m);

        var filtered = await service.ListRoadsideRepairsLegacyAsync(cid, 15, 90);
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value!.Should().ContainSingle(r => r.Id == saved.Value.Repair.Id);

        (await service.DeleteRoadsideRepairLegacyAsync(cid, saved.Value.Repair.Id, "SUP63")).IsSuccess.Should().BeTrue();
        (await service.GetRoadsideRepairLegacyByIdAsync(cid, saved.Value.Repair.Id)).IsSuccess.Should().BeFalse();
    }
}
