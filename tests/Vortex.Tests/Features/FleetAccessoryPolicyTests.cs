using System;
using System.Collections.Generic;
using FluentAssertions;
using Xunit;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class FleetAccessoryPolicyTests
{
    [Fact]
    public void Policy_DefaultFleetAccessoryPolicy_PermitsDispatch_WhenBasicExtinguisherPresent()
    {
        var policy = new DefaultFleetAccessoryPolicy();
        var accessories = new List<VehicleAccessoryAssignment>
        {
            new()
            {
                AccessoryCode = "EXT-ABC-01",
                AccessoryName = "Extintor de Polvo Químico Seco 6kg",
                PhysicalCondition = AccessoryPhysicalCondition.Good,
                Status = AccessoryAssignmentStatus.Active
            }
        };

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(accessories, isRefrigerated: false, isHazardous: false, isCrossBorderCtpat: false);

        isAllowed.Should().BeTrue();
        reason.Should().Contain("autorizado");
    }

    [Fact]
    public void Policy_DefaultFleetAccessoryPolicy_BlocksDispatch_WhenNoExtinguisher()
    {
        var policy = new DefaultFleetAccessoryPolicy();
        var accessories = new List<VehicleAccessoryAssignment>
        {
            new()
            {
                AccessoryCode = "SPOILER-01",
                AccessoryName = "Deflector de Cabina Superior",
                PhysicalCondition = AccessoryPhysicalCondition.Good,
                Status = AccessoryAssignmentStatus.Active
            }
        };

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(accessories, isRefrigerated: false, isHazardous: false, isCrossBorderCtpat: false);

        isAllowed.Should().BeFalse();
        reason.Should().Contain("extinguidor");
    }

    [Fact]
    public void Policy_DefaultFleetAccessoryPolicy_BlocksDispatch_WhenHazardousMaterialWithoutSafetyKit()
    {
        var policy = new DefaultFleetAccessoryPolicy();
        var accessories = new List<VehicleAccessoryAssignment>
        {
            new()
            {
                AccessoryCode = "EXT-01",
                AccessoryName = "Extinguidor",
                PhysicalCondition = AccessoryPhysicalCondition.Good,
                Status = AccessoryAssignmentStatus.Active
            }
        };

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(accessories, isRefrigerated: false, isHazardous: true, isCrossBorderCtpat: false);

        isAllowed.Should().BeFalse();
        reason.Should().Contain("peligrosos");
    }

    [Fact]
    public void Policy_StrictProfileFleetAccessoryPolicy_BlocksDispatch_WhenOnlyOneExtinguisher()
    {
        var policy = new StrictProfileFleetAccessoryPolicy();
        var accessories = new List<VehicleAccessoryAssignment>
        {
            new()
            {
                AccessoryCode = "EXT-01",
                AccessoryName = "Extintor Cabina",
                PhysicalCondition = AccessoryPhysicalCondition.Good,
                Status = AccessoryAssignmentStatus.Active
            },
            new()
            {
                AccessoryCode = "TRIAN-01",
                AccessoryName = "Triángulos Reflejantes",
                PhysicalCondition = AccessoryPhysicalCondition.Good,
                Status = AccessoryAssignmentStatus.Active
            }
        };

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(accessories, isRefrigerated: false, isHazardous: false, isCrossBorderCtpat: false);

        isAllowed.Should().BeFalse();
        reason.Should().Contain("doble extinguidor");
    }

    [Fact]
    public void Policy_StrictProfileFleetAccessoryPolicy_BlocksDispatch_WhenCrossBorderWithoutSatelliteLock()
    {
        var policy = new StrictProfileFleetAccessoryPolicy();
        var accessories = new List<VehicleAccessoryAssignment>
        {
            new() { AccessoryCode = "EXT-01", AccessoryName = "Extintor 1", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "EXT-02", AccessoryName = "Extintor 2", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "TRIAN-01", AccessoryName = "Triángulos Reflejantes", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active }
        };

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(accessories, isRefrigerated: false, isHazardous: false, isCrossBorderCtpat: true);

        isAllowed.Should().BeFalse();
        reason.Should().Contain("candado satelital");
    }

    [Fact]
    public void Policy_StrictProfileFleetAccessoryPolicy_BlocksDispatch_WhenRefrigeratedWithoutCalibratedThermograph()
    {
        var policy = new StrictProfileFleetAccessoryPolicy();
        var accessories = new List<VehicleAccessoryAssignment>
        {
            new() { AccessoryCode = "EXT-01", AccessoryName = "Extintor 1", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "EXT-02", AccessoryName = "Extintor 2", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "CAND-01", AccessoryName = "Candado Satelital Activo", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "TRIAN-01", AccessoryName = "Triángulos Reflejantes", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active }
        };

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(accessories, isRefrigerated: true, isHazardous: false, isCrossBorderCtpat: true);

        isAllowed.Should().BeFalse();
        reason.Should().Contain("termógrafo");
    }

    [Fact]
    public void Policy_StrictProfileFleetAccessoryPolicy_PermitsDispatch_WhenAllSecurityAccessoriesPresentAndCalibrated()
    {
        var policy = new StrictProfileFleetAccessoryPolicy();
        var accessories = new List<VehicleAccessoryAssignment>
        {
            new() { AccessoryCode = "EXT-01", AccessoryName = "Extintor 1", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "EXT-02", AccessoryName = "Extintor 2", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "CAND-SAT-01", AccessoryName = "Candado Satelital GPS", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "TERMO-NIST-01", AccessoryName = "Termógrafo Calibrado NIST", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active },
            new() { AccessoryCode = "TRIAN-01", AccessoryName = "Juego de Triángulos", PhysicalCondition = AccessoryPhysicalCondition.Good, Status = AccessoryAssignmentStatus.Active }
        };

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(accessories, isRefrigerated: true, isHazardous: false, isCrossBorderCtpat: true);

        isAllowed.Should().BeTrue();
        reason.Should().Contain("100% conforme");
    }

    [Fact]
    public void Policy_GenerateIntegrityHash_ProducesDeterministicSha256OrHmac()
    {
        var defaultPolicy = new DefaultFleetAccessoryPolicy();
        var specializedPolicy = new StrictProfileFleetAccessoryPolicy();

        var hash1 = defaultPolicy.GenerateIntegrityHash(1, "ASG-001", "EXT-01", "SN-9999", "OPERADOR1");
        var hash2 = defaultPolicy.GenerateIntegrityHash(1, "ASG-001", "EXT-01", "SN-9999", "OPERADOR1");
        var specHash = specializedPolicy.GenerateIntegrityHash(2, "ASG-001", "EXT-01", "SN-9999", "OPERADOR1");

        hash1.Should().NotBeNullOrEmpty();
        hash1.Should().Be(hash2);
        specHash.Should().NotBe(hash1);
    }
}
