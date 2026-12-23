using System;

namespace Vortex.Domain.Policies;

public interface IUniformPolicy
{
    string PolicyName { get; }
    int DefaultIssuanceCycleMonths { get; }
    int AnnualShoeQuota { get; }
    decimal MissingItemDeductionRate { get; }
    bool RequiresAntiCounterfeitPatch { get; }
    string MinimumReflectiveVestClass { get; }
    bool IncludesReeferColdJacketByDefault { get; }
    decimal CalculateMissingItemsPenalty(decimal totalMissingCost);
    bool CanRenewUniform(DateTime? lastIssuanceDate, DateTime requestedDate);
}

public class DefaultUniformPolicy : IUniformPolicy
{
    public string PolicyName => "Política Estándar Vortex Transportes (Ciclo Semestral / 50% Deducción Finiquito)";
    public int DefaultIssuanceCycleMonths => 6;
    public int AnnualShoeQuota => 1;
    public decimal MissingItemDeductionRate => 0.50m;
    public bool RequiresAntiCounterfeitPatch => false;
    public string MinimumReflectiveVestClass => "Clase 2 (Horas de Servicio-SCT)";
    public bool IncludesReeferColdJacketByDefault => false;

    public decimal CalculateMissingItemsPenalty(decimal totalMissingCost)
    {
        if (totalMissingCost <= 0m) return 0m;
        return Math.Round(totalMissingCost * MissingItemDeductionRate, 2);
    }

    public bool CanRenewUniform(DateTime? lastIssuanceDate, DateTime requestedDate)
    {
        if (!lastIssuanceDate.HasValue) return true;
        return requestedDate >= lastIssuanceDate.Value.AddMonths(DefaultIssuanceCycleMonths);
    }
}

public class StrictProfileUniformPolicy : IUniformPolicy
{
    public string PolicyName => "Política Seguridad & Reefer Vortex Logistics (Ciclo Cuatrimestral / 100% Retención Patrimonial / Clase 3)";
    public int DefaultIssuanceCycleMonths => 4;
    public int AnnualShoeQuota => 2;
    public decimal MissingItemDeductionRate => 1.00m;
    public bool RequiresAntiCounterfeitPatch => true;
    public string MinimumReflectiveVestClass => "Clase 3 Alta Visibilidad (Seguridad / Nocturno)";
    public bool IncludesReeferColdJacketByDefault => true;

    public decimal CalculateMissingItemsPenalty(decimal totalMissingCost)
    {
        if (totalMissingCost <= 0m) return 0m;

        return Math.Round(totalMissingCost * MissingItemDeductionRate, 2);
    }

    public bool CanRenewUniform(DateTime? lastIssuanceDate, DateTime requestedDate)
    {
        if (!lastIssuanceDate.HasValue) return true;
        return requestedDate >= lastIssuanceDate.Value.AddMonths(DefaultIssuanceCycleMonths);
    }
}
