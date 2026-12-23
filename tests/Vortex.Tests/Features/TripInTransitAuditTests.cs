using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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

public partial class TripInTransitAuditTests
{
    internal VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TripInTransitAuditTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    internal Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<ITripInTransitAuditPolicy>(1))
            .Returns(new DefaultTripInTransitAuditPolicy());
        mock.Setup(p => p.GetPolicy<ITripInTransitAuditPolicy>(2))
            .Returns(new StrictProfileTripInTransitAuditPolicy());
        return mock;
    }

    internal TripInTransitAuditService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();
        var logger = NullLogger<TripInTransitAuditService>.Instance;
        return new TripInTransitAuditService(context, policyMock.Object, logger: logger);
    }

    [Fact]
    public void Policy_Standard_Company1_ShouldAllowFlexibleDomesticTransitAdjustments()
    {
        var policy = new DefaultTripInTransitAuditPolicy();

        policy.CompanyId.Should().Be(1);
        policy.MaxAllowedScheduleDeviationHours.Should().Be(48.0m);
        policy.RequiresMandatorySecurityInspectionCheck.Should().BeFalse();
        policy.RequiresIso17712BoltSeals.Should().BeFalse();

        var equipmentCheck = policy.CanModifyAssignedEquipmentInTransit(hasCustomsClearance: false, isUnderActiveGpsEscort: false);
        equipmentCheck.IsAllowed.Should().BeTrue();

        var reopenCheck = policy.CanReopenFinishedTrip(daysSinceCompletion: 5, isSettledOrInvoiced: false);
        reopenCheck.IsAllowed.Should().BeTrue();

        var oldReopenCheck = policy.CanReopenFinishedTrip(daysSinceCompletion: 8, isSettledOrInvoiced: false);
        oldReopenCheck.IsAllowed.Should().BeFalse();

        var digest = policy.GenerateAuditIntegrityDigest("TEST_PAYLOAD");
        digest.Should().StartWith("VTX-TRANSIT-STD-");
    }

    [Fact]
    public void Policy_Specialized_Company2_ShouldBlockTransitChangesUnderCustomsOrGpsEscort()
    {
        var policy = new StrictProfileTripInTransitAuditPolicy();

        policy.CompanyId.Should().Be(2);
        policy.MaxAllowedScheduleDeviationHours.Should().Be(4.0m);
        policy.RequiresMandatorySecurityInspectionCheck.Should().BeTrue();
        policy.RequiresIso17712BoltSeals.Should().BeTrue();

        var customsCheck = policy.CanModifyAssignedEquipmentInTransit(hasCustomsClearance: true, isUnderActiveGpsEscort: false);
        customsCheck.IsAllowed.Should().BeFalse();
        customsCheck.Message.Should().Contain("Bloqueo de Seguridad");

        var escortCheck = policy.CanModifyAssignedEquipmentInTransit(hasCustomsClearance: false, isUnderActiveGpsEscort: true);
        escortCheck.IsAllowed.Should().BeFalse();
        escortCheck.Message.Should().Contain("Seguridad Patrimonial");

        var reopenCheck = policy.CanReopenFinishedTrip(daysSinceCompletion: 2, isSettledOrInvoiced: false);
        reopenCheck.IsAllowed.Should().BeFalse();
        reopenCheck.Message.Should().Contain("24 horas");

        var digest = policy.GenerateAuditIntegrityDigest("TEST_PAYLOAD");
        digest.Should().StartWith("VTX-TRANSIT-SPEC-");
    }

    [Fact]
    public void Policy_ScheduleAdjustment_ShouldEnforceDelayReasonAndNotification()
    {
        var policy = new StrictProfileTripInTransitAuditPolicy();

        var checkUnnotified = policy.ValidateScheduleAdjustment(deviationHours: 6.0m, delayReasonCode: "TRAFFIC", clientNotified: false);
        checkUnnotified.IsAllowed.Should().BeFalse();
        checkUnnotified.Message.Should().Contain("notificación formal");

        var checkValid = policy.ValidateScheduleAdjustment(deviationHours: 6.0m, delayReasonCode: "CUSTOMS_HOLD", clientNotified: true);
        checkValid.IsAllowed.Should().BeTrue();
    }

    [Fact]
    public async Task RequestTripModification_ShouldCreatePendingModification_AndRecordAuditLog()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateTripInTransitModificationRequest(
            CompanyId: 1,
            TripAssignmentId: 501,
            WaybillNumber: "CP-2026-9011",
            OrderId: 301,
            PreviousTractorId: 10,
            PreviousTractorCode: "TR-10",
            PreviousTrailerId: 20,
            PreviousTrailerCode: "REM-20",
            PreviousSecondaryTrailerId: null,
            PreviousSecondaryTrailerCode: null,
            PreviousOperatorId: 40,
            PreviousOperatorName: "Carlos Méndez",
            PreviousRouteId: 100,
            PreviousRouteName: "Monterrey - Laredo",
            NewTractorId: 15,
            NewTractorCode: "TR-15",
            NewTrailerId: 25,
            NewTrailerCode: "REM-25",
            NewSecondaryTrailerId: null,
            NewSecondaryTrailerCode: null,
            NewOperatorId: 42,
            NewOperatorName: "Roberto Garza",
            NewRouteId: 100,
            NewRouteName: "Monterrey - Laredo",
            ModificationType: "TRACTOR_SWAP",
            Reason: "Falla mecánica en alternador km 142 de autopista",
            HasCustomsClearance: false,
            IsUnderActiveGpsEscort: false
        );

        var result = await service.RequestTripModificationAsync(request, "SupervisorTrafico");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.IsAuthorized.Should().BeFalse();
        result.Value.NewTractorCode.Should().Be("TR-15");
        result.Value.AuditDigestSha256.Should().StartWith("VTX-TRANSIT-STD-");

        var storedMod = await context.TripInTransitModifications.FirstOrDefaultAsync(m => m.TripAssignmentId == 501);
        storedMod.Should().NotBeNull();
        storedMod!.AuditDigestSha256.Should().NotBeEmpty();

        var auditLog = await context.TripInTransitAuditLogs.FirstOrDefaultAsync(l => l.TripAssignmentId == 501);
        auditLog.Should().NotBeNull();
        auditLog!.ActionType.Should().Be("MODIFICATION_REQUESTED");
    }

    [Fact]
    public async Task RequestTripModification_ShouldBeBlockedForCompany2_WhenCustomsCleared()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateTripInTransitModificationRequest(
            CompanyId: 2,
            TripAssignmentId: 601,
            WaybillNumber: "EXP-2026-0044",
            OrderId: 302,
            PreviousTractorId: 10,
            PreviousTractorCode: "TR-10",
            PreviousTrailerId: 20,
            PreviousTrailerCode: "REM-20",
            PreviousSecondaryTrailerId: null,
            PreviousSecondaryTrailerCode: null,
            PreviousOperatorId: 40,
            PreviousOperatorName: "Carlos Méndez",
            PreviousRouteId: 100,
            PreviousRouteName: "Nuevo Laredo - San Antonio",
            NewTractorId: 15,
            NewTractorCode: "TR-15",
            NewTrailerId: 25,
            NewTrailerCode: "REM-25",
            NewSecondaryTrailerId: null,
            NewSecondaryTrailerCode: null,
            NewOperatorId: 42,
            NewOperatorName: "Roberto Garza",
            NewRouteId: 100,
            NewRouteName: "Nuevo Laredo - San Antonio",
            ModificationType: "TRACTOR_SWAP",
            Reason: "Cambio de tracto solicitado por cliente",
            HasCustomsClearance: true, 
            IsUnderActiveGpsEscort: false
        );

        var result = await service.RequestTripModificationAsync(request, "Dispatcher");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Bloqueo de Seguridad");
    }

}
