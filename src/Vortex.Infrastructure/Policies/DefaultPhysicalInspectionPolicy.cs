using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPhysicalInspectionPolicy : IPhysicalInspectionPolicy
{
    public string PolicyName => "Vortex Transportes - Estándar Físico-Mecánica-SCT Federal";
    public int SctNom068ValidityMonths => 6;
    public int PreTripValidityHours => 24;
    public int MinimumNom068ChecklistPoints => 54;
    public bool StrictNom068ZeroCriticalTolerance => true;
    public int MaxMinorDefectsAllowedBeforeOutOfService => 5;
    public bool RequireImmediateWorkOrderOnDefect => true;
    public bool RequireDualSignatureSha256 => false;
    public double TirePressureTolerancePsi => 10.0;

    public PhysicalInspectionEvaluation EvaluateNom068Inspection(int criticalDefects, int minorDefects)
    {
        if (criticalDefects > 0)
        {
            return new PhysicalInspectionEvaluation(
                OverallResult: InspectionOverallResult.OutOfServiceRejected,
                CanCirculate: false,
                StatusDescription: $"FUERA DE SERVICIO (RECHAZADO): Se detectaron {criticalDefects} defecto(s) crítico(s) Tipo A conforme a Físico-Mecánica-SCT. La unidad no puede circular.",
                RequiresImmediateWorkOrder: true,
                BlockReason: $"Físico-Mecánica-SCT: {criticalDefects} defecto(s) Tipo A inhabilitante(s)."
            );
        }

        if (minorDefects > MaxMinorDefectsAllowedBeforeOutOfService)
        {
            return new PhysicalInspectionEvaluation(
                OverallResult: InspectionOverallResult.OutOfServiceRejected,
                CanCirculate: false,
                StatusDescription: $"FUERA DE SERVICIO: Se acumularon {minorDefects} defectos menores Tipo B, excediendo el límite permitido de {MaxMinorDefectsAllowedBeforeOutOfService}.",
                RequiresImmediateWorkOrder: true,
                BlockReason: $"Físico-Mecánica-SCT: Exceso de defectos Tipo B ({minorDefects} > {MaxMinorDefectsAllowedBeforeOutOfService})."
            );
        }

        if (minorDefects > 0)
        {
            return new PhysicalInspectionEvaluation(
                OverallResult: InspectionOverallResult.PassedWithObservations,
                CanCirculate: true,
                StatusDescription: $"APROBADO CON OBSERVACIONES: {minorDefects} defecto(s) menor(es) Tipo B detectados. Se autoriza circulación condicionada a OT correctiva.",
                RequiresImmediateWorkOrder: true,
                BlockReason: null
            );
        }

        return new PhysicalInspectionEvaluation(
            OverallResult: InspectionOverallResult.Passed,
            CanCirculate: true,
            StatusDescription: "APROBADO: Unidad 100% conforme a especificaciones físico-mecánicas SCT.",
            RequiresImmediateWorkOrder: false,
            BlockReason: null
        );
    }

    public PreTripEvaluation EvaluatePreTripInspection(int notGoodItemsCount, bool hasCriticalNg)
    {
        if (hasCriticalNg)
        {
            return new PreTripEvaluation(
                TrafficLightStatus: "ROJO",
                IsApprovedForDispatch: false,
                RequiresImmediateShopWorkOrder: true,
                StatusDescription: "DESPACHO BLOQUEADO (SEMÁFORO ROJO): Falla crítica en checklist pre-viaje.",
                BlockReason: "Bloqueo operativo pre-viaje por defecto crítico no apto para circular."
            );
        }

        if (notGoodItemsCount > 3)
        {
            return new PreTripEvaluation(
                TrafficLightStatus: "ROJO",
                IsApprovedForDispatch: false,
                RequiresImmediateShopWorkOrder: true,
                StatusDescription: $"DESPACHO BLOQUEADO: {notGoodItemsCount} puntos no conformes superan el límite de tolerancia preventiva.",
                BlockReason: "Exceso de anomalías en checklist de salida a carretera."
            );
        }

        if (notGoodItemsCount > 0)
        {
            return new PreTripEvaluation(
                TrafficLightStatus: "AMARILLO",
                IsApprovedForDispatch: true,
                RequiresImmediateShopWorkOrder: true,
                StatusDescription: $"AUTORIZADO CON OBSERVACIONES (SEMÁFORO AMARILLO): {notGoodItemsCount} observación(es) menor(es).",
                BlockReason: null
            );
        }

        return new PreTripEvaluation(
            TrafficLightStatus: "VERDE",
            IsApprovedForDispatch: true,
            RequiresImmediateShopWorkOrder: false,
            StatusDescription: "AUTORIZADO (SEMÁFORO VERDE): Checklist pre-viaje 100% aprobado para despacho.",
            BlockReason: null
        );
    }

    public bool IsTirePressureCompliant(double measuredPsi, double standardPsi)
    {
        return Math.Abs(measuredPsi - standardPsi) <= TirePressureTolerancePsi;
    }
}
