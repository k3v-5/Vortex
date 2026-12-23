using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileSecurityEscortPolicy : ISecurityEscortAndRiskPolicy
{
    public const decimal DualConvoyThresholdMxn = 1_000_000.0m;
    public const double MaxSafeEngineCutSpeedKmH = 50.0;
    public const decimal MaxOperatorChargeCeilingMxn = 15_000.0m;

    public EscortRequirementResult EvaluateEscortRequirement(
        decimal cargoValueMxn,
        bool isNightTravel,
        string corridorName)
    {
        string corridorUpper = (corridorName ?? string.Empty).ToUpperInvariant();
        bool isHighRiskCorridor = corridorUpper.Contains("ARCO NORTE") ||
                                  corridorUpper.Contains("PUEBLA") ||
                                  corridorUpper.Contains("CELAYA") ||
                                  corridorUpper.Contains("GUANAJUATO") ||
                                  corridorUpper.Contains("VERACRUZ") ||
                                  corridorUpper.Contains("MICHOACAN");

        if (isHighRiskCorridor && cargoValueMxn >= DualConvoyThresholdMxn)
        {
            return new EscortRequirementResult(
                RequiresEscort: true,
                RecommendedEscortType: "CONVOY_DUAL_SATELITAL_ARMADA",
                Reason: $"Corredor de máxima alerta delictiva ('{corridorName}') con valor superior a $1,000,000 MXN exige convoy dual (patrulla armada + satelital dedicada).",
                SecurityLevel: "STRICT_VTXSEC_BASC");
        }

        if (isHighRiskCorridor || isNightTravel)
        {
            string reason = isHighRiskCorridor
                ? $"Tránsito obligatorio por zona de alto riesgo delictivo ('{corridorName}') bajo protocolo Vortex Seguridad."
                : "Horario nocturno (22:00 - 05:00 hrs) exige custodia satelital dedicada en toda la flota Vortex.";

            return new EscortRequirementResult(
                RequiresEscort: true,
                RecommendedEscortType: "CUSTODIA_SATELITAL_DEDICADA",
                Reason: reason,
                SecurityLevel: "STRICT_VTXSEC_BASC");
        }

        if (cargoValueMxn >= 2_000_000.0m)
        {
            return new EscortRequirementResult(
                RequiresEscort: true,
                RecommendedEscortType: "PATRULLA_ARMADA_FISICA",
                Reason: $"Mercancía de alto valor (${cargoValueMxn:N2} MXN) requiere patrulla física armada.",
                SecurityLevel: "STRICT_VTXSEC_BASC");
        }

        return new EscortRequirementResult(
            RequiresEscort: false,
            RecommendedEscortType: "NINGUNA",
            Reason: "Carga diurna en ruta de riesgo moderado validada por Centro de Monitoreo C2.",
            SecurityLevel: "STRICT_VTXSEC_BASC");
    }

    public EngineCutSafetyResult EvaluateEngineCutSafety(
        double currentSpeedKmH,
        string triggerReason)
    {

        bool isHighEmergency = triggerReason == "DETECCION_JAMMER_GPS" ||
                               triggerReason == "SOS_PANICO_OPERADOR" ||
                               triggerReason == "CONFIRMACION_ROBO_C5" ||
                               triggerReason == "DESVIO_RUTA_ALTO_RIESGO";

        if (isHighEmergency)
        {
            return new EngineCutSafetyResult(
                IsAllowed: true,
                SafetyProtocol: "INMEDIATO_SIN_RESTRICCION",
                Message: $"Protocolo de alta emergencia activado ({triggerReason}). Paro de motor ejecutado inmediatamente con alerta al C5.");
        }

        if (currentSpeedKmH <= MaxSafeEngineCutSpeedKmH)
        {
            return new EngineCutSafetyResult(
                IsAllowed: true,
                SafetyProtocol: "DESACELERACION_CONTROLADA",
                Message: $"Velocidad ({currentSpeedKmH:F1} km/h) permite desaceleración gradual y corte de inyección seguro.");
        }

        return new EngineCutSafetyResult(
            IsAllowed: false,
            SafetyProtocol: "BLOQUEADO_POR_VELOCIDAD",
            Message: $"Velocidad elevada ({currentSpeedKmH:F1} km/h) excede el umbral seguro de 50.0 km/h para paro no emergente. Emita advertencia al operador.");
    }

    public OperatorLiabilityResult CalculateOperatorLiability(AccidentClaimRecord claim)
    {
        if (!claim.IsCompanyAtFault)
        {
            return new OperatorLiabilityResult(
                ShouldChargeOperator: false,
                ChargeAmountMxn: 0.0m,
                LegalBasisDescription: "Dictamen de no responsabilidad: El siniestro fue provocado por terceros sin culpa del operador Vortex.");
        }

        decimal percentage = (claim.Severity == "GRAVE" || claim.Severity == "FATAL") ? 0.20m : 0.10m;
        decimal baseCost = claim.InsuranceDeductibleCostMxn > 0 ? claim.InsuranceDeductibleCostMxn : claim.TotalIncidentCostMxn;
        decimal proposedCharge = Math.Min(baseCost * percentage, MaxOperatorChargeCeilingMxn);

        return new OperatorLiabilityResult(
            ShouldChargeOperator: proposedCharge > 0,
            ChargeAmountMxn: proposedCharge,
            LegalBasisDescription: $"Dictamen Seguridad de responsabilidad culposa: Aplicación de penalización del {percentage * 100:F0}% (${proposedCharge:N2} MXN) y auditoría toxicológica.");
    }
}
