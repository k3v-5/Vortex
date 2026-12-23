using System;
using System.Threading.Tasks;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.IndustrialMachineryWeighing.Validators;
using Vortex.Domain.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class IndustrialMachineryWeighingTests : IndustrialMachineryTestBase
{
    [Fact]
    public async Task CreateWeighingTicket_ShouldCalculateNetWeightAndTotalAmount_WhenValid()
    {
        var request = new CreateWeighingScaleTicketRequest(
            TicketFolio: "TCK-1001",
            WeighingType: "VENTA_BASCULA",
            GrossWeightKg: 45000m,
            TareWeightKg: 15000m,
            PricePerTon: 850m,
            ClientId: 10,
            ClientBusinessName: "Minera San Jerónimo SA de CV",
            VehiclePlates: "99-AA-1B",
            DriverName: "Juan Pérez",
            ProductName: "Balasto de Granito",
            ScaleTerminalCode: "BASCULA-01",
            Notes: "Pesaje formal en báscula fiscal"
        );

        var result = await _service.CreateWeighingTicketAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TicketFolio.Should().Be("TCK-1001");
        result.Value.NetWeightKg.Should().Be(30000m); 
        result.Value.TotalAmount.Should().Be(25500m); 
        result.Value.Status.Should().Be("COMPLETO");
    }

    [Fact]
    public async Task CreateWeighingTicket_ShouldFail_WhenNetWeightIsZeroOrNegative()
    {
        var request = new CreateWeighingScaleTicketRequest(
            TicketFolio: "TCK-FAIL",
            WeighingType: "VENTA_BASCULA",
            GrossWeightKg: 15000m,
            TareWeightKg: 15000m, 
            PricePerTon: 500m,
            ClientId: 5,
            ClientBusinessName: "Cliente X",
            VehiclePlates: "11-BB-2C",
            DriverName: "Operador",
            ProductName: "Grava",
            ScaleTerminalCode: null,
            Notes: null
        );

        var result = await _service.CreateWeighingTicketAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("estrictamente positivo");
    }

    [Fact]
    public async Task RegisterFerryCrossing_ShouldSucceed_WhenValid()
    {
        var request = new RegisterFerryCrossingRequest(
            CrossingFolio: "FERRI-2026-881",
            FerryShippingLine: "BAJA_FERRIES",
            RoutePath: "TOPOLOBAMPO - LA PAZ",
            VesselName: "Balandra Star",
            DepartureScheduledUtc: DateTime.UtcNow.AddDays(2),
            TractorPlates: "88-EE-9F",
            TrailerPlates: "R-9921",
            CrossingFareAmount: 6500m,
            BookingConfirmationCode: "BJA-RES-99812",
            DriverName: "Roberto González"
        );

        var result = await _service.CreateFerryCrossingAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.CrossingFolio.Should().Be("FERRI-2026-881");
        result.Value.BookingConfirmationCode.Should().Be("BJA-RES-99812");
        result.Value.Status.Should().Be("RESERVADO");
    }

    [Fact]
    public async Task RegisterLandfillUnit_ShouldSucceed_WhenValid()
    {
        var request = new RegisterLandfillUnitRequest(
            EconomicNumber: "REC-REL-01",
            VehiclePlates: "55-GG-1H",
            EnvironmentalPermitNumber: "SEMARNAT-REL-2024-NL-091",
            LandfillFacilityName: "Relleno Sanitario Salinas Victoria",
            AuthorizedVolumeCapacityM3: 28.5m,
            MaxGrossPayloadTons: 20.0m,
            PermitExpirationDate: DateTime.UtcNow.AddYears(1),
            AuthorizedWasteCategory: "SOLIDOS_URBANOS",
            HasTarpCoverVerification: true
        );

        var result = await _service.CreateLandfillUnitAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.EconomicNumber.Should().Be("REC-REL-01");
        result.Value.Status.Should().Be("VIGENTE");
    }

    [Fact]
    public async Task SetCofeprisProfile_ShouldPersistOrUpdateSanitaryProfile()
    {
        var request = new SetCofeprisProfileRequest(
            ShippingOrderId: 9001,
            SectorCofeprisCode: "01",
            SectorDescription: "Medicamentos de Alta Especialidad",
            ActiveIngredientName: "Insulina Glargina",
            ChemicalFormalName: "Insulin recombinant human",
            SanitaryRegistrationFolio: "REG-SSA-2023-09881",
            VucemImportPermitFolio: "VUC-IMP-2026-4491",
            CasChemicalAbstractNumber: "160337-95-1",
            RequiresColdChainMonitoring: true,
            TargetTemperatureCelsius: 4.0m,
            MaxTemperatureToleranceCelsius: 2.0m
        );

        var result = await _service.SetCofeprisProfileAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.ActiveIngredientName.Should().Be("Insulina Glargina");
        result.Value.RequiresColdChainMonitoring.Should().BeTrue();
        result.Value.TargetTemperatureCelsius.Should().Be(4.0m);
    }

    [Fact]
    public async Task AssignSpecializedTanker_ShouldSucceed_WithWashoutCertificate()
    {
        var request = new AssignSpecializedTankerRequest(
            ShippingOrderId: 8001,
            TankerEconomicNumber: "PIPA-INOX-07",
            CapacityLiters: 34000m,
            TankMaterialGrade: "ACERO_INOXIDABLE_316L",
            CompartmentsCount: 3,
            IsFoodGradeCertified: true,
            HasVaporRecoverySystem: true,
            WashoutCertificateFolio: "LAV-CIP-2026-0918"
        );

        var result = await _service.AssignSpecializedTankerAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TankerEconomicNumber.Should().Be("PIPA-INOX-07");
        result.Value.WashoutCertificateFolio.Should().Be("LAV-CIP-2026-0918");
        result.Value.IsFoodGradeCertified.Should().BeTrue();
    }

    [Fact]
    public void MultiTenantPolicy_ShouldEnforceDifferentTolerancesBetweenTenants()
    {
        var policyCompany1 = _tenantPolicyProviderMock.Object.GetPolicy<IIndustrialMachineryWeighingPolicy>(1);
        var policyCompany2 = _tenantPolicyProviderMock.Object.GetPolicy<IIndustrialMachineryWeighingPolicy>(2);

        policyCompany1.MaxTareVariationPercentageTolerance.Should().Be(2.0m);
        policyCompany1.HourMeterInspectionIntervalHours.Should().Be(50);
        policyCompany1.RequiresSemarnatManifestForCollection(false).Should().BeFalse();
        policyCompany1.RequiresSemarnatManifestForCollection(true).Should().BeTrue();

        policyCompany2.MaxTareVariationPercentageTolerance.Should().Be(0.5m);
        policyCompany2.HourMeterInspectionIntervalHours.Should().Be(8);
        policyCompany2.RequiresSemarnatManifestForCollection(false).Should().BeTrue();
        policyCompany2.RequiresSemarnatManifestForCollection(true).Should().BeTrue();
    }

    [Fact]
    public void FluentValidators_TicketValidation_ShouldEnforceBusinessRules()
    {
        var ticketValidator = new CreateWeighingScaleTicketRequestValidator();
        var invalidTicket = new CreateWeighingScaleTicketRequest(
            TicketFolio: "",
            WeighingType: "",
            GrossWeightKg: 1000m,
            TareWeightKg: 1200m, 
            PricePerTon: -50m,
            ClientId: null,
            ClientBusinessName: "",
            VehiclePlates: "",
            DriverName: "",
            ProductName: "",
            ScaleTerminalCode: null,
            Notes: null
        );

        var ticketResult = ticketValidator.Validate(invalidTicket);
        ticketResult.IsValid.Should().BeFalse();
        ticketResult.Errors.Should().Contain(e => e.PropertyName == "TicketFolio");
        ticketResult.Errors.Should().Contain(e => e.PropertyName == "TareWeightKg");
    }
}
