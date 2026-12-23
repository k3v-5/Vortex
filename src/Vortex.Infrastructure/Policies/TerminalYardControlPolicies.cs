using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTerminalYardControlPolicy : ITerminalYardControlPolicy
{
    public decimal GetDefaultSpottingFee() => 350.00m;
    public int GetMaxDwellHoursBeforeDemurrage() => 72;
    public bool RequiresHighSecuritySealOnGateOut() => false;

    public (bool IsValid, string? ErrorMessage) ValidateGateInspection(TerminalGateEventType eventType, bool hasCriticalHazard, bool hasSealIssue, string? sealNumber)
    {
        if (hasCriticalHazard)
        {
            return (false, "YARD_CRITICAL_HAZARD_REJECTED: La unidad presenta riesgo crítico mecánico que impide el tránsito.");
        }

        if (eventType == TerminalGateEventType.GateOut && hasSealIssue)
        {
            return (false, "YARD_SEAL_DISCREPANCY: Discrepancia en sellos reportada durante la salida.");
        }

        return (true, null);
    }

    public (bool IsAllowed, string? ErrorMessage) ValidateSpotReallocation(TerminalSpotType spotType, TerminalSpotOccupancyStatus currentStatus)
    {
        if (currentStatus == TerminalSpotOccupancyStatus.BlockedMaintenance)
        {
            return (false, "SPOT_BLOCKED_FOR_MAINTENANCE: El cajón seleccionado se encuentra bloqueado por mantenimiento de patio.");
        }

        if (currentStatus == TerminalSpotOccupancyStatus.Occupied)
        {
            return (false, "SPOT_ALREADY_OCCUPIED: El cajón destino ya se encuentra ocupado por otra unidad.");
        }

        return (true, null);
    }
}

public class StrictProfileTerminalYardControlPolicy : ITerminalYardControlPolicy
{
    public decimal GetDefaultSpottingFee() => 550.00m;
    public int GetMaxDwellHoursBeforeDemurrage() => 24;
    public bool RequiresHighSecuritySealOnGateOut() => true;

    public (bool IsValid, string? ErrorMessage) ValidateGateInspection(TerminalGateEventType eventType, bool hasCriticalHazard, bool hasSealIssue, string? sealNumber)
    {
        if (hasCriticalHazard)
        {
            return (false, "VTXSEC_GATE_REJECTED: Inspección de 17 puntos reprobada por riesgo crítico o falla estructural.");
        }

        if (eventType == TerminalGateEventType.GateOut)
        {
            if (string.IsNullOrWhiteSpace(sealNumber))
            {
                return (false, "VTXSEC_SEAL_MANDATORY: Protocolo Seguridad exige número de sello de alta seguridad ISO 17712 para salida.");
            }

            if (hasSealIssue)
            {
                return (false, "VTXSEC_SEAL_COMPROMISED: Sello violado, no coincidente o con alteración física.");
            }
        }

        return (true, null);
    }

    public (bool IsAllowed, string? ErrorMessage) ValidateSpotReallocation(TerminalSpotType spotType, TerminalSpotOccupancyStatus currentStatus)
    {
        if (currentStatus == TerminalSpotOccupancyStatus.BlockedMaintenance)
        {
            return (false, "SPOT_BLOCKED_FOR_MAINTENANCE: Cajón restringido por cuarentena o mantenimiento de infraestructura.");
        }

        if (currentStatus == TerminalSpotOccupancyStatus.Occupied || currentStatus == TerminalSpotOccupancyStatus.Reserved)
        {
            return (false, "VTXSEC_SPOT_NOT_AVAILABLE: El cajón seleccionado no está libre (ocupado o reservado para convoy prioritario).");
        }

        return (true, null);
    }
}
