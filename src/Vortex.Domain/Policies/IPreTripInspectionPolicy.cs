using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record PreTripPolicyEvaluationResult(
    bool IsDispatchAllowed,
    string OverallStatusLamp,
    string? BlockReason,
    bool RequiresWorkOrder,
    int CriticalDefectsCount,
    int MajorDefectsCount,
    int MinorDefectsCount
);

public interface IPreTripInspectionPolicy
{
    string CompanyName { get; }
    int ValidityHours { get; }
    bool RequiresCtpat17PointsMandatory { get; }
    bool RequiresIso17712SealVerification { get; }
    bool RequiresDualDigitalSignature { get; }
    decimal MinimumBrakeLiningThicknessMm { get; }
    bool BlockDispatchOnAnyCriticalDefect { get; }
    bool RequiresWorkOrderOnFailedItem { get; }

    PreTripPolicyEvaluationResult EvaluateInspection(PreTripVehicleInspection inspection, IEnumerable<PreTripInspectionItem> items);
}

public class DefaultPreTripInspectionPolicy : IPreTripInspectionPolicy
{
    public string CompanyName => "Vortex Transportes (Estándar Físico-Mecánica-SCT)";
    public int ValidityHours => 24;
    public bool RequiresCtpat17PointsMandatory => false;
    public bool RequiresIso17712SealVerification => false;
    public bool RequiresDualDigitalSignature => false;
    public decimal MinimumBrakeLiningThicknessMm => 6.0m;
    public bool BlockDispatchOnAnyCriticalDefect => true;
    public bool RequiresWorkOrderOnFailedItem => true;

    public PreTripPolicyEvaluationResult EvaluateInspection(PreTripVehicleInspection inspection, IEnumerable<PreTripInspectionItem> items)
    {
        var itemList = items?.ToList() ?? new List<PreTripInspectionItem>();
        int criticalCount = itemList.Count(i => !i.IsApproved && i.Severity == "CRITICA");
        int majorCount = itemList.Count(i => !i.IsApproved && i.Severity == "MAYOR");
        int minorCount = itemList.Count(i => !i.IsApproved && i.Severity == "MENOR");

        bool requiresWo = (criticalCount + majorCount + minorCount) > 0;

        if (criticalCount > 0)
        {
            return new PreTripPolicyEvaluationResult(
                IsDispatchAllowed: false,
                OverallStatusLamp: "ROJO_DESPACHO_BLOQUEADO",
                BlockReason: $"Bloqueo de despacho: {criticalCount} falla(s) crítica(s) detectada(s) conforme a Físico-Mecánica-SCT.",
                RequiresWorkOrder: requiresWo,
                CriticalDefectsCount: criticalCount,
                MajorDefectsCount: majorCount,
                MinorDefectsCount: minorCount
            );
        }

        if (majorCount > 0)
        {
            return new PreTripPolicyEvaluationResult(
                IsDispatchAllowed: false,
                OverallStatusLamp: "AMARILLO_OBSERVACIONES",
                BlockReason: $"Despacho suspendido: {majorCount} anomalía(s) mayor(es) requiere(n) pase a taller antes de salir a carretera.",
                RequiresWorkOrder: requiresWo,
                CriticalDefectsCount: criticalCount,
                MajorDefectsCount: majorCount,
                MinorDefectsCount: minorCount
            );
        }

        if (minorCount > 0)
        {
            return new PreTripPolicyEvaluationResult(
                IsDispatchAllowed: true,
                OverallStatusLamp: "AMARILLO_OBSERVACIONES",
                BlockReason: null,
                RequiresWorkOrder: requiresWo,
                CriticalDefectsCount: criticalCount,
                MajorDefectsCount: majorCount,
                MinorDefectsCount: minorCount
            );
        }

        return new PreTripPolicyEvaluationResult(
            IsDispatchAllowed: true,
            OverallStatusLamp: "VERDE_LIBERADO",
            BlockReason: null,
            RequiresWorkOrder: false,
            CriticalDefectsCount: 0,
            MajorDefectsCount: 0,
            MinorDefectsCount: 0
        );
    }
}

