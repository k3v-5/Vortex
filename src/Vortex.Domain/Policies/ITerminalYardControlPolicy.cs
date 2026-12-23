using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITerminalYardControlPolicy
{
    decimal GetDefaultSpottingFee();
    int GetMaxDwellHoursBeforeDemurrage();
    bool RequiresHighSecuritySealOnGateOut();
    (bool IsValid, string? ErrorMessage) ValidateGateInspection(TerminalGateEventType eventType, bool hasCriticalHazard, bool hasSealIssue, string? sealNumber);
    (bool IsAllowed, string? ErrorMessage) ValidateSpotReallocation(TerminalSpotType spotType, TerminalSpotOccupancyStatus currentStatus);
}
