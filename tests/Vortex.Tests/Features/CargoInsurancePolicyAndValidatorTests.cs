using System;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class CargoInsurancePolicyAndValidatorTests
{
    private readonly DefaultCargoInsurancePolicy _defaultPolicy = new();
    private readonly StrictProfileCargoInsurancePolicy _specializedPolicy = new();

    [Fact]
    public void CargoInsurancePolicies_DefaultVsSpecialized_EnforcesAppropriateTenancyRules()
    {
        _defaultPolicy.CompanyId.Should().Be(1);
        _defaultPolicy.CompanyName.Should().Be("Vortex Transportes");
        _defaultPolicy.DefaultDeductibleMaterialDamagePercent.Should().Be(5.0m);
        _defaultPolicy.DefaultDeductibleTotalTheftPercent.Should().Be(10.0m);
        _defaultPolicy.DefaultDeductibleCargoPercent.Should().Be(10.0m);
        _defaultPolicy.RequiresMandatoryAllRiskCargoInsurance().Should().BeFalse();
        _defaultPolicy.RequiresCrossBorderDotEndorsement().Should().BeFalse();

        _specializedPolicy.CompanyId.Should().Be(2);
        _specializedPolicy.CompanyName.Should().Contain("Vortex Logistics");
        _specializedPolicy.DefaultDeductibleMaterialDamagePercent.Should().Be(3.0m);
        _specializedPolicy.DefaultDeductibleTotalTheftPercent.Should().Be(5.0m);
        _specializedPolicy.DefaultDeductibleCargoPercent.Should().Be(0.0m);
        _specializedPolicy.RequiresMandatoryAllRiskCargoInsurance().Should().BeTrue();
        _specializedPolicy.RequiresCrossBorderDotEndorsement().Should().BeTrue();
    }

    [Fact]
    public void CargoInsurancePolicy_CalculateClaimLiabilityDistribution_EnforcesLFTArt110Cap()
    {
        var monthlySalary = 12000m;

        var (cov1, op1, comp1) = _defaultPolicy.CalculateClaimLiabilityDistribution(
            totalDamageCost: 40000m,
            deductibleRatePercent: 10m,
            isOperatorNegligent: true,
            operatorMonthlySalary: monthlySalary);

        cov1.Should().Be(36000m);
        op1.Should().Be(2000m);
        comp1.Should().Be(2000m);

        var (cov2, op2, comp2) = _defaultPolicy.CalculateClaimLiabilityDistribution(
            totalDamageCost: 300000m,
            deductibleRatePercent: 10m,
            isOperatorNegligent: true,
            operatorMonthlySalary: monthlySalary);

        cov2.Should().Be(270000m);
        op2.Should().Be(12000m);
        comp2.Should().Be(18000m);

        var (cov3, op3, comp3) = _specializedPolicy.CalculateClaimLiabilityDistribution(
            totalDamageCost: 50000m,
            deductibleRatePercent: 5m,
            isOperatorNegligent: false,
            operatorMonthlySalary: monthlySalary);

        cov3.Should().Be(47500m);
        op3.Should().Be(0m);
        comp3.Should().Be(2500m);
    }

    [Fact]
    public void CargoInsuranceValidators_ValidateInputsCorrectly()
    {
        var policyValidator = new CreateVehicleCargoInsurancePolicyValidator();
        var invalidPolicy = new CreateVehicleCargoInsurancePolicyDto(
            PolicyFolio: "",
            InsuranceCarrierName: "",
            PolicyType: "",
            UnitId: null,
            UnitEconomicNumber: null,
            TrailerId: null,
            TrailerEconomicNumber: null,
            PolicyStartUtc: DateTime.UtcNow,
            PolicyExpirationUtc: DateTime.UtcNow.AddDays(-1),
            InsuredSumAmount: -100m,
            AnnualPremiumAmount: 0m,
            DeductiveMaterialDamagePercent: -1m,
            DeductiveTotalTheftPercent: 0m,
            DeductiveCargoPercent: 0m,
            Currency: "MXN",
            ContactPhoneEmergency: null,
            AgentBrokerName: null,
            Notes: string.Empty);

        var policyResult = policyValidator.Validate(invalidPolicy);
        policyResult.IsValid.Should().BeFalse();
        policyResult.Errors.Should().Contain(e => e.PropertyName == "PolicyFolio");
        policyResult.Errors.Should().Contain(e => e.PropertyName == "InsuranceCarrierName");
        policyResult.Errors.Should().Contain(e => e.PropertyName == "PolicyExpirationUtc");

        var siniestroValidator = new CreateAccidentSiniestroRecordValidator();
        var invalidSiniestro = new CreateAccidentSiniestroRecordDto(
            InsuranceReportNumber: "",
            InsurancePolicyId: null,
            AssignmentOrderId: null,
            AssignmentOrderFolio: null,
            UnitId: null,
            UnitEconomicNumber: "",
            TrailerEconomicNumber: null,
            OperatorEmployeeId: null,
            OperatorName: "",
            IncidentDateUtc: DateTime.UtcNow.AddDays(2),
            HighwayLocationDescription: "",
            Latitude: null,
            Longitude: null,
            SiniestroType: "",
            SiniestroSeverity: "LEVE",
            HasInjuries: false,
            InjuredPersonsCount: 0,
            HasFatalities: false,
            FatalitiesCount: 0,
            IsCompanyAtFault: false,
            RequiresCraneTowTruck: false,
            TowYardLocation: string.Empty,
            DriverDeclarationStatement: string.Empty,
            LegalRepresentativeAssigned: string.Empty,
            Notes: string.Empty);

        var siniestroResult = siniestroValidator.Validate(invalidSiniestro);
        siniestroResult.IsValid.Should().BeFalse();
        siniestroResult.Errors.Should().Contain(e => e.PropertyName == "InsuranceReportNumber");
        siniestroResult.Errors.Should().Contain(e => e.PropertyName == "UnitEconomicNumber");
        siniestroResult.Errors.Should().Contain(e => e.PropertyName == "IncidentDateUtc");

        var claimValidator = new CreateCargoDamageClaimRecordValidator();
        var invalidClaim = new CreateCargoDamageClaimRecordDto(
            AccidentSiniestroRecordId: null,
            AssignmentOrderId: 0,
            AssignmentOrderFolio: "",
            CustomerId: 0,
            CustomerBusinessName: "",
            GoodsDescription: "",
            SerialOrVinNumber: null,
            DamageOrigin: "",
            DamageExternalPart: "",
            DamageType: "",
            DamageSeverity: "",
            ClaimedDamageAmount: 0m,
            IsOperatorNegligent: false,
            OperatorMonthlySalary: 0m,
            ResolutionNotes: string.Empty);

        var claimResult = claimValidator.Validate(invalidClaim);
        claimResult.IsValid.Should().BeFalse();
        claimResult.Errors.Should().Contain(e => e.PropertyName == "AssignmentOrderId");
        claimResult.Errors.Should().Contain(e => e.PropertyName == "ClaimedDamageAmount");
    }
}