public class StrictProfilePreTripInspectionPolicy : IPreTripInspectionPolicy
{
    public string CompanyName => "Vortex Logistics (Seguridad / Eficiencia / FAST)";
    public int ValidityHours => 12;
    public bool RequiresCtpat17PointsMandatory => true;
    public bool RequiresIso17712SealVerification => true;
    public bool RequiresDualDigitalSignature => true;
    public decimal MinimumBrakeLiningThicknessMm => 8.0m;
    public bool BlockDispatchOnAnyCriticalDefect => true;
    public bool RequiresWorkOrderOnFailedItem => true;

    public PreTripPolicyEvaluationResult EvaluateInspection(PreTripVehicleInspection inspection, IEnumerable<PreTripInspectionItem> items)
    {
        var itemList = items?.ToList() ?? new List<PreTripInspectionItem>();
        int criticalCount = itemList.Count(i => !i.IsApproved && i.Severity == "CRITICA");
        int majorCount = itemList.Count(i => !i.IsApproved && i.Severity == "MAYOR");
        int minorCount = itemList.Count(i => !i.IsApproved && i.Severity == "MENOR");

        bool requiresWo = (criticalCount + majorCount + minorCount) > 0;

        if (RequiresDualDigitalSignature && (string.IsNullOrWhiteSpace(inspection.InspectorDigitalSignature) || string.IsNullOrWhiteSpace(inspection.DriverDigitalSignature)))
        {
            return new PreTripPolicyEvaluationResult(
                IsDispatchAllowed: false,
                OverallStatusLamp: "ROJO_DESPACHO_BLOQUEADO",
                BlockReason: "Bloqueo Seguridad: Doble firma digital (Inspector de Patio y Operador) mandatoria antes de liberar el despacho.",
                RequiresWorkOrder: requiresWo,
                CriticalDefectsCount: criticalCount,
                MajorDefectsCount: majorCount,
                MinorDefectsCount: minorCount
            );
        }

        if (criticalCount > 0 || majorCount > 0)
        {
            return new PreTripPolicyEvaluationResult(
                IsDispatchAllowed: false,
                OverallStatusLamp: "ROJO_DESPACHO_BLOQUEADO",
                BlockReason: $"Cero tolerancia Seguridad / Eficiencia: {criticalCount} falla(s) crítica(s) y {majorCount} falla(s) mayor(es). La unidad no puede salir de patio.",
                RequiresWorkOrder: requiresWo,
                CriticalDefectsCount: criticalCount,
                MajorDefectsCount: majorCount,
                MinorDefectsCount: minorCount
            );
        }

        if (minorCount > 2)
        {
            return new PreTripPolicyEvaluationResult(
                IsDispatchAllowed: false,
                OverallStatusLamp: "AMARILLO_OBSERVACIONES",
                BlockReason: $"Superó límite de tolerancia Seguridad: {minorCount} observaciones menores acumuladas exceden el máximo de 2.",
                RequiresWorkOrder: requiresWo,
                CriticalDefectsCount: criticalCount,
                MajorDefectsCount: majorCount,
                MinorDefectsCount: minorCount
            );
        }

        if (minorCount > 0)
        {
            return new PreTripPolicyEvaluationResult(
                IsDispatchAllowed: true,
                OverallStatusLamp: "AMARILLO_OBSERVACIONES",
                BlockReason: null,
                RequiresWorkOrder: requiresWo,
                CriticalDefectsCount: criticalCount,
                MajorDefectsCount: majorCount,
                MinorDefectsCount: minorCount
            );
        }

        return new PreTripPolicyEvaluationResult(
            IsDispatchAllowed: true,
            OverallStatusLamp: "VERDE_LIBERADO",
            BlockReason: null,
            RequiresWorkOrder: false,
            CriticalDefectsCount: 0,
            MajorDefectsCount: 0,
            MinorDefectsCount: 0
        );
    }
}
