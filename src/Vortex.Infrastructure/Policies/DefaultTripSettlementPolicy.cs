using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTripSettlementPolicy : ITripSettlementPolicy
{
    private const decimal TargetEfficiency = 2.40m;
    private const decimal MaxAccumulatedAdvance = 5000.00m;
    private const decimal ToleranceMarginPercent = 0.05m; 

    public FuelEfficiencyAuditResult AuditFuelEfficiency(decimal totalKm, decimal totalLiters, decimal pricePerLiter)
    {
        var expectedLiters = TargetEfficiency > 0 ? Math.Round(totalKm / TargetEfficiency, 2) : 0m;

        if (totalLiters <= 0m)
        {
            return new FuelEfficiencyAuditResult(
                IsConforming: true,
                ActualEfficiencyKmPerLiter: 0m,
                TargetEfficiencyKmPerLiter: TargetEfficiency,
                EfficiencyVariancePercent: 0m,
                ExpectedLiters: expectedLiters,
                LitersVariance: 0m,
                FuelDeductionAmount: 0m,
                FuelBonusAmount: 0m,
                Status: "PENDIENTE_CARGAS"
            );
        }

        var actualEfficiency = Math.Round(totalKm / totalLiters, 2);
        var variancePercent = TargetEfficiency > 0 ? Math.Round(((actualEfficiency - TargetEfficiency) / TargetEfficiency) * 100m, 2) : 0m;
        var litersVariance = totalLiters - expectedLiters;
        var marginLiters = expectedLiters * (1m + ToleranceMarginPercent);

        if (totalLiters > marginLiters)
        {
            var penalizableLiters = totalLiters - marginLiters;
            var deductionAmount = Math.Round(penalizableLiters * pricePerLiter, 2);

            return new FuelEfficiencyAuditResult(
                IsConforming: false,
                ActualEfficiencyKmPerLiter: actualEfficiency,
                TargetEfficiencyKmPerLiter: TargetEfficiency,
                EfficiencyVariancePercent: variancePercent,
                ExpectedLiters: expectedLiters,
                LitersVariance: litersVariance,
                FuelDeductionAmount: deductionAmount,
                FuelBonusAmount: 0m,
                Status: "SOBRECONSUMO_PENALIZABLE"
            );
        }

        return new FuelEfficiencyAuditResult(
            IsConforming: true,
            ActualEfficiencyKmPerLiter: actualEfficiency,
            TargetEfficiencyKmPerLiter: TargetEfficiency,
            EfficiencyVariancePercent: variancePercent,
            ExpectedLiters: expectedLiters,
            LitersVariance: litersVariance,
            FuelDeductionAmount: 0m,
            FuelBonusAmount: 0m,
            Status: "CONFORME"
        );
    }

    public AdvanceValidationResult ValidateAdvanceRequest(decimal requestedAmount, decimal currentAccumulatedAdvances)
    {
        var total = requestedAmount + currentAccumulatedAdvances;
        if (total > MaxAccumulatedAdvance)
        {
            return new AdvanceValidationResult(
                IsAllowed: false,
                Message: $"El anticipo solicitado excede el límite permitido de ${MaxAccumulatedAdvance:N2} MXN.",
                Issues: new[] { $"El monto acumulado (${total:N2}) supera el tope permitido de ${MaxAccumulatedAdvance:N2} MXN." }
            );
        }

        return new AdvanceValidationResult(
            IsAllowed: true,
            Message: "Anticipo aprobado dentro de política.",
            Issues: Array.Empty<string>()
        );
    }

    public ExpenseComplianceResult ValidateExpensesCompliance(IEnumerable<TripSettlementExpense> expenses)
    {
        var issues = new List<string>();
        decimal compliantAmount = 0m;
        decimal nonCompliantAmount = 0m;

        foreach (var expense in expenses)
        {
            if (string.IsNullOrWhiteSpace(expense.VoucherOrTicketNumber))
            {
                nonCompliantAmount += expense.Amount;
                issues.Add($"El gasto '{expense.ExpenseType}' por ${expense.Amount:N2} no cuenta con número de comprobante o ticket.");
            }
            else
            {
                compliantAmount += expense.Amount;
            }
        }

        return new ExpenseComplianceResult(
            IsFullyCompliant: issues.Count == 0,
            CompliantAmount: compliantAmount,
            NonCompliantAmount: nonCompliantAmount,
            Issues: issues
        );
    }
}
