using System;

namespace Vortex.Domain.Policies;

public interface ICustomerAgreementPolicy
{
    int TenantId { get; }
    string PolicyName { get; }
    decimal MinimumProfitMarginPercent { get; }
    decimal MaxAllowedTariffDeviationPercent { get; }
    bool RequireFuelSurchargeIndex { get; }
    bool RequireHazmatManagerialApproval { get; }
    bool RequirePartnerCtpatCertification { get; }
    decimal MaxPartnerAdvancePercentage { get; }
    bool RequireGpsTrackingForPartnerAdvance { get; }

    (bool IsValid, decimal MarginPercent, string Message) ValidateTariffMargin(decimal revenue, decimal directOperatingCost);
    (bool IsValid, string Message) ValidatePartnerAdvance(decimal subtotal, decimal requestedAdvance, bool hasActiveGps, bool isCtpatCertified);
    string GenerateApprovalSeal(int tenantId, string folio, decimal baseAmount, string authorizerUsername);
}

public class DefaultCustomerAgreementPolicy : ICustomerAgreementPolicy
{
    public int TenantId => 1;
    public string PolicyName => "Política Estándar - Carga General y Operación Nacional";
    public decimal MinimumProfitMarginPercent => 12.00m;
    public decimal MaxAllowedTariffDeviationPercent => 10.00m;
    public bool RequireFuelSurchargeIndex => false;
    public bool RequireHazmatManagerialApproval => false;
    public bool RequirePartnerCtpatCertification => false;
    public decimal MaxPartnerAdvancePercentage => 50.00m;
    public bool RequireGpsTrackingForPartnerAdvance => false;

    public (bool IsValid, decimal MarginPercent, string Message) ValidateTariffMargin(decimal revenue, decimal directOperatingCost)
    {
        if (revenue <= 0)
            return (false, 0m, "La tarifa de flete debe ser mayor a cero.");

        var profit = revenue - directOperatingCost;
        var margin = Math.Round((profit / revenue) * 100m, 2);

        if (margin < MinimumProfitMarginPercent)
        {
            return (false, margin, $"El margen calculado ({margin}%) es inferior al mínimo institucional ({MinimumProfitMarginPercent}%). Requiere ajuste de tarifa.");
        }

        return (true, margin, $"Margen aceptable ({margin}%).");
    }

    public (bool IsValid, string Message) ValidatePartnerAdvance(decimal subtotal, decimal requestedAdvance, bool hasActiveGps, bool isCtpatCertified)
    {
        if (subtotal <= 0)
            return (false, "El subtotal del flete debe ser positivo.");

        var advancePercent = Math.Round((requestedAdvance / subtotal) * 100m, 2);
        if (advancePercent > MaxPartnerAdvancePercentage)
        {
            return (false, $"El anticipo solicitado ({advancePercent}%) excede el límite máximo permitido ({MaxPartnerAdvancePercentage}%).");
        }

        return (true, $"Anticipo validado ({advancePercent}%).");
    }

    public string GenerateApprovalSeal(int tenantId, string folio, decimal baseAmount, string authorizerUsername)
    {
        return $"VTX-AGR-STD-{tenantId}-{folio}-{authorizerUsername}";
    }
}

public class StrictProfileCustomerAgreementPolicy : ICustomerAgreementPolicy
{
    public int TenantId => 2;
    public string PolicyName => "Política Especializada - Cadena Segura y Mercancías de Alto Valor";
    public decimal MinimumProfitMarginPercent => 18.00m;
    public decimal MaxAllowedTariffDeviationPercent => 5.00m;
    public bool RequireFuelSurchargeIndex => true;
    public bool RequireHazmatManagerialApproval => true;
    public bool RequirePartnerCtpatCertification => true;
    public decimal MaxPartnerAdvancePercentage => 30.00m;
    public bool RequireGpsTrackingForPartnerAdvance => true;

    public (bool IsValid, decimal MarginPercent, string Message) ValidateTariffMargin(decimal revenue, decimal directOperatingCost)
    {
        if (revenue <= 0)
            return (false, 0m, "La tarifa de flete debe ser mayor a cero.");

        var profit = revenue - directOperatingCost;
        var margin = Math.Round((profit / revenue) * 100m, 2);

        if (margin < MinimumProfitMarginPercent)
        {
            return (false, margin, $"El margen del {margin}% es inferior al umbral contractual ({MinimumProfitMarginPercent}%).");
        }

        return (true, margin, $"Margen validado ({margin}%).");
    }

    public (bool IsValid, string Message) ValidatePartnerAdvance(decimal subtotal, decimal requestedAdvance, bool hasActiveGps, bool isCtpatCertified)
    {
        if (subtotal <= 0)
            return (false, "El subtotal del flete debe ser positivo.");

        if (!isCtpatCertified)
        {
            return (false, "El aliado transportista no cuenta con certificación de seguridad vigente.");
        }

        if (!hasActiveGps)
        {
            return (false, "Es mandatorio contar con telemetría GPS activa e integrada para autorizar anticipos.");
        }

        var advancePercent = Math.Round((requestedAdvance / subtotal) * 100m, 2);
        if (advancePercent > MaxPartnerAdvancePercentage)
        {
            return (false, $"El anticipo solicitado ({advancePercent}%) excede el techo restringido ({MaxPartnerAdvancePercentage}%).");
        }

        return (true, $"Anticipo validado ({advancePercent}%).");
    }

    public string GenerateApprovalSeal(int tenantId, string folio, decimal baseAmount, string authorizerUsername)
    {
        return $"VTX-AGR-SPEC-{tenantId}-{folio}-{authorizerUsername}";
    }
}
