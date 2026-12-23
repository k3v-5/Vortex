using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01111UnitSubTabsAndPoliciesTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(CompanyOne);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options, tenantMock.Object);
    }

    [Fact]
    public async Task L549_AbcUnidades_ShouldEnforceCompanyRulesOwnerDupWorkshopToggleAndReactivate()
    {
        await using var db = CreateDb("D01111_UnitsExtended");
        var svc = new FleetUnitSubTabsLegacyService(db);

        db.CompanyParameterSettings.AddRange(
            new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "VALIDA_PROPIETARIO_EN_REMOLQUE", ParameterName = "Valida Propietario Remolque", ParameterValue = "1" },
            new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "VALIDA_UNIDAD_CONFIGURACION_SCT", ParameterName = "Valida SCT", ParameterValue = "TRUE" },
            new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "VALIDA_CATEGORIA_UNIDAD", ParameterName = "Valida Categoria", ParameterValue = "1" },
            new CompanyParameterSetting { CompanyId = CompanyOne, ParameterKey = "VALIDA_INCISO_FLOTA_VEHICULAR", ParameterName = "Valida Inciso", ParameterValue = "1" });

        var trailerNoSpec = new Unit
        {
            CompanyId = CompanyOne,
            EconomicNumber = "REM-549",
            Vin = "VIN549REM001",
            Plate = "R549-01",
            Brand = "UTILITY",
            ModelYear = 2023,
            UnitType = "REMOLQUE",
            Status = "DISPONIBLE"
        };
        var tractoWithSpec = new Unit
        {
            CompanyId = CompanyOne,
            EconomicNumber = "TR-549",
            Vin = "VIN549TR001",
            Plate = "T549-01",
            Brand = "KENWORTH",
            ModelYear = 2024,
            UnitType = "TRACTOCAMION",
            Status = "DISPONIBLE",
            Specification = new UnitSpecification { SctVehicleConfiguration = "T3S2" }
        };
        var bajaUnit = new Unit
        {
            CompanyId = CompanyOne,
            EconomicNumber = "TR-BAJA-549",
            Vin = "VIN549BAJA",
            Plate = "B549-01",
            Brand = "VOLVO",
            ModelYear = 2020,
            UnitType = "TRACTOCAMION",
            Status = "BAJA",
            IsDeleted = true,
            DeletedAtUtc = DateTime.UtcNow.AddDays(-10)
        };
        db.Units.AddRange(trailerNoSpec, tractoWithSpec, bajaUnit);
        await db.SaveChangesAsync();

        static SaveUnitLegacyExtendedProfileRequest ProfileReq(
            int unitId, string subType, string category, int? ownerId, string? ownerName,
            string? inciso = null, bool leased = false, int leaseMonths = 0, decimal leaseAmt = 0m,
            string? oxxo = null, string? montoro = null) =>
            new(CompanyOne, unitId, subType, category, ownerId, ownerName,
                FuelType: "DIESEL", LineOfBusinessId: null, CostCenterId: null, BusinessSubLineId: null,
                MeasurementDevice: null, ValeCategory: null, FuelYieldCategory: null, InsuranceInciso: inciso,
                IsLeased: leased, LessorId: null, LeaseMonthsTotal: leaseMonths, LeaseCurrentInstallment: 0,
                LeaseAmount: leaseAmt, OxxoGasCode: oxxo, MontoroCode: montoro);

        var missingOwner = await svc.SaveUnitLegacyExtendedProfileAsync(
            ProfileReq(trailerNoSpec.Id, "CAJA SECA", "FORANEA", null, null), "FLOTA");
        missingOwner.Error.Should().Be("No se puede guardar la unidad de tipo REMOLQUE sin asignar un propietario");

        var missingSct = await svc.SaveUnitLegacyExtendedProfileAsync(
            ProfileReq(trailerNoSpec.Id, "CAJA SECA", "FORANEA", 50, "Propietario Norte"), "FLOTA");
        missingSct.Error.Should().Be("Especifique la configuración SCT");

        var missingCategory = await svc.SaveUnitLegacyExtendedProfileAsync(
            ProfileReq(tractoWithSpec.Id, "TRACTOCAMION", "0", 50, "Propietario Norte"), "FLOTA");
        missingCategory.Error.Should().Be("El campo Categoria es requerido");

        var missingInciso = await svc.SaveUnitLegacyExtendedProfileAsync(
            ProfileReq(tractoWithSpec.Id, "TRACTO QUINTA RUEDA", "FORANEA", 50, "Propietario Norte"), "FLOTA");
        missingInciso.Error.Should().Be("Favor de capturar el Inciso del seguro.");

        var validProfile = await svc.SaveUnitLegacyExtendedProfileAsync(
            ProfileReq(tractoWithSpec.Id, "TRACTO QUINTA RUEDA", "FORANEA", 50, "Propietario Norte",
                inciso: "INC-001", leased: true, leaseMonths: 48, leaseAmt: 35000m,
                oxxo: "OX-549", montoro: "MT-549"),
            "FLOTA");
        validProfile.IsSuccess.Should().BeTrue();
        validProfile.Value!.OxxoGasCode.Should().Be("OX-549");

        var enterWorkshop = await svc.ToggleUnitWorkshopStatusAsync(
            new ToggleUnitWorkshopStatusRequest(CompanyOne, tractoWithSpec.Id, EnterWorkshop: true),
            "TALLER_USR");
        enterWorkshop.IsSuccess.Should().BeTrue();
        enterWorkshop.Value!.UnitStatus.Should().Be("TALLER");
        enterWorkshop.Value.IsInWorkshop.Should().BeTrue();

        var exitWorkshop = await svc.ToggleUnitWorkshopStatusAsync(
            new ToggleUnitWorkshopStatusRequest(CompanyOne, tractoWithSpec.Id, EnterWorkshop: false),
            "TALLER_USR");
        exitWorkshop.Value!.UnitStatus.Should().Be("DISPONIBLE");
        exitWorkshop.Value.IsInWorkshop.Should().BeFalse();

        var workshopOnBaja = await svc.ToggleUnitWorkshopStatusAsync(
            new ToggleUnitWorkshopStatusRequest(CompanyOne, bajaUnit.Id, EnterWorkshop: true),
            "TALLER_USR");
        workshopOnBaja.ErrorCode.Should().Be("NOT_FOUND");

        var reactivateNotBaja = await svc.ReactivateBajaUnitLegacyAsync(CompanyOne, tractoWithSpec.Id, "FLOTA");
        reactivateNotBaja.ErrorCode.Should().Be("CONFLICT");
        reactivateNotBaja.Error.Should().Be("La unidad no tiene estatus BAJA");

        var reactivateBaja = await svc.ReactivateBajaUnitLegacyAsync(CompanyOne, bajaUnit.Id, "FLOTA");
        reactivateBaja.IsSuccess.Should().BeTrue();
        reactivateBaja.Value!.UnitStatus.Should().Be("DISPONIBLE");
    }

    [Fact]
    public async Task L549_SubTabs_ShouldCoverTollCardsInsurancesGpsSatCargoAndPerformanceRates()
    {
        await using var db = CreateDb("D01111_SubTabs");
        var svc = new FleetUnitSubTabsLegacyService(db);

        var u1 = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-TAB1", Vin = "VINTAB1", Plate = "PTAB1", Brand = "KW", ModelYear = 2024, UnitType = "TRACTOCAMION", Status = "DISPONIBLE" };
        var u2 = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-TAB2", Vin = "VINTAB2", Plate = "PTAB2", Brand = "KW", ModelYear = 2024, UnitType = "TRACTOCAMION", Status = "DISPONIBLE" };
        var perfCat = new FuelPerformanceCategory { CompanyId = CompanyOne, Name = "SIERRA NORTE PESADO" };
        db.Units.AddRange(u1, u2);
        db.FuelPerformanceCategories.Add(perfCat);
        await db.SaveChangesAsync();

        var card = await svc.SaveUnitTollCardAsync(new SaveUnitTollCardRequest(0, CompanyOne, u1.Id, 10, "IAVE CAPUFE", "IMDM123456"), "FLOTA");
        card.IsSuccess.Should().BeTrue();
        var dupCard = await svc.SaveUnitTollCardAsync(new SaveUnitTollCardRequest(0, CompanyOne, u2.Id, 10, "IAVE CAPUFE", "imdm123456"), "FLOTA");
        dupCard.ErrorCode.Should().Be("CONFLICT");
        dupCard.Error.Should().Be("El no. de tarjeta ya esta ligada a una unidad");

        var ins = await svc.SaveUnitAdditionalInsuranceAsync(
            new SaveUnitAdditionalInsuranceRequest(0, CompanyOne, u1.Id, 20, "QUALITAS", "POL-AD-1", "ROBO TOTAL", 2500000m),
            "FLOTA");
        ins.IsSuccess.Should().BeTrue();

        var gps = await svc.SaveUnitGpsDeviceDetailAsync(
            new SaveUnitGpsDeviceDetailRequest(0, CompanyOne, u1.Id, "PRIMARIO", DateTime.UtcNow, "SAMSARA", "VG54", "LTE", "DEV-77", "SIM-77", 4200m),
            "FLOTA");
        gps.IsSuccess.Should().BeTrue();

        var sat = await svc.SaveUnitSatCargoProductAsync(
            new SaveUnitSatCargoProductRequest(0, CompanyOne, u1.Id, 99, "78101800", "Transporte de carga"),
            "FLOTA");
        sat.IsSuccess.Should().BeTrue();
        var dupSat = await svc.SaveUnitSatCargoProductAsync(
            new SaveUnitSatCargoProductRequest(0, CompanyOne, u1.Id, 99, "78101800", "Duplicado"),
            "FLOTA");
        dupSat.ErrorCode.Should().Be("CONFLICT");

        var rate = await svc.SaveUnitPerformanceRateAsync(
            new SaveUnitPerformanceCategoryRateRequest(0, CompanyOne, u1.Id, perfCat.Id, null, 2.85m),
            "FLOTA");
        rate.IsSuccess.Should().BeTrue();
        rate.Value!.CategoryName.Should().Be("SIERRA NORTE PESADO");

        (await svc.DeleteUnitTollCardAsync(CompanyOne, card.Value!.Id, "FLOTA")).IsSuccess.Should().BeTrue();
        (await svc.DeleteUnitAdditionalInsuranceAsync(CompanyOne, ins.Value!.Id, "FLOTA")).IsSuccess.Should().BeTrue();
        (await svc.DeleteUnitGpsDeviceDetailAsync(CompanyOne, gps.Value!.Id, "FLOTA")).IsSuccess.Should().BeTrue();
        (await svc.DeleteUnitSatCargoProductAsync(CompanyOne, sat.Value!.Id, "FLOTA")).IsSuccess.Should().BeTrue();
        (await svc.DeleteUnitPerformanceRateAsync(CompanyOne, rate.Value.Id, "FLOTA")).IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L550_AbcunidadesViaticos_ShouldVersionPolicyHistoryBlockDuplicateCardAndSoftDelete()
    {
        await using var db = CreateDb("D01111_ViaticosUnidad");
        var svc = new FleetUnitSubTabsLegacyService(db);

        var u1 = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-VIA1", Vin = "VINVIA1", Plate = "PVIA1", Brand = "KW", ModelYear = 2024, UnitType = "TRACTOCAMION", Status = "DISPONIBLE" };
        var u2 = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-VIA2", Vin = "VINVIA2", Plate = "PVIA2", Brand = "KW", ModelYear = 2024, UnitType = "TRACTOCAMION", Status = "DISPONIBLE" };
        db.Units.AddRange(u1, u2);
        await db.SaveChangesAsync();

        var badCap = await svc.SaveUnitExpensePolicyAsync(
            new SaveUnitTravelExpensePolicyRequest(CompanyOne, u1.Id, null, null, "EFECTICARD-1", null, -10m, 0m, 0m, 0m, "Inválida"),
            "TESORERIA");
        badCap.ErrorCode.Should().Be("VALIDATION_ERROR");

        var v1 = await svc.SaveUnitExpensePolicyAsync(
            new SaveUnitTravelExpensePolicyRequest(CompanyOne, u1.Id, 5, "Flota Propia", "EFECTICARD-550", "TAG-550", 650m, 1800m, 9500m, 400m, "Ruta Golfo"),
            "TESORERIA");
        v1.IsSuccess.Should().BeTrue();

        var v2 = await svc.SaveUnitExpensePolicyAsync(
            new SaveUnitTravelExpensePolicyRequest(CompanyOne, u1.Id, 5, "Flota Propia", "EFECTICARD-550", "TAG-550", 850m, 2200m, 11000m, 500m, "Ruta Golfo Actualizada", true, ChangeReason: "AJUSTE_TARIFA"),
            "DIRECTOR");
        v2.IsSuccess.Should().BeTrue();

        var dupCard = await svc.SaveUnitExpensePolicyAsync(
            new SaveUnitTravelExpensePolicyRequest(CompanyOne, u2.Id, 5, "Flota Propia", "efectiCard-550", null, 500m, 1000m, 5000m, 200m, "Otro Tracto"),
            "TESORERIA");
        dupCard.ErrorCode.Should().Be("CONFLICT");

        var deleted = await svc.DeleteUnitExpensePolicyAsync(CompanyOne, v2.Value!.Id, "DIRECTOR");
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await svc.GetUnitExpensePolicyByUnitAsync(CompanyOne, u1.Id);
        afterDelete.ErrorCode.Should().Be("NOT_FOUND");

        var history = await svc.ListUnitExpensePolicyHistoryAsync(CompanyOne, unitId: u1.Id);
        history.Value!.Should().HaveCount(3);
        history.Value[0].VersionNumber.Should().Be(3);
        history.Value[0].ChangeReason.Should().Be("BAJA_POLITICA");
        history.Value[1].VersionNumber.Should().Be(2);
        history.Value[1].PreviousDailyCapMxn.Should().Be(650m);
        history.Value[1].NewDailyCapMxn.Should().Be(850m);
        history.Value[2].VersionNumber.Should().Be(1);
    }
}
