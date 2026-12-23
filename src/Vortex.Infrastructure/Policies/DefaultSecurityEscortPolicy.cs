using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultSecurityEscortPolicy : ISecurityEscortAndRiskPolicy
{
    public const decimal SatelliteEscortThresholdMxn = 1_500_000.0m;
    public const decimal ArmedPatrolThresholdMxn = 3_000_000.0m;
    public const double MaxSafeEngineCutSpeedKmH = 30.0;
    public const decimal MaxOperatorChargeCeilingMxn = 8_000.0m;

    public EscortRequirementResult EvaluateEscortRequirement(
        decimal cargoValueMxn,
        bool isNightTravel,
        string corridorName)
    {
        if (cargoValueMxn >= ArmedPatrolThresholdMxn)
        {
            return new EscortRequirementResult(
                RequiresEscort: true,
                RecommendedEscortType: "PATRULLA_ARMADA_FISICA",
                Reason: $"Carga de alto valor (${cargoValueMxn:N2} MXN) supera umbral SICT de $3,000,000 MXN.",
                SecurityLevel: "STANDARD_SICT");
        }

        if (cargoValueMxn >= SatelliteEscortThresholdMxn)
        {
            return new EscortRequirementResult(
                RequiresEscort: true,
                RecommendedEscortType: "CUSTODIA_SATELITAL_DEDICADA",
                Reason: $"Carga (${cargoValueMxn:N2} MXN) requiere monitoreo satelital dedicado por superar $1,500,000 MXN.",
                SecurityLevel: "STANDARD_SICT");
        }

        return new EscortRequirementResult(
            RequiresEscort: false,
            RecommendedEscortType: "NINGUNA",
            Reason: "Carga dentro de los parámetros de riesgo ordinario sin requerimiento mandatorio de custodia.",
            SecurityLevel: "STANDARD_SICT");
    }

    public EngineCutSafetyResult EvaluateEngineCutSafety(
        double currentSpeedKmH,
        string triggerReason)
    {

        if (triggerReason == "CONFIRMACION_ROBO_C5" || currentSpeedKmH <= 5.0)
        {
            return new EngineCutSafetyResult(
                IsAllowed: true,
                SafetyProtocol: "INMEDIATO_SIN_RESTRICCION",
                Message: "Paro de motor autorizado para ejecución inmediata por velocidad segura o confirmación C5.");
        }

        if (currentSpeedKmH <= MaxSafeEngineCutSpeedKmH)
        {
            return new EngineCutSafetyResult(
                IsAllowed: true,
                SafetyProtocol: "DESACELERACION_CONTROLADA",
                Message: $"Velocidad ({currentSpeedKmH:F1} km/h) apta para desaceleración y bloqueo seguro.");
        }

        return new EngineCutSafetyResult(
            IsAllowed: false,
            SafetyProtocol: "BLOQUEADO_POR_VELOCIDAD",
            Message: $"Riesgo vial: La unidad transita a {currentSpeedKmH:F1} km/h (máximo permitido para paro: {MaxSafeEngineCutSpeedKmH:F1} km/h). Espere reducción de velocidad o use desaceleración gradual.");
    }

    public OperatorLiabilityResult CalculateOperatorLiability(AccidentClaimRecord claim)
    {
        if (!claim.IsCompanyAtFault || claim.Severity == "LEVE")
        {
            return new OperatorLiabilityResult(
                ShouldChargeOperator: false,
                ChargeAmountMxn: 0.0m,
                LegalBasisDescription: "Sin responsabilidad económica del operador: Incidente no imputable o siniestro leve amparado 100% por póliza de seguro.");
        }

        decimal baseCost = claim.InsuranceDeductibleCostMxn > 0 ? claim.InsuranceDeductibleCostMxn : claim.TotalIncidentCostMxn;
        decimal proposedCharge = Math.Min(baseCost * 0.10m, MaxOperatorChargeCeilingMxn);

        return new OperatorLiabilityResult(
            ShouldChargeOperator: proposedCharge > 0,
            ChargeAmountMxn: proposedCharge,
            LegalBasisDescription: $"Responsabilidad parcial: Cargo del 10% de deducible/costo (${proposedCharge:N2} MXN) conforme al convenio laboral vigente.");
    }
}
