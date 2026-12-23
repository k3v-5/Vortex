using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IDriverSettlementPolicy
{
    int CompanyId { get; }
    string CompanyName { get; }
    string DefaultSettlementMode { get; } 
    decimal DefaultCommissionFreightPercent { get; }
    decimal DefaultRatePerKmLoaded { get; }
    decimal DefaultRatePerKmEmpty { get; }
    decimal GuaranteedBaseSalaryPerDay { get; }
    decimal TargetFuelEconomyKmPerLiter { get; }
    bool RequiresMandatoryCfdiNominaStamping();

    (decimal BonusOrPenalty, string Resolution) CalculateFuelEconomyBonusOrPenalty(
        decimal actualKmPerLiter,
        decimal totalDistanceKm,
        decimal fuelPricePerLiter);

    (decimal TotalPerceptions, decimal TotalDeductions, decimal NetPayable) CalculateSettlementTotals(
        IEnumerable<DriverSettlementPerception> perceptions,
        IEnumerable<DriverSettlementDeduction> deductions);
}

public class DefaultDriverSettlementPolicy : IDriverSettlementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string CompanyName => "Vortex Transportes";
    public string DefaultSettlementMode => "COMISION_FLETE";
    public decimal DefaultCommissionFreightPercent => 15.0m; 
    public decimal DefaultRatePerKmLoaded => 2.80m; 
    public decimal DefaultRatePerKmEmpty => 1.80m; 
    public decimal GuaranteedBaseSalaryPerDay => 450.0m; 
    public decimal TargetFuelEconomyKmPerLiter => 2.45m; 

    public bool RequiresMandatoryCfdiNominaStamping() => false; 

    public (decimal BonusOrPenalty, string Resolution) CalculateFuelEconomyBonusOrPenalty(
        decimal actualKmPerLiter,
        decimal totalDistanceKm,
        decimal fuelPricePerLiter)
    {
        if (totalDistanceKm <= 0 || actualKmPerLiter <= 0)
            return (0.0m, "SIN_DATOS_DISTANCIA");

        var expectedLiters = totalDistanceKm / TargetFuelEconomyKmPerLiter;
        var actualLiters = totalDistanceKm / actualKmPerLiter;
        var litersSaved = expectedLiters - actualLiters;

        if (litersSaved > 0)
        {
            var bonus = Math.Round(litersSaved * fuelPricePerLiter * 0.30m, 2);
            return (bonus, $"Bono de productividad diésel por {litersSaved:F1} Lts ahorrados (Rendimiento: {actualKmPerLiter:F2} km/L vs meta {TargetFuelEconomyKmPerLiter:F2}).");
        }

        var deficitPercent = Math.Abs(litersSaved) / expectedLiters * 100m;
        if (deficitPercent > 10.0m)
        {
            var penalty = -Math.Round(Math.Abs(litersSaved) * fuelPricePerLiter * 0.50m, 2);
            return (penalty, $"Penalización por bajo rendimiento diésel ({actualKmPerLiter:F2} km/L con {deficitPercent:F1}% de déficit sobre meta).");
        }

        return (0.0m, "RENDIMIENTO_DENTRO_DE_MARGEN_NORMAL");
    }

    public (decimal TotalPerceptions, decimal TotalDeductions, decimal NetPayable) CalculateSettlementTotals(
        IEnumerable<DriverSettlementPerception> perceptions,
        IEnumerable<DriverSettlementDeduction> deductions)
    {
        var totalPerceptions = Math.Round(perceptions.Sum(p => p.TotalAmount), 2);
        var totalDeductions = Math.Round(deductions.Sum(d => d.Amount), 2);
        var netPayable = Math.Round(totalPerceptions - totalDeductions, 2);

        return (totalPerceptions, totalDeductions, netPayable);
    }
}

public class StrictProfileDriverSettlementPolicy : IDriverSettlementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string CompanyName => "Vortex Logistics";
    public string DefaultSettlementMode => "KILOMETRAJE_DESTADO";
    public decimal DefaultCommissionFreightPercent => 16.5m;
    public decimal DefaultRatePerKmLoaded => 3.50m; 
    public decimal DefaultRatePerKmEmpty => 2.50m; 
    public decimal GuaranteedBaseSalaryPerDay => 600.0m;
    public decimal TargetFuelEconomyKmPerLiter => 2.70m; 

    public bool RequiresMandatoryCfdiNominaStamping() => true; 

    public (decimal BonusOrPenalty, string Resolution) CalculateFuelEconomyBonusOrPenalty(
        decimal actualKmPerLiter,
        decimal totalDistanceKm,
        decimal fuelPricePerLiter)
    {
        if (totalDistanceKm <= 0 || actualKmPerLiter <= 0)
            return (0.0m, "SIN_DATOS_DISTANCIA");

        var expectedLiters = totalDistanceKm / TargetFuelEconomyKmPerLiter;
        var actualLiters = totalDistanceKm / actualKmPerLiter;
        var litersSaved = expectedLiters - actualLiters;

        if (litersSaved > 0)
        {
            var bonus = Math.Round(litersSaved * 1.20m, 2);
            return (bonus, $"Bono por ahorro de combustible: {litersSaved:F1} Lts ahorrados (${bonus:F2} acreditados al operador).");
        }

        var deficitPercent = Math.Abs(litersSaved) / expectedLiters * 100m;
        if (deficitPercent > 5.0m)
        {
            var penalty = -Math.Round(Math.Abs(litersSaved) * fuelPricePerLiter, 2);
            return (penalty, $"Penalización por sobreconsumo de combustible de {Math.Abs(litersSaved):F1} Lts.");
        }

        return (0.0m, "RENDIMIENTO_DENTRO_DE_PARAMETRO");
    }

    public (decimal TotalPerceptions, decimal TotalDeductions, decimal NetPayable) CalculateSettlementTotals(
        IEnumerable<DriverSettlementPerception> perceptions,
        IEnumerable<DriverSettlementDeduction> deductions)
    {
        var totalPerceptions = Math.Round(perceptions.Sum(p => p.TotalAmount), 2);
        var totalDeductions = Math.Round(deductions.Sum(d => d.Amount), 2);
        var netPayable = Math.Round(totalPerceptions - totalDeductions, 2);

        return (totalPerceptions, totalDeductions, netPayable);
    }
}
