using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfilePhysicalInspectionPolicy : IPhysicalInspectionPolicy
{
    public string PolicyName => "Vortex Logistics - Seguridad / HazMat / Físico-Mecánica Estricto";
    public int SctNom068ValidityMonths => 3;
    public int PreTripValidityHours => 12;
    public int MinimumNom068ChecklistPoints => 54;
    public bool StrictNom068ZeroCriticalTolerance => true;
    public int MaxMinorDefectsAllowedBeforeOutOfService => 2;
    public bool RequireImmediateWorkOrderOnDefect => true;
    public bool RequireDualSignatureSha256 => true;
    public double TirePressureTolerancePsi => 5.0;

    public PhysicalInspectionEvaluation EvaluateNom068Inspection(int criticalDefects, int minorDefects)
    {
        if (criticalDefects > 0)
        {
            return new PhysicalInspectionEvaluation(
                OverallResult: InspectionOverallResult.OutOfServiceRejected,
                CanCirculate: false,
                StatusDescription: $"BLOQUEO INMEDIATO Seguridad/HAZMAT: {criticalDefects} defecto(s) crítico(s) Tipo A detectados. Inmovilización obligatoria de la unidad.",
                RequiresImmediateWorkOrder: true,
                BlockReason: $"Seguridad / HazMat: Cero tolerancia a defectos críticos ({criticalDefects} Tipo A encontrados)."
            );
        }

        if (minorDefects > MaxMinorDefectsAllowedBeforeOutOfService)
        {
            return new PhysicalInspectionEvaluation(
                OverallResult: InspectionOverallResult.OutOfServiceRejected,
                CanCirculate: false,
                StatusDescription: $"FUERA DE SERVICIO: {minorDefects} defectos menores exceden el límite Seguridad de {MaxMinorDefectsAllowedBeforeOutOfService}.",
                RequiresImmediateWorkOrder: true,
                BlockReason: $"Seguridad: Límite estricto de observaciones menores superado ({minorDefects} > {MaxMinorDefectsAllowedBeforeOutOfService})."
            );
        }

        if (minorDefects > 0)
        {
            return new PhysicalInspectionEvaluation(
                OverallResult: InspectionOverallResult.PassedWithObservations,
                CanCirculate: true,
                StatusDescription: $"APROBADO CONDICIONADO: {minorDefects} defecto(s) menor(es) con orden de trabajo preventiva inmediata.",
                RequiresImmediateWorkOrder: true,
                BlockReason: null
            );
        }

        return new PhysicalInspectionEvaluation(
            OverallResult: InspectionOverallResult.Passed,
            CanCirculate: true,
            StatusDescription: "CERTIFICADO DE CONFORMIDAD PLENA: Inspección 100% aprobada bajo estándares Seguridad y Físico-Mecánica-SCT.",
            RequiresImmediateWorkOrder: false,
            BlockReason: null
        );
    }

    public PreTripEvaluation EvaluatePreTripInspection(int notGoodItemsCount, bool hasCriticalNg)
    {
        if (hasCriticalNg || notGoodItemsCount > 1)
        {
            return new PreTripEvaluation(
                TrafficLightStatus: "ROJO",
                IsApprovedForDispatch: false,
                RequiresImmediateShopWorkOrder: true,
                StatusDescription: "DESPACHO BLOQUEADO Seguridad (SEMÁFORO ROJO): Anomalía en inspección pre-viaje o exceso de observaciones (>1).",
                BlockReason: "Inmovilización operativa de seguridad vial Seguridad/HazMat."
            );
        }

        if (notGoodItemsCount == 1)
        {
            return new PreTripEvaluation(
                TrafficLightStatus: "AMARILLO",
                IsApprovedForDispatch: true,
                RequiresImmediateShopWorkOrder: true,
                StatusDescription: "DESPACHO BAJO MONITOREO (SEMÁFORO AMARILLO): 1 observación menor autorizada con compromiso de taller en destino.",
                BlockReason: null
            );
        }

        return new PreTripEvaluation(
            TrafficLightStatus: "VERDE",
            IsApprovedForDispatch: true,
            RequiresImmediateShopWorkOrder: false,
            StatusDescription: "DESPACHO AUTORIZADO (SEMÁFORO VERDE): Inspección pre-viaje 100% conforme para cruce y carretera.",
            BlockReason: null
        );
    }

    public bool IsTirePressureCompliant(double measuredPsi, double standardPsi)
    {
        return Math.Abs(measuredPsi - standardPsi) <= TirePressureTolerancePsi;
    }
}
