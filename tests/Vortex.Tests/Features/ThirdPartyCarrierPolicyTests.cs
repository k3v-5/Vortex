using FluentAssertions;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class ThirdPartyCarrierPolicyTests
{
    [Fact]
    public void DefaultPolicy_Calculates4PercentIvaWithholding_Correctly()
    {
        var policy = new DefaultThirdPartyCarrierPolicy();
        decimal freight = 30000.00m;
        decimal maneuvers = 2000.00m;
        decimal advances = 8000.00m;
        decimal damages = 0.00m;

        var result = policy.CalculateSettlementWithholdings(freight, maneuvers, advances, damages, isResico: false);

        result.TaxableAmount.Should().Be(32000.00m);
        result.IvaAmount.Should().Be(5120.00m);
        result.IvaWithholdingRate.Should().Be(0.04m);
        result.IvaWithholdingAmount.Should().Be(1280.00m);
        result.ResicoWithholdingAmount.Should().Be(0.00m);
        result.TotalAdvancesDeduction.Should().Be(8000.00m);
        result.NetPayableAmount.Should().Be(27840.00m);
        policy.GetPaymentCreditDays().Should().Be(7);
        policy.RequiresCtpatCertification().Should().BeFalse();
    }

    [Fact]
    public void StrictProfilePolicy_EnforcesCtpatAndResico_Correctly()
    {
        var policy = new StrictProfileThirdPartyCarrierPolicy();
        decimal freight = 40000.00m;
        decimal accessorials = 0.00m;
        decimal advances = 10000.00m;
        decimal damages = 0.00m;

        var result = policy.CalculateSettlementWithholdings(freight, accessorials, advances, damages, isResico: true);

        result.TaxableAmount.Should().Be(40000.00m);
        result.IvaAmount.Should().Be(6400.00m);
        result.IvaWithholdingAmount.Should().Be(1600.00m);
        result.ResicoWithholdingRate.Should().Be(0.0125m);
        result.ResicoWithholdingAmount.Should().Be(500.00m);
        result.NetPayableAmount.Should().Be(34300.00m);
        policy.RequiresCtpatCertification().Should().BeTrue();
        policy.GetPaymentCreditDays().Should().Be(15);
    }

    [Fact]
    public void StrictProfilePolicy_ValidatesCarrierEligibility_RequiresCtpat()
    {
        var policy = new StrictProfileThirdPartyCarrierPolicy();
        var carrier = new ThirdPartyCarrier
        {
            Status = "Activo",
            RequiresCtpatCertification = false
        };
        var equipment = new CarrierAssignedEquipment
        {
            Status = "Disponible"
        };

        bool eligible = policy.ValidateCarrierEligibility(carrier, equipment, out var reason);

        eligible.Should().BeFalse();
        reason.Should().Contain("Seguridad");
    }

    [Fact]
    public void DefaultPolicy_ValidatesCarrierEligibility_AllowsActiveCarrier()
    {
        var policy = new DefaultThirdPartyCarrierPolicy();
        var carrier = new ThirdPartyCarrier
        {
            Status = "Activo",
            TaxIdRfc = "ATM980512KK2"
        };
        var equipment = new CarrierAssignedEquipment
        {
            Status = "Disponible",
            InsurancePolicyNumber = "POL-12345",
            InsuranceExpirationDate = System.DateTime.UtcNow.AddMonths(6),
            LicensePlate = "88AA1A",
            Trailer1Plate = "99BB2B"
        };

        bool eligible = policy.ValidateCarrierEligibility(carrier, equipment, out var reason);

        eligible.Should().BeTrue();
        reason.Should().Contain("Apto para despacho operativo");
    }
}
