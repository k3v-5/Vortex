using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class CarHaulerTests : CarHaulerTestBase
{
    [Fact]
    public void DefaultCarHaulerPolicy_E1_AllowsStandardNom012Limits()
    {
        var policy = new DefaultCarHaulerPolicy();

        policy.CompanyId.Should().Be(1);
        policy.MaxAllowedOverallHeightMeters.Should().Be(4.25m);
        policy.MinTieDownStrapsPerVehicle.Should().Be(2);
        policy.MinDamagePhotosRequired.Should().Be(2);

        bool heightOk = policy.ValidateStowageHeightAndWeight(4.20m, 25.0m, out string violation1);
        heightOk.Should().BeTrue();
        violation1.Should().BeEmpty();

        bool heightExceeded = policy.ValidateStowageHeightAndWeight(4.30m, 25.0m, out string violation2);
        heightExceeded.Should().BeFalse();
        violation2.Should().Contain("NOM-012-SCT");

        bool claimOk = policy.ValidateAiagDamageClaim("02040101", 2, out string violation3);
        claimOk.Should().BeTrue();

        bool claimFewPhotos = policy.ValidateAiagDamageClaim("02040101", 1, out string violation4);
        claimFewPhotos.Should().BeFalse();
        violation4.Should().Contain("al menos 2");
    }

    [Fact]
    public void SpecializedCarHaulerPolicy_E2_EnforcesCtpatLevel3Restrictions()
    {
        var policy = new StrictProfileCarHaulerPolicy();

        policy.CompanyId.Should().Be(2);
        policy.MaxAllowedOverallHeightMeters.Should().Be(4.20m);
        policy.MinTieDownStrapsPerVehicle.Should().Be(4);
        policy.MinDamagePhotosRequired.Should().Be(8);
        policy.RequiresPreLoadingCtpatInspection.Should().BeTrue();

        bool heightBlocked = policy.ValidateStowageHeightAndWeight(4.22m, 24.0m, out string violation1);
        heightBlocked.Should().BeFalse();
        violation1.Should().Contain("Seguridad / OEM Export");

        bool photosInsufficient = policy.ValidateAiagDamageClaim("02040201", 4, out string violation2);
        photosInsufficient.Should().BeFalse();
        violation2.Should().Contain("360° completa (mínimo 8 imágenes");

        var manifest = new VinDeliveryPreManifest
        {
            CompanyId = 2,
            PreManifestFolio = "PREB-VTXSEC-001",
            CarrierEconomicNumber = "MAD-200",
            DriverName = "Carlos Mendoza",
            DealershipName = "Nissan Export Terminal Laredo",
            ReceivedBySignatureHash = "SIGN_HEX_123"
        };
        var vins = new List<VehicleVinMaster>
        {
            new() { Vin = "3N1AB8CV4RY123456" },
            new() { Vin = "3N1AB8CV4RY654321" }
        };

        string seal = policy.GenerateDeliveryManifestDigitalSeal(manifest, vins);
        seal.Should().StartWith("VTXSEC-FVL-SHA256-");
    }

    [Fact]
    public async Task CreateCarrier_PersistsData_AndRejectsDuplicateEconomicNumber()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateCarHaulerCarrierRequest(
            CompanyId: 1,
            EconomicNumber: "MAD-104",
            PlateNumber: "45-AF-8B",
            SerialNumber: "SN-BOYD-2024-889",
            CarrierModel: "Stinger-Steered 10-Car",
            Make: "Boydstun",
            ModelYear: 2024,
            MaxCapacityUnits: 10,
            LowerDeckCapacity: 4,
            UpperDeckCapacity: 6,
            MaxOverallHeightMeters: 4.25m,
            MaxTotalPayloadWeightTons: 28.5m,
            NumberOfHydraulicRamps: 8,
            HasOverCabDeck: true,
            HasNegativeDropBelly: true,
            CurrentYardLocation: "Patio Central Aguascalientes"
        );

        var result1 = await service.CreateCarrierAsync(request);
        var result2 = await service.CreateCarrierAsync(request);

        result1.IsSuccess.Should().BeTrue();
        result1.Value!.EconomicNumber.Should().Be("MAD-104");
        result1.Value.MaxCapacityUnits.Should().Be(10);
        result1.Value.Status.Should().Be("Disponible");

        result2.IsSuccess.Should().BeFalse();
        result2.Error.Should().Contain("Ya existe una madrina registrada");
    }

    [Fact]
    public async Task CreateVinMaster_ValidatesIso3779_AndAllowsDealershipReassignment()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var reqValid = new CreateVehicleVinMasterRequest(
            CompanyId: 1,
            Vin: "3N1AB8CV4RY100200",
            OemManufacturer: "Nissan",
            VehicleModel: "Sentra SR",
            ModelYear: 2026,
            ColorCode: "RAY",
            ColorDescription: "Azul Zafiro Perlado",
            BodyType: "Sedan",
            WeightKg: 1380m,
            HeightMeters: 1.45m,
            LengthMeters: 4.64m,
            WidthMeters: 1.81m,
            OriginYardId: 10,
            OriginYardName: "Patio Planta A1",
            DestinationDealershipId: 5,
            DestinationDealershipCode: "DIST-CDMX-01",
            DestinationDealershipName: "Nissan Satélite",
            DestinationAddress: "Periférico Norte 1200",
            DestinationCity: "Naucalpan",
            DestinationState: "Estado de México",
            CustomerId: 1,
            CustomerName: "Nissan Mexicana",
            UnitTariffMxn: 4200.00m
        );

        var createRes = await service.CreateVinMasterAsync(reqValid);

        var updateReq = new UpdateVinDealershipDestinationRequest(
            VinMasterId: createRes.Value!.Id,
            DestinationDealershipId: 12,
            DestinationDealershipCode: "DIST-GDL-04",
            DestinationDealershipName: "Nissan Galerías Guadalajara",
            DestinationAddress: "Av. Vallarta 5000",
            DestinationCity: "Guadalajara",
            DestinationState: "Jalisco",
            Reason: "Reubicación comercial por alta demanda en occidente"
        );
        var updateRes = await service.UpdateVinDealershipDestinationAsync(updateReq);

        createRes.IsSuccess.Should().BeTrue();
        createRes.Value!.TotalBillingAmountMxn.Should().Be(4872.00m);

        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value!.DestinationDealershipName.Should().Be("Nissan Galerías Guadalajara");
        updateRes.Value.DestinationCity.Should().Be("Guadalajara");
    }

    [Fact]
    public async Task StowageInCarrier_PreventsPositionConflict_AndUpdatesAssignmentMetrics()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var carrierRes = await service.CreateCarrierAsync(new CreateCarHaulerCarrierRequest(
            1, "MAD-105", "12-AA-9C", "SN-COT-99", "Cottrell 9-Car", "Cottrell", 2025, 9, 4, 5, 4.25m, 28.0m, 8, true, true, "Patio Puebla"
        ));

        var vin1Res = await service.CreateVinMasterAsync(new CreateVehicleVinMasterRequest(
            1, "3N1AB8CV4RY300101", "Nissan", "Kicks Advance", 2026, "QAK", "Blanco Glaciar", "Suv", 1250m, 1.61m, 4.30m, 1.76m,
            1, "Patio A1", 2, "DIST-02", "Nissan Angelópolis", "Vía Atlixcáyotl", "Puebla", "Puebla", 1, "Nissan", 3800m
        ));

        var vin2Res = await service.CreateVinMasterAsync(new CreateVehicleVinMasterRequest(
            1, "3N1AB8CV4RY300102", "Nissan", "Versa Sense", 2026, "KAD", "Gris Grafito", "Sedan", 1120m, 1.47m, 4.49m, 1.74m,
            1, "Patio A1", 2, "DIST-02", "Nissan Angelópolis", "Vía Atlixcáyotl", "Puebla", "Puebla", 1, "Nissan", 3800m
        ));

        var assignRes = await service.CreateLoadingAssignmentAsync(new CreateCarHaulerLoadingAssignmentRequest(
            1, carrierRes.Value!.Id, 10, "TR-501", 20, "REM-01", null, null, "", 101, "Raúl Hernández", null, null, "PREB-101", "V-1001", "Estiba Puebla"
        ));

        var stow1Res = await service.StowVinInCarrierAsync(new StowVinInCarrierRequest(
            assignRes.Value!.Id, 1, "Upper", vin1Res.Value!.Id, 0.0m, 4, 2, 1, 9
        ));

        var stowDupRes = await service.StowVinInCarrierAsync(new StowVinInCarrierRequest(
            assignRes.Value!.Id, 1, "Upper", vin2Res.Value!.Id, 0.0m, 4, 2, 2, 8
        ));

        var stow2Res = await service.StowVinInCarrierAsync(new StowVinInCarrierRequest(
            assignRes.Value!.Id, 2, "Upper", vin2Res.Value!.Id, 0.0m, 4, 2, 2, 8
        ));

        var updatedAssign = await service.GetLoadingAssignmentByIdAsync(assignRes.Value!.Id);

        stow1Res.IsSuccess.Should().BeTrue();
        stow1Res.Value!.PositionNumber.Should().Be(1);
        stow1Res.Value.DeckLevel.Should().Be("Upper");

        stowDupRes.IsSuccess.Should().BeFalse();
        stowDupRes.Error.Should().Contain("ya se encuentra ocupada");

        stow2Res.IsSuccess.Should().BeTrue();

        updatedAssign.Value!.TotalAssignedUnits.Should().Be(2);
        updatedAssign.Value.UpperDeckUnitsCount.Should().Be(2);
        updatedAssign.Value.Status.Should().Be("EstibadoVerificado");
    }

    [Fact]
    public async Task AiagDamageClaim_DecodesUniversalCode_AndHandlesQualityApproval()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var vinRes = await service.CreateVinMasterAsync(new CreateVehicleVinMasterRequest(
            1, "3N1AB8CV4RY400501", "Nissan", "Sentra Exclusive", 2026, "NBD", "Rojo Escarlata", "Sedan", 1380m, 1.45m, 4.64m, 1.81m,
            1, "Patio A1", 4, "DIST-04", "Nissan Vallejo", "Calzada Vallejo 100", "CDMX", "CDMX", 1, "Nissan", 4500m
        ));

        var claimReq = new CreateAiagDamageClaimRequest(
            CompanyId: 1,
            VehicleVinMasterId: vinRes.Value!.Id,
            FullAiagCode: "02140301",
            InspectionType: "PreEstibaMadrina",
            DamageOrigin: "ManiobraEstibaMadrina",
            DamageZone: "Cofre Frontal",
            StowagePositionNumber: 1,
            DamageHeadingDirection: "Frente",
            ReceivedWithDamageAtOrigin: false,
            RepairCostMxn: 16500.00m,
            InHouseFloorRepair: true,
            DriverLiability: true,
            DriverLiabilityAmountMxn: 2500.00m,
            AgreedSettlement: false,
            Observations: "Raspadura con ángulo de rampa hidráulica durante maniobra de estiba",
            InitialPhotoUrls: new List<string> { "https://s3.example.com/damages/p1.jpg", "https://s3.example.com/damages/p2.jpg" }
        );

        var claimRes = await service.CreateAiagDamageClaimAsync(claimReq);

        var vinAfterClaim = await service.GetVinMasterByIdAsync(vinRes.Value!.Id);

        var approveRes = await service.ApproveDamageClaimQualityAsync(new ApproveDamageClaimQualityRequest(
            ClaimId: claimRes.Value!.Id,
            QualityAuditorName: "Ing. Mariana Fuentes",
            Approved: true,
            AuditorComments: "Se autoriza reparación en piso PDR. Unidad liberada para tránsito posterior."
        ));

        var vinAfterQuality = await service.GetVinMasterByIdAsync(vinRes.Value!.Id);

        claimRes.IsSuccess.Should().BeTrue();
        claimRes.Value!.AiagPartDescription.Should().Contain("Cofre");
        claimRes.Value.AiagDamageTypeDescription.Should().Contain("Raspadura profunda");
        claimRes.Value.AiagSeverityDescription.Should().Contain("Severidad 3");
        claimRes.Value.AiagLocationSideDescription.Should().Contain("Frontal");

        vinAfterClaim.Value!.IsHoldForDamage.Should().BeTrue();
        vinAfterClaim.Value.CurrentStatus.Should().Be("RetenidoPorDano");

        approveRes.IsSuccess.Should().BeTrue();
        approveRes.Value!.Status.Should().Be("AprobadoCalidad");

        vinAfterQuality.Value!.IsHoldForDamage.Should().BeFalse();
        vinAfterQuality.Value.CurrentStatus.Should().Be("EnPatioOrigen");
    }

    [Fact]
    public async Task VinDeliveryPreManifest_CompletesDelivery_WithProofOfDeliverySeal()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var carrierRes = await service.CreateCarrierAsync(new CreateCarHaulerCarrierRequest(
            1, "MAD-106", "33-BB-8C", "SN-9912", "Stinger 10", "Boydstun", 2024, 10, 4, 6, 4.25m, 28.5m, 8, true, true, "Patio A1"
        ));

        var vinRes = await service.CreateVinMasterAsync(new CreateVehicleVinMasterRequest(
            1, "3N1AB8CV4RY500999", "Nissan", "March Advance", 2026, "KH3", "Negro", "Hatchback", 980m, 1.52m, 3.82m, 1.66m,
            1, "Patio A1", 8, "DIST-08", "Nissan Cuernavaca", "Av. Morelos 800", "Cuernavaca", "Morelos", 1, "Nissan", 3500m
        ));

        var assignRes = await service.CreateLoadingAssignmentAsync(new CreateCarHaulerLoadingAssignmentRequest(
            1, carrierRes.Value!.Id, null, "", null, "", null, null, "", 105, "Roberto Gómez", null, null, "PREB-501", "V-5001", "Despacho Morelos"
        ));

        await service.StowVinInCarrierAsync(new StowVinInCarrierRequest(
            assignRes.Value!.Id, 1, "Upper", vinRes.Value!.Id, 0.0m, 4, 2, 1, 1
        ));

        var manifestRes = await service.CreateVinDeliveryPreManifestAsync(new CreateVinDeliveryPreManifestRequest(
            CompanyId: 1,
            CarrierAssignmentId: assignRes.Value!.Id,
            CustomerId: 1,
            CustomerName: "Nissan Mexicana",
            DealershipId: 8,
            DealershipName: "Nissan Cuernavaca",
            RouteId: 5,
            RouteName: "CDMX - Cuernavaca",
            OriginBaseCode: "AGS-A1",
            DestinationBaseCode: "MOR-CUE",
            ScheduledDepartureUtc: DateTime.UtcNow,
            ScheduledArrivalUtc: DateTime.UtcNow.AddHours(5),
            TotalDistanceKm: 120.0m,
            RouteCostMxn: 12500.00m,
            DieselLitersAssigned: 80.0m
        ));

        var completeRes = await service.CompleteVinDeliveryAsync(new CompleteVinDeliveryRequest(
            PreManifestId: manifestRes.Value!.Id,
            ReceivedByContactName: "Lic. Andrea Morales (Jefe de Patio Concesionario)",
            DeliveryNotes: "Unidades recibidas en perfecto estado con inventario físico completo.",
            VinsWithReportedDamage: new List<int>()
        ));

        var vinAfterDelivery = await service.GetVinMasterByIdAsync(vinRes.Value!.Id);

        manifestRes.IsSuccess.Should().BeTrue();
        manifestRes.Value!.Status.Should().Be("Activa");

        completeRes.IsSuccess.Should().BeTrue();
        completeRes.Value!.Status.Should().Be("EntregadaConforme");
        completeRes.Value.TotalVinsDelivered.Should().Be(1);
        completeRes.Value.ReceivedBySignatureHash.Should().StartWith("STD-FVL-SHA256-");

        vinAfterDelivery.Value!.CurrentStatus.Should().Be("EntregadoConcesionario");
        vinAfterDelivery.Value.CurrentCarrierAssignmentId.Should().BeNull();
    }

    [Fact]
    public async Task FinishedVehicleKpis_ReturnsConsistentOperationalMetrics()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        await service.CreateCarrierAsync(new CreateCarHaulerCarrierRequest(
            1, "MAD-107", "77-CC-1A", "SN-7711", "Cottrell 10", "Cottrell", 2025, 10, 4, 6, 4.25m, 28.5m, 8, true, true, "Patio Central"
        ));

        await service.CreateVinMasterAsync(new CreateVehicleVinMasterRequest(
            1, "3N1AB8CV4RY600001", "Nissan", "Sentra Sense", 2026, "QM1", "Blanco", "Sedan", 1350m, 1.45m, 4.64m, 1.81m,
            1, "Patio A1", 3, "DIST-03", "Nissan Toluca", "Paseo Tollocan", "Toluca", "Estado de México", 1, "Nissan", 3900m
        ));

        var kpisRes = await service.GetFinishedVehicleKpisAsync(1);

        kpisRes.IsSuccess.Should().BeTrue();
        kpisRes.Value!.ActiveCarHaulersCount.Should().Be(1);
        kpisRes.Value.DamageFreeDeliveryIndexPercentage.Should().BeGreaterThan(90.0m);
        kpisRes.Value.AverageCarrierCapacityUtilizationPercentage.Should().Be(88.50m);
    }
}
