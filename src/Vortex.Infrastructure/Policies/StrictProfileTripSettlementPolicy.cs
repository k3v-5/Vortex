using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileTripSettlementPolicy : ITripSettlementPolicy
{
    private const decimal TargetEfficiency = 2.60m;
    private const decimal MaxAccumulatedAdvance = 3000.00m;
    private const decimal StrictTolerancePercent = 0.02m; 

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

        var excellenceEfficiency = TargetEfficiency * (1m + StrictTolerancePercent);
        if (actualEfficiency > excellenceEfficiency)
        {
            var savedLiters = expectedLiters - totalLiters;
            var savedCost = savedLiters * pricePerLiter;
            var bonus = Math.Round(savedCost * 0.50m, 2); 

            return new FuelEfficiencyAuditResult(
                IsConforming: true,
                ActualEfficiencyKmPerLiter: actualEfficiency,
                TargetEfficiencyKmPerLiter: TargetEfficiency,
                EfficiencyVariancePercent: variancePercent,
                ExpectedLiters: expectedLiters,
                LitersVariance: litersVariance,
                FuelDeductionAmount: 0m,
                FuelBonusAmount: bonus,
                Status: "EXCELENCIA_BONIFICABLE"
            );
        }

        var marginLiters = expectedLiters * (1m + StrictTolerancePercent);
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
                Status: "SOBRECONSUMO_ESTRICTO"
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
                Message: $"[Vortex Logistics] El anticipo excede el límite estricto de ${MaxAccumulatedAdvance:N2} MXN.",
                Issues: new[] { $"El monto acumulado (${total:N2}) supera el límite corporativo de ${MaxAccumulatedAdvance:N2} MXN." }
            );
        }

        return new AdvanceValidationResult(
            IsAllowed: true,
            Message: "Anticipo aprobado bajo política estricta Vortex Logistics.",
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
            bool isCompliant = true;
            if (string.IsNullOrWhiteSpace(expense.VoucherOrTicketNumber))
            {
                isCompliant = false;
                issues.Add($"El gasto '{expense.ExpenseType}' por ${expense.Amount:N2} carece de comprobante fiscal.");
            }
            else if (expense.ExpenseType == "CASETA_PEAJE" && string.IsNullOrWhiteSpace(expense.ElectronicTagOrUuid))
            {
                isCompliant = false;
                issues.Add($"La caseta '{expense.VoucherOrTicketNumber}' requiere Tag electrónico IAVE/PASE o UUID fiscal en Vortex Logistics.");
            }

            if (isCompliant)
            {
                compliantAmount += expense.Amount;
            }
            else
            {
                nonCompliantAmount += expense.Amount;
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
