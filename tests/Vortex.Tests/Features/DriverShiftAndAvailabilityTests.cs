using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class DriverShiftAndAvailabilityTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"DriverAvailabilityTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private static Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IDriverShiftAndAvailabilityPolicy>(1))
            .Returns(new DefaultDriverShiftAndAvailabilityPolicy());
        mock.Setup(p => p.GetPolicy<IDriverShiftAndAvailabilityPolicy>(2))
            .Returns(new StrictProfileDriverShiftAndAvailabilityPolicy());
        return mock;
    }

    private static DriverShiftAndAvailabilityService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();
        var logger = NullLogger<DriverShiftAndAvailabilityService>.Instance;
        return new DriverShiftAndAvailabilityService(context, policyMock.Object, logger);
    }

    [Fact]
    public void Policy_DefaultCompany1_ValidatesNom087RestLimits()
    {
        var policy = new DefaultDriverShiftAndAvailabilityPolicy();

        policy.CompanyId.Should().Be(1);
        policy.MaxDailyDrivingHoursAllowed.Should().Be(14.0m);
        policy.MaxContinuousDrivingHoursWithoutBreak.Should().Be(5.0m);
        policy.MandatoryBreakMinutes.Should().Be(30);
        policy.MandatoryConsecutiveDailyRestHours.Should().Be(8.0m);
        policy.MinimumAdvanceNoticeHoursForAbsence.Should().Be(24);
        policy.MinimumOnCallGuardRatioPercentage.Should().Be(10.0m);
        policy.CryptoSealPrefix.Should().Be("VTX-DRIVER-REST-NOM087-SHA256");

        policy.ValidateRestCycleCompliance(12.0m, 4.0m, 30, out string reason1).Should().BeTrue();
        reason1.Should().BeEmpty();

        policy.ValidateRestCycleCompliance(15.0m, 4.0m, 30, out string reason2).Should().BeFalse();
        reason2.Should().Contain("Exceso de jornada");

        policy.ValidateRestCycleCompliance(8.0m, 6.0m, 15, out string reason3).Should().BeFalse();
        reason3.Should().Contain("Falta de pausa obligatoria");
    }

    [Fact]
    public void Policy_SpecializedCompany2_ValidatesDotHosRules()
    {
        var policy = new StrictProfileDriverShiftAndAvailabilityPolicy();

        policy.CompanyId.Should().Be(2);
        policy.MaxDailyDrivingHoursAllowed.Should().Be(11.0m);
        policy.MaxContinuousDrivingHoursWithoutBreak.Should().Be(8.0m);
        policy.MandatoryBreakMinutes.Should().Be(30);
        policy.MandatoryConsecutiveDailyRestHours.Should().Be(10.0m);
        policy.MinimumAdvanceNoticeHoursForAbsence.Should().Be(48);
        policy.MinimumOnCallGuardRatioPercentage.Should().Be(15.0m);
        policy.CryptoSealPrefix.Should().Be("VTXSEC-DRIVER-HOS-BINATIONAL-SHA256");

        policy.ValidateRestCycleCompliance(10.0m, 6.0m, 30, out string reason1).Should().BeTrue();
        reason1.Should().BeEmpty();

        policy.ValidateRestCycleCompliance(12.0m, 5.0m, 30, out string reason2).Should().BeFalse();
        reason2.Should().Contain("11-Hour Rule");

        policy.ValidateAdvanceNoticeCompliance(36, out string noticeReason).Should().BeFalse();
        noticeReason.Should().Contain("Seguridad");
    }

    [Fact]
    public async Task Service_RegisterDailyAvailability_CreatesOrUpdatesRecord()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);
        var today = DateTime.UtcNow.Date;

        var request = new RegisterDriverDailyAvailabilityRequest(
            CompanyId: 1,
            AvailabilityDateUtc: today,
            DriverId: 101,
            DriverName: "Juan Pérez Operador",
            DriverEmployeeNumber: "EMP-101",
            AssignedTractorId: 201,
            TractorEconomicNumber: "TR-501",
            AssignedTrailerId: 301,
            TrailerEconomicNumber: "REM-801",
            OperationalCellId: 10,
            OperationalCellName: "Célula Bajío - Refrigerado",
            AvailabilityStatus: "DISPONIBLE",
            DrivingHoursAccumulated: 4.5m,
            RestHoursAccumulated: 8.0m,
            IsOnCallGuard: false,
            IsTeamDrivingEligible: true,
            Notes: "Unidad limpia y lista para despacho",
            CreatedBy: "DISPATCHER_USER"
        );

        var result = await service.CreateDailyAvailabilityAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.DriverName.Should().Be("Juan Pérez Operador");
        result.Value.DigitalSignatureSha256.Should().NotBeNullOrWhiteSpace();

        var updateRequest = request with { AvailabilityStatus = "EN_TRANSITO", DrivingHoursAccumulated = 7.0m };
        var updateResult = await service.CreateDailyAvailabilityAsync(updateRequest);

        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value!.AvailabilityStatus.Should().Be("EN_TRANSITO");
        updateResult.Value.DrivingHoursAccumulated.Should().Be(7.0m);
        context.DriverDailyAvailabilityRecords.Count().Should().Be(1);
    }

    [Fact]
    public async Task Service_EvaluateRestCycle_CompliantCycle_ReturnsSuccess()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new EvaluateDriverRestCycleRequest(
            CompanyId: 1,
            DriverId: 102,
            DriverName: "Roberto González",
            ShiftDateUtc: DateTime.UtcNow.Date,
            DrivingHoursAccumulated: 10.0m,
            RestHoursAccumulated: 8.5m,
            LastBreakStartUtc: DateTime.UtcNow.AddHours(-4),
            LastBreakDurationMinutes: 35,
            ContinuousDrivingHoursWithoutBreak: 4.0m,
            AuditorUser: "AUDITOR_SEGURIDAD"
        );

        var result = await service.EvaluateRestCycleAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsNom087Compliant.Should().BeTrue();
        result.Value.ViolationCode.Should().Be("NONE");
        result.Value.Status.Should().Be("COMPLIANT");
        result.Value.DigitalAuditSealSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Service_EvaluateRestCycle_ExceededDrivingHours_FlagsViolation()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new EvaluateDriverRestCycleRequest(
            CompanyId: 1,
            DriverId: 103,
            DriverName: "Carlos Méndez",
            ShiftDateUtc: DateTime.UtcNow.Date,
            DrivingHoursAccumulated: 15.5m,
            RestHoursAccumulated: 4.0m,
            LastBreakStartUtc: DateTime.UtcNow.AddHours(-2),
            LastBreakDurationMinutes: 30,
            ContinuousDrivingHoursWithoutBreak: 3.0m,
            AuditorUser: "AUDITOR_SEGURIDAD"
        );

        var result = await service.EvaluateRestCycleAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsNom087Compliant.Should().BeFalse();
        result.Value.ViolationCode.Should().Be("EXCEEDED_MAX_DRIVING");
        result.Value.ViolationNotes.Should().Contain("Exceso de jornada");
        result.Value.Status.Should().Be("VIOLATION");
    }

    [Fact]
    public async Task Service_EvaluateRestCycle_DotHosViolation_FlagsViolation()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new EvaluateDriverRestCycleRequest(
            CompanyId: 2,
            DriverId: 104,
            DriverName: "Ernesto Ruiz FAST",
            ShiftDateUtc: DateTime.UtcNow.Date,
            DrivingHoursAccumulated: 12.0m,
            RestHoursAccumulated: 9.0m,
            LastBreakStartUtc: DateTime.UtcNow.AddHours(-3),
            LastBreakDurationMinutes: 30,
            ContinuousDrivingHoursWithoutBreak: 4.0m,
            AuditorUser: "DOT_AUDITOR"
        );

        var result = await service.EvaluateRestCycleAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsNom087Compliant.Should().BeFalse();
        result.Value.ViolationCode.Should().Be("EXCEEDED_MAX_DRIVING");
        result.Value.ViolationNotes.Should().Contain("11-Hour Rule");
    }
}
