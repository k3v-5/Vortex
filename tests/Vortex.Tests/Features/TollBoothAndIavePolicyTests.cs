using System;
using FluentAssertions;
using Xunit;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class TollBoothAndIavePolicyTests
{
    [Fact]
    public void DefaultTollBoothPolicy_AllowsRateVariance_WithinTolerance()
    {
        var policy = new DefaultTollBoothPolicy();
        var booth = new TollBoothMaster { Rate5Axles = 100.00m, CompanyId = 1 };
        var transaction = new IaveTagTransaction
        {
            CompanyId = 1,
            TagNumber = "IAVE-100",
            VehicleUnitNumber = "T-01",
            DebitedAmount = 102.50m, 
            AxlesDetected = 5,
            CrossingDateTimeUtc = DateTime.UtcNow
        };

        var result = policy.ValidateTollCrossing(transaction, booth, false);

        result.IsAllowed.Should().BeTrue();
        result.Message.Should().Contain("Vortex");
    }

    [Fact]
    public void DefaultTollBoothPolicy_RejectsRateVariance_ExceedingTolerance()
    {
        var policy = new DefaultTollBoothPolicy();
        var booth = new TollBoothMaster { Rate5Axles = 100.00m, CompanyId = 1 };
        var transaction = new IaveTagTransaction
        {
            CompanyId = 1,
            TagNumber = "IAVE-100",
            VehicleUnitNumber = "T-01",
            DebitedAmount = 108.00m, 
            AxlesDetected = 5,
            IsAuthorized = false,
            CrossingDateTimeUtc = DateTime.UtcNow
        };

        var result = policy.ValidateTollCrossing(transaction, booth, false);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("Discrepancia de tarifa");
    }

    [Fact]
    public void SpecializedTollBoothPolicy_RequiresZeroVariance_AndValidUnitNumber()
    {
        var policy = new StrictProfileTollBoothPolicy();
        var booth = new TollBoothMaster { Rate5Axles = 150.00m, CompanyId = 2 };
        var transaction = new IaveTagTransaction
        {
            CompanyId = 2,
            TagNumber = "PASE-200",
            VehicleUnitNumber = "T-02",
            DebitedAmount = 150.50m, 
            AxlesDetected = 5,
            CrossingDateTimeUtc = DateTime.UtcNow
        };

        var result = policy.ValidateTollCrossing(transaction, booth, false);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("Discrepancia tarifaria");
        result.Message.Should().Contain("Tolerancia $0.00 MXN");
    }

    [Fact]
    public void SpecializedTollBoothPolicy_BlocksCrossing_IfUnresolvedDisputeExists()
    {
        var policy = new StrictProfileTollBoothPolicy();
        var booth = new TollBoothMaster { Rate5Axles = 150.00m, CompanyId = 2 };
        var transaction = new IaveTagTransaction
        {
            CompanyId = 2,
            TagNumber = "PASE-200",
            VehicleUnitNumber = "T-02",
            DebitedAmount = 150.00m,
            AxlesDetected = 5,
            CrossingDateTimeUtc = DateTime.UtcNow
        };

        var result = policy.ValidateTollCrossing(transaction, booth, true);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("bloqueada por controversia");
    }

    [Fact]
    public void Policies_GenerateDistinctSecurityDigests()
    {
        var tcuPolicy = new DefaultTollBoothPolicy();
        var rloPolicy = new StrictProfileTollBoothPolicy();

        var tx = new IaveTagTransaction
        {
            CompanyId = 1,
            TagNumber = "IAVE-999",
            VehicleUnitNumber = "ECO-50",
            DebitedAmount = 250.00m,
            CrossingDateTimeUtc = new DateTime(2026, 10, 15, 12, 0, 0, DateTimeKind.Utc)
        };

        var tcuHash = tcuPolicy.GenerateTollSecurityDigest(tx);
        var rloHash = rloPolicy.GenerateTollSecurityDigest(tx);

        tcuHash.Should().NotBeNullOrWhiteSpace();
        rloHash.Should().NotBeNullOrWhiteSpace();
        tcuHash.Should().NotBe(rloHash);
    }
}
