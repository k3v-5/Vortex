using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileBankReconciliationPolicy : IBankReconciliationAndCashFlowPolicy
{
    public string PolicyName => "StrictProfileBankReconciliationPolicy (Seguridad / Nivel Operativo Auditoría Estricta)";

    public ReconciliationMatchEvaluationResult EvaluateMovementMatch(
        decimal statementAmount,
        decimal bookAmount,
        DateTime statementValueDate,
        DateTime bookDate,
        string statementReference,
        string bookReference,
        string speiTrackingKey)
    {
        var variance = Math.Round(statementAmount - bookAmount, 2);
        var dateDiffDays = Math.Abs((statementValueDate.Date - bookDate.Date).TotalDays);

        if (variance != 0.0m)
        {
            return new ReconciliationMatchEvaluationResult(
                IsMatch: false,
                MatchType: "SIN_COINCIDENCIA",
                VarianceAmount: variance,
                ConfidenceScore: 0.0,
                Reason: $"Seguridad Nivel 4: Discrepancia de monto (${variance:N2} MXN). Se prohíbe auto-conciliación con varianza."
            );
        }

        if (dateDiffDays > 1)
        {
            return new ReconciliationMatchEvaluationResult(
                IsMatch: false,
                MatchType: "SIN_COINCIDENCIA",
                VarianceAmount: variance,
                ConfidenceScore: 0.0,
                Reason: $"Seguridad Nivel 4: Desfase de fechas ({dateDiffDays} días) excede la ventana máxima autorizada de 1 día."
            );
        }

        var hasMatchingRef = (!string.IsNullOrWhiteSpace(statementReference) && !string.IsNullOrWhiteSpace(bookReference) &&
                             (statementReference.Contains(bookReference, StringComparison.OrdinalIgnoreCase) ||
                              bookReference.Contains(statementReference, StringComparison.OrdinalIgnoreCase))) ||
                             (!string.IsNullOrWhiteSpace(speiTrackingKey) && !string.IsNullOrWhiteSpace(bookReference) &&
                              bookReference.Contains(speiTrackingKey, StringComparison.OrdinalIgnoreCase));

        if (hasMatchingRef)
        {
            return new ReconciliationMatchEvaluationResult(
                IsMatch: true,
                MatchType: "AUTOMATICO_EXACTO_REFERENCIA",
                VarianceAmount: 0.0m,
                ConfidenceScore: 1.0,
                Reason: "Coincidencia auditada 100% conforme: Clave de rastreo SPEI/referencia e importe exactos."
            );
        }

        return new ReconciliationMatchEvaluationResult(
            IsMatch: true,
            MatchType: "AUTOMATICO_MONTO_VENTANA_DIAS",
            VarianceAmount: 0.0m,
            ConfidenceScore: 0.90,
            Reason: "Importe exacto al centavo con fecha coincidente (±1 día). Requiere validación de soporte documental."
        );
    }

    public ReconciliationCloseEvaluationResult EvaluateReconciliationCloseReadiness(
        decimal differenceAmount,
        int pendingItemsCount)
    {
        if (pendingItemsCount > 0)
        {
            return new ReconciliationCloseEvaluationResult(
                CanClose: false,
                NeedsAdjustmentEntry: false,
                AllowedVarianceLimit: 0.0m,
                Status: "RECHAZADO_PARTIDAS_PENDIENTES",
                Message: $"Auditoría Seguridad: Se prohíbe el cierre de conciliación con {pendingItemsCount} partida(s) pendientes de resolución."
            );
        }

        if (differenceAmount != 0.0m)
        {
            return new ReconciliationCloseEvaluationResult(
                CanClose: false,
                NeedsAdjustmentEntry: false,
                AllowedVarianceLimit: 0.0m,
                Status: "RECHAZADO_DIFERENCIA_EXCESIVA",
                Message: $"Auditoría Seguridad: Tolerancia 0% violada. Existe una diferencia de ${differenceAmount:N2} MXN entre banco y libros."
            );
        }

        return new ReconciliationCloseEvaluationResult(
            CanClose: true,
            NeedsAdjustmentEntry: false,
            AllowedVarianceLimit: 0.0m,
            Status: "APROBADO_CIERRE",
            Message: "Conciliación auditada y balanceada con 0.00 MXN de diferencia. Certificación de control interno aprobada."
        );
    }

    public CashFlowLiquidityEvaluationResult EvaluateCashFlowLiquidityStatus(
        decimal currentAvailableBalance,
        decimal projectedInflows,
        decimal projectedOutflows)
    {
        const decimal minReserve = 1_500_000.0m; 
        var projectedNetBalance = currentAvailableBalance + projectedInflows - projectedOutflows;
        var difference = projectedNetBalance - minReserve;

        if (projectedNetBalance < 0)
        {
            return new CashFlowLiquidityEvaluationResult(
                IsSufficient: false,
                MinimumRequiredReserve: minReserve,
                ProjectedNetBalance: projectedNetBalance,
                DeficitOrSurplusAmount: difference,
                LiquidityStatus: "DEFICIT_CRITICO",
                AlertMessage: $"BLOQUEO DE TESORERÍA: Déficit proyectado de ${Math.Abs(projectedNetBalance):N2} MXN. Suspensión inmediata de dispersiones no críticas."
            );
        }

        if (projectedNetBalance < minReserve)
        {
            return new CashFlowLiquidityEvaluationResult(
                IsSufficient: false,
                MinimumRequiredReserve: minReserve,
                ProjectedNetBalance: projectedNetBalance,
                DeficitOrSurplusAmount: difference,
                LiquidityStatus: "ALERTA_RESERVA_MINIMA",
                AlertMessage: $"ALERTA Seguridad: Saldo neto proyectado (${projectedNetBalance:N2} MXN) cae por debajo de la reserva estratégica obligatoria de $1,500,000.00 MXN."
            );
        }

        return new CashFlowLiquidityEvaluationResult(
            IsSufficient: true,
            MinimumRequiredReserve: minReserve,
            ProjectedNetBalance: projectedNetBalance,
            DeficitOrSurplusAmount: difference,
            LiquidityStatus: "OPTIMO",
            AlertMessage: "Posición de tesorería robusta. Cumplimiento pleno de solvencia y reserva estratégica."
        );
    }
}
