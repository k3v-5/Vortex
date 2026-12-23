using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultBankReconciliationPolicy : IBankReconciliationAndCashFlowPolicy
{
    public string PolicyName => "DefaultBankReconciliationPolicy (Comercial Estándar SICT)";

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

        var hasMatchingRef = (!string.IsNullOrWhiteSpace(statementReference) && !string.IsNullOrWhiteSpace(bookReference) &&
                             (statementReference.Contains(bookReference, StringComparison.OrdinalIgnoreCase) ||
                              bookReference.Contains(statementReference, StringComparison.OrdinalIgnoreCase))) ||
                             (!string.IsNullOrWhiteSpace(speiTrackingKey) && !string.IsNullOrWhiteSpace(bookReference) &&
                              bookReference.Contains(speiTrackingKey, StringComparison.OrdinalIgnoreCase));

        if (hasMatchingRef && Math.Abs(variance) <= 0.05m && dateDiffDays <= 5)
        {
            return new ReconciliationMatchEvaluationResult(
                IsMatch: true,
                MatchType: "AUTOMATICO_EXACTO_REFERENCIA",
                VarianceAmount: variance,
                ConfidenceScore: 1.0,
                Reason: "Coincidencia perfecta en referencia bancaria/SPEI e importe contable."
            );
        }

        if (Math.Abs(variance) <= 0.05m && dateDiffDays <= 3)
        {
            return new ReconciliationMatchEvaluationResult(
                IsMatch: true,
                MatchType: "AUTOMATICO_MONTO_VENTANA_DIAS",
                VarianceAmount: variance,
                ConfidenceScore: 0.85,
                Reason: $"Coincidencia de monto dentro de la ventana de {dateDiffDays} día(s). Varianza de centavos: ${variance:N2} MXN."
            );
        }

        return new ReconciliationMatchEvaluationResult(
            IsMatch: false,
            MatchType: "SIN_COINCIDENCIA",
            VarianceAmount: variance,
            ConfidenceScore: 0.0,
            Reason: "Importe o fecha fuera del rango de tolerancia permitido para conciliación automática."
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
                AllowedVarianceLimit: 100.0m,
                Status: "RECHAZADO_PARTIDAS_PENDIENTES",
                Message: $"El expediente aún contiene {pendingItemsCount} partida(s) bancarias pendientes de conciliar o aclarar."
            );
        }

        var absDiff = Math.Abs(differenceAmount);

        if (absDiff == 0m)
        {
            return new ReconciliationCloseEvaluationResult(
                CanClose: true,
                NeedsAdjustmentEntry: false,
                AllowedVarianceLimit: 100.0m,
                Status: "APROBADO_CIERRE",
                Message: "Conciliación bancaria balanceada al 100% (Diferencia $0.00 MXN)."
            );
        }

        if (absDiff <= 100.0m)
        {
            return new ReconciliationCloseEvaluationResult(
                CanClose: true,
                NeedsAdjustmentEntry: true,
                AllowedVarianceLimit: 100.0m,
                Status: "APROBADO_CIERRE",
                Message: $"Conciliación autorizada con póliza de ajuste bancario por ${absDiff:N2} MXN (dentro del límite de $100.00 MXN)."
            );
        }

        return new ReconciliationCloseEvaluationResult(
            CanClose: false,
            NeedsAdjustmentEntry: false,
            AllowedVarianceLimit: 100.0m,
            Status: "RECHAZADO_DIFERENCIA_EXCESIVA",
            Message: $"La diferencia no conciliada (${absDiff:N2} MXN) excede el umbral máximo de tolerancia ($100.00 MXN)."
        );
    }

    public CashFlowLiquidityEvaluationResult EvaluateCashFlowLiquidityStatus(
        decimal currentAvailableBalance,
        decimal projectedInflows,
        decimal projectedOutflows)
    {
        const decimal minReserve = 500_000.0m;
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
                AlertMessage: $"ALERTA CRÍTICA: Flujo de caja proyectado presenta un déficit de ${Math.Abs(projectedNetBalance):N2} MXN. Se requiere frenar pagos no prioritarios."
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
                AlertMessage: $"PRECAUCIÓN: Saldo proyectado (${projectedNetBalance:N2} MXN) es inferior a la reserva operativa mínima requerida de $500,000.00 MXN."
            );
        }

        return new CashFlowLiquidityEvaluationResult(
            IsSufficient: true,
            MinimumRequiredReserve: minReserve,
            ProjectedNetBalance: projectedNetBalance,
            DeficitOrSurplusAmount: difference,
            LiquidityStatus: "OPTIMO",
            AlertMessage: "Flujo de caja óptimo. Saldo proyectado supera holgadamente la reserva mínima operativa."
        );
    }
}
