using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01112SpecialUnitsTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options, tenantMock.Object);
    }

    private static FleetUnitSpecialModesLegacyService CreateService(VortexDbContext db) =>
        new(
            db,
            NullLogger<FleetUnitSpecialModesLegacyService>.Instance,
            new SaveUnitMasterProfileLegacyRequestValidator(),
            new SaveUnitLandfillLegacyRequestValidator(),
            new SaveUnitCfdiStampingLegacyRequestValidator(),
            new SaveUnitGeneralFuelEfficiencyRequestValidator());

    [Fact]
    public async Task L554_AbcUnidadesMaster_ShouldSaveCirculationPortVerificationsAndReadCrewSnapshot()
    {
        await using var db = CreateDb("D01112_MasterProfile");
        var unit = new Unit
        {
            CompanyId = CompanyOne,
            EconomicNumber = "TR-554",
            Vin = "VIN554MASTER001",
            Plate = "554-ABC",
            Brand = "KENWORTH",
            ModelYear = 2024,
            UnitType = "TRACTOCAMION",
            Status = "DISPONIBLE"
        };
        db.Units.Add(unit);
        await db.SaveChangesAsync();

        db.FleetTeamCrews.Add(new FleetTeamCrew
        {
            CompanyId = CompanyOne,
            TeamCode = "EQ-554",
            Name = "Equipo Master 554",
            TractorUnitId = unit.Id,
            TractorUnitEconomicNumber = unit.EconomicNumber,
            PrimaryOperatorId = 10,
            PrimaryOperatorName = "Carlos Mendez",
            SecondaryOperatorName = "Luis Ortega",
            Trailer1EconomicNumber = "CAJ-101",
            Trailer2EconomicNumber = "CAJ-102",
            DollyEconomicNumber = "DOL-55"
        });
        await db.SaveChangesAsync();

        var service = CreateService(db);

        var invalidCov = await service.SaveUnitMasterProfileAsync(
            new SaveUnitMasterProfileLegacyRequest(unit.Id, CompanyOne, InsuranceCoverage: "COBERTURA_INVALIDA"),
            "auditor");
        invalidCov.IsSuccess.Should().BeFalse();
        invalidCov.ErrorCode.Should().Be("VALIDATION_ERROR");

        var saved = await service.SaveUnitMasterProfileAsync(
            new SaveUnitMasterProfileLegacyRequest(
                unit.Id,
                CompanyOne,
                StructureCode: "EST-09",
                MeasurementEquipment: "TELEMETRIA PRO",
                ReserveDieselLiters: 180.50m,
                IsProductionUnit: true,
                TenenciaNumber: "TEN-2026-554",
                TenenciaYear: 2026,
                TenenciaAmount: 4250.75m,
                CirculationCardNumber: "TC-998877",
                CirculationCardIssueDateUtc: new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Utc),
                TransponderNumber: "IAVE-778899",
                TransponderDateUtc: new DateTime(2026, 2, 12, 0, 0, 0, DateTimeKind.Utc),
                TransponderPlace: "MANZANILLO",
                ManzanilloPortRegNumber: "MZO-4411",
                ManzanilloPortRegDateUtc: new DateTime(2026, 2, 14, 0, 0, 0, DateTimeKind.Utc),
                InvoiceNumber: "FAC-5540",
                InvoiceDateUtc: new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc),
                InvoiceAmount: 2450000.00m,
                InsuranceCoverage: "AMPLIA",
                PolicyEndorsement: "END-900",
                DeductibleRcAmount: 15000m,
                DeductibleTruckAmount: 45000m,
                PeriodicVerifications:
                [
                    new("ENVIRONMENTAL", 1, "SEMESTRE 1", "VER1-001", new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), null, true),
                    new("ENVIRONMENTAL", 2, "SEMESTRE 2", "VER2-002", new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc), null, false),
                    new("PHYSICAL_MECHANICAL", 1, "FMS 1", "FMS1-001", new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc), null, true),
                    new("PHYSICAL_MECHANICAL", 2, "FMS 2", "FMS2-002", new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc), null, true)
                ]),
            "auditor");

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.PeriodicVerifications.Should().HaveCount(4);
        saved.Value.TenenciaAmount.Should().Be(4250.75m);
        saved.Value.InsuranceCoverage.Should().Be("AMPLIA");
        saved.Value.AssignedResources.PrimaryOperatorName.Should().Be("Carlos Mendez");
        saved.Value.AssignedResources.DollyEconomicNumber.Should().Be("DOL-55");

        var wrongTenant = await service.GetUnitMasterProfileAsync(CompanyTwo, unit.Id);
        wrongTenant.IsSuccess.Should().BeFalse();
        wrongTenant.ErrorCode.Should().Be("NOT_FOUND");

        var clearRes = await service.ClearUnitVerificationPeriodAsync(CompanyOne, unit.Id, "ENVIRONMENTAL", 2, "auditor");
        clearRes.IsSuccess.Should().BeTrue();

        var afterClear = await service.GetUnitMasterProfileAsync(CompanyOne, unit.Id);
        afterClear.Value!.PeriodicVerifications.Should().HaveCount(3);
    }

    [Fact]
    public async Task L556_AbcUnidadesRellenoSanitario_ShouldEnforceVinEcoWorkshopToggleAndActiveTripDeleteGuard()
    {
        await using var db = CreateDb("D01112_Landfill");
        var service = CreateService(db);

        var created = await service.SaveLandfillUnitAsync(
            new SaveUnitLandfillLegacyRequest(
                0,
                CompanyOne,
                "RS-101",
                "VINRS101000001",
                "RS-101-P",
                "TRACTOCAMION",
                "COMPACTADOR",
                "PESADO",
                "FREIGHTLINER",
                "M2-106",
                2023,
                "VERDE",
                "Unidad Relleno Norte",
                BusinessLineId: 12,
                UsesFleetCategory: true,
                LandfillPermitCode: "SEMARNAT-101",
                IsInWorkshop: true),
            "operaciones");

        created.IsSuccess.Should().BeTrue();
        created.Value!.IsInWorkshop.Should().BeTrue();
        created.Value.Status.Should().Be("TALLER");
        created.Value.BusinessLineId.Should().Be(12);
        created.Value.UsesFleetCategory.Should().BeTrue();

        var dupEco = await service.SaveLandfillUnitAsync(
            new SaveUnitLandfillLegacyRequest(0, CompanyOne, "RS-101", "VINOTHER1", "RS-999", "TRACTOCAMION", null, "PESADO", "MACK", "GRANITE", 2024),
            "operaciones");
        dupEco.IsSuccess.Should().BeFalse();
        dupEco.ErrorCode.Should().Be("CONFLICT");

        var dupVin = await service.SaveLandfillUnitAsync(
            new SaveUnitLandfillLegacyRequest(0, CompanyOne, "RS-102", "VINRS101000001", "RS-999", "TRACTOCAMION", null, "PESADO", "MACK", "GRANITE", 2024),
            "operaciones");
        dupVin.IsSuccess.Should().BeFalse();
        dupVin.ErrorCode.Should().Be("CONFLICT");
        dupVin.Error.Should().Contain("stp_Unidades_ValidaMismoVIN_v1");

        var dupPlate = await service.SaveLandfillUnitAsync(
            new SaveUnitLandfillLegacyRequest(0, CompanyOne, "RS-102", "VINRS102000002", "RS-101-P", "TRACTOCAMION", null, "PESADO", "MACK", "GRANITE", 2024),
            "operaciones");
        dupPlate.IsSuccess.Should().BeFalse();
        dupPlate.ErrorCode.Should().Be("CONFLICT");

        var exitWorkshop = await service.ToggleLandfillWorkshopStatusAsync(CompanyOne, created.Value.UnitId, false, "jefe_taller");
        exitWorkshop.IsSuccess.Should().BeTrue();
        exitWorkshop.Value!.Status.Should().Be("DISPONIBLE");
        exitWorkshop.Value.IsInWorkshop.Should().BeFalse();

        var doc = new UnitDocumentAttachmentRecord
        {
            CompanyId = CompanyOne,
            UnitId = created.Value.UnitId,
            DocumentCategory = "LANDFILL_PERMIT",
            FileName = "permiso_rs101.pdf",
            FileExtension = "pdf"
        };
        db.UnitDocumentAttachments.Add(doc);
        await db.SaveChangesAsync();

        var delDoc = await service.DeleteLandfillUnitAttachmentAsync(CompanyOne, created.Value.UnitId, doc.Id, "operaciones");
        delDoc.IsSuccess.Should().BeTrue();

        var activeTrip = new TripDispatchAuthorization
        {
            CompanyId = CompanyOne,
            FreightOrderId = 901,
            FreightOrderFolio = "PED-901",
            AssignmentOrderId = 902,
            AssignmentOrderFolio = "ASG-902",
            DispatchFolio = "DSP-901",
            DriverEmployeeId = 45,
            DriverFullName = "Pedro Relleno",
            TractorUnitCode = "RS-101",
            Status = TripDispatchStatus.DespachadoEnRuta
        };
        db.TripDispatchAuthorizations.Add(activeTrip);
        await db.SaveChangesAsync();

        var blockedDel = await service.DeleteLandfillUnitAsync(CompanyOne, created.Value.UnitId, "operaciones");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.ErrorCode.Should().Be("CONFLICT");
        blockedDel.Error.Should().Contain("stp_ValidaUnidadEnViajes");

        activeTrip.Status = TripDispatchStatus.Cancelado;
        await db.SaveChangesAsync();

        var okDel = await service.DeleteLandfillUnitAsync(CompanyOne, created.Value.UnitId, "operaciones");
        okDel.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L557AndL558_CfdiStampingAndGeneralFuel_ShouldEnforceSctDollyRuleAndPersistFuelEfficiency()
    {
        await using var db = CreateDb("D01112_CfdiAndFuel");
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = CompanyOne,
            ParameterKey = "VALIDA_UNIDAD_CONFIGURACION_SCT",
            ParameterName = "Valida Configuracion SCT",
            ParameterValue = "1"
        });
        await db.SaveChangesAsync();

        var service = CreateService(db);

        var missingSctTracto = await service.SaveCfdiStampingUnitAsync(
            new SaveUnitCfdiStampingLegacyRequest(0, CompanyOne, "TR-557", "VINT557", "P557-01", "TRACTOCAMION", "T3", "0", "TPAF01", "PERM-1", 48500m, "QUALITAS", "POL-1", "TRANSPORTES SA"),
            "cfdi_user");
        missingSctTracto.IsSuccess.Should().BeFalse();
        missingSctTracto.ErrorCode.Should().Be("VALIDATION_ERROR");

        var dollyAllowed = await service.SaveCfdiStampingUnitAsync(
            new SaveUnitCfdiStampingLegacyRequest(0, CompanyOne, "DL-557", "VIND557", "PD557-01", "DOLLY", "2 EJES", "0", "TPAF01", "PERM-D1", 18000m, "QUALITAS", "POL-D1", "TRANSPORTES SA"),
            "cfdi_user");
        dollyAllowed.IsSuccess.Should().BeTrue();
        dollyAllowed.Value!.AssetType.Should().Be("DOLLY");
        dollyAllowed.Value.IsCfdiStampingCompliant.Should().BeTrue();

        var validTracto = await service.SaveCfdiStampingUnitAsync(
            new SaveUnitCfdiStampingLegacyRequest(0, CompanyOne, "TR-558", "VINT558", "PT558-01", "TRACTOCAMION", "FIFTH WHEEL", "T3S2", "TPAF01", "PERM-558", 54000m, "CHUBB", "POL-558", "VORTEX SA", 4, "ALLIANZ", "AMB-558"),
            "cfdi_user");
        validTracto.IsSuccess.Should().BeTrue();
        validTracto.Value!.SctConfiguration.Should().Be("T3S2");
        validTracto.Value.GrossVehicleWeight.Should().Be(54000m);

        var badFuel = await service.SaveUnitGeneralFuelEfficiencyAsync(
            new SaveUnitGeneralFuelEfficiencyRequest(validTracto.Value.UnitId, CompanyOne, -1.5m, 3.2m),
            "fuel_user");
        badFuel.IsSuccess.Should().BeFalse();
        badFuel.ErrorCode.Should().Be("VALIDATION_ERROR");

        var okFuel = await service.SaveUnitGeneralFuelEfficiencyAsync(
            new SaveUnitGeneralFuelEfficiencyRequest(validTracto.Value.UnitId, CompanyOne, 2.75m, 3.65m, TrailerAxleCount: 4, PurchaseDateUtc: new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)),
            "fuel_user");
        okFuel.IsSuccess.Should().BeTrue();
        okFuel.Value!.LoadedFuelEfficiencyKmL.Should().Be(2.75m);
        okFuel.Value.EmptyFuelEfficiencyKmL.Should().Be(3.65m);
        okFuel.Value.TrailerAxleCount.Should().Be(4);
    }
}
