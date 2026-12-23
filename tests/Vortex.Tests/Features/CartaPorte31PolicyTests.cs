using System;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class CartaPorte31PolicyTests : CartaPorte31TestBase
{
    [Fact]
    public async Task PolicyValidation_Company1_ShouldPermitWithoutEnvironmentalInsurance_WhenNonHazardous()
    {
        var comp = await CreateBaseComprobanteAsync(1);

        await AddBasicLocationsAsync(comp.Id);

        await _service.CreateGoodItemAsync(new AddCartaPorteGoodItemDto(
            CartaPorteComprobanteId: comp.Id,
            SatProductServiceCode: "50202200",
            Description: "Cerveza en botella",
            Quantity: 1000,
            SatUnitCode: "H87",
            UnitOfMeasure: "Pieza",
            WeightKg: 20000.0m,
            VolumeM3: 40.0m,
            PackagingTypeSat: "PX",
            IsHazardousMaterial: false,
            HazMatCode: null,
            HazMatPackagingGroup: null,
            EstimatedValueMxn: 500000.0m,
            CustomsPedimentoNumber: null,
            SectorCofepris: null,
            OriginLocationIdSat: "OR000001",
            DestinationLocationIdSat: "DE000001"
        ));

        var valRes = await _service.ValidateForStampingAsync(comp.Id);
        valRes.IsSuccess.Should().BeTrue();
        valRes.Value.Status.Should().Be(CartaPorte31Status.ValidadoListoTimbrar);
    }

    [Fact]
    public async Task PolicyValidation_Company2_ShouldEnforceEnvironmentalInsuranceAndGpsCoordinates_ForHazMat()
    {
        var compDto = new CreateCartaPorteComprobanteDto(
            CompanyId: 2,
            TipoComprobante: "I",
            AssignmentOrderId: 201,
            AssignmentOrderFolio: "OA-2026-00201",
            CustomerId: 20,
            CustomerRfc: "PET9201018R2",
            CustomerLegalName: "PETROQUIMICA INTERNACIONAL",
            OriginLocationCode: "LOC-RAM-01",
            OriginLocationName: "Ramos Arizpe",
            DestinationLocationCode: "LOC-LAR-01",
            DestinationLocationName: "Laredo TX",
            TotalDistanceKm: 340.0m,
            TotalWeightKg: 46000.0m,
            TotalGrossVehicleWeightKg: 68000.0m,
            IsInternationalTransport: true,
            CustomsRegimeSat: "EXP",
            HasReverseLogistics: false,
            TractorUnitId: 2,
            TractorUnitCode: "TR-202",
            TractorLicensePlate: "12-BB-3B",
            SctPermitNumber: "SCT-HAZ-001",
            SctPermitType: "TPAF01",
            VehicleConfigurationSat: "T3S2",
            Trailer1Id: 1,
            Trailer1Code: "REM-01",
            Trailer1LicensePlate: "44-CC-1C",
            Trailer1SubtypeSat: "CTR002",
            Trailer2Id: null,
            Trailer2Code: null,
            Trailer2LicensePlate: null,
            Trailer2SubtypeSat: null,
            DriverEmployeeId: 2,
            DriverFullName: "Armando Vega",
            DriverRfc: "VEVA750910XX1",
            DriverFederalLicense: "FAST-9921",
            CivilLiabilityInsurer: "AXA Seguros",
            CivilLiabilityPolicyNumber: "POL-AXA-01",
            EnvironmentalInsurer: null,
            EnvironmentalPolicyNumber: null,
            CargoInsurer: "Zurich",
            CargoPolicyNumber: "POL-ZUR-01",
            Subtotal: 40000.0m,
            Currency: "MXN",
            Notes: "Seguridad HazMat exportación",
            CreatedByUser: "OPERADOR_TEST"
        );

        var createRes = await _service.CreateComprobanteAsync(compDto);
        createRes.IsSuccess.Should().BeFalse();
        createRes.Error.Should().Contain("seguro de medio ambiente");
    }

    [Fact]
    public async Task PolicyValidation_Company2_ShouldEnforceTrailerSubtypesAndT3S2R4DoubleArticulated()
    {
        var compDto = new CreateCartaPorteComprobanteDto(
            CompanyId: 2,
            TipoComprobante: "I",
            AssignmentOrderId: 202,
            AssignmentOrderFolio: "OA-2026-00202",
            CustomerId: 20,
            CustomerRfc: "PET9201018R2",
            CustomerLegalName: "PETROQUIMICA INTERNACIONAL",
            OriginLocationCode: "LOC-RAM-01",
            OriginLocationName: "Ramos Arizpe",
            DestinationLocationCode: "LOC-LAR-01",
            DestinationLocationName: "Laredo TX",
            TotalDistanceKm: 340.0m,
            TotalWeightKg: 46000.0m,
            TotalGrossVehicleWeightKg: 68000.0m,
            IsInternationalTransport: false,
            CustomsRegimeSat: null,
            HasReverseLogistics: false,
            TractorUnitId: 2,
            TractorUnitCode: "TR-202",
            TractorLicensePlate: "12-BB-3B",
            SctPermitNumber: "SCT-HAZ-001",
            SctPermitType: "TPAF01",
            VehicleConfigurationSat: "T3S2R4",
            Trailer1Id: 1,
            Trailer1Code: "REM-01",
            Trailer1LicensePlate: "44-CC-1C",
            Trailer1SubtypeSat: "CTR002",
            Trailer2Id: null,
            Trailer2Code: null,
            Trailer2LicensePlate: null,
            Trailer2SubtypeSat: null,
            DriverEmployeeId: 2,
            DriverFullName: "Armando Vega",
            DriverRfc: "VEVA750910XX1",
            DriverFederalLicense: "FAST-9921",
            CivilLiabilityInsurer: "AXA Seguros",
            CivilLiabilityPolicyNumber: "POL-AXA-01",
            EnvironmentalInsurer: "GNP",
            EnvironmentalPolicyNumber: "POL-GNP-ECO-01",
            CargoInsurer: "Zurich",
            CargoPolicyNumber: "POL-ZUR-01",
            Subtotal: 40000.0m,
            Currency: "MXN",
            Notes: "Full sin segundo remolque",
            CreatedByUser: "OPERADOR_TEST"
        );

        var comp = (await _service.CreateComprobanteAsync(compDto)).Value;
        await AddBasicLocationsAsync(comp.Id);

        await _service.CreateGoodItemAsync(new AddCartaPorteGoodItemDto(
            CartaPorteComprobanteId: comp.Id,
            SatProductServiceCode: "15101506",
            Description: "Combustible",
            Quantity: 20000,
            SatUnitCode: "LTR",
            UnitOfMeasure: "Litro",
            WeightKg: 15000.0m,
            VolumeM3: 20.0m,
            PackagingTypeSat: "CTR002",
            IsHazardousMaterial: false,
            HazMatCode: null,
            HazMatPackagingGroup: null,
            EstimatedValueMxn: 400000.0m,
            CustomsPedimentoNumber: null,
            SectorCofepris: null,
            OriginLocationIdSat: "OR000001",
            DestinationLocationIdSat: "DE000001"
        ));

        var valRes = await _service.ValidateForStampingAsync(comp.Id);
        valRes.IsSuccess.Should().BeFalse();
        valRes.Error.Should().Contain("Full requiere registrar Remolque 1 y Remolque 2");
    }

    [Fact]
    public async Task PolicyValidation_NOM012_WeightLimits_ShouldDistinguishStandardVsSpecialized()
    {
        var policyE1 = new DefaultCartaPorte31Policy();
        var policyE2 = new StrictProfileCartaPorte31Policy();

        var (v1, _) = policyE1.ValidateVehicleWeights(20000, 54000, 74000);
        v1.Should().BeTrue();

        var (v2, err2) = policyE2.ValidateVehicleWeights(20000, 54000, 74000);
        v2.Should().BeFalse();
        err2.Should().Contain("72,000 kg");
    }
}
