using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public interface ICustomerPaymentApplicationPolicy
{
    int TenantId { get; }
    string TenantCode { get; }
    string TenantName { get; }
    string TenantRfc { get; }
    string DigestSalt { get; }

    bool ValidateDepositIntegrity(decimal cantidad, decimal comisionBancaria, decimal compensacion, decimal factoraje, decimal totalDeclarado);
    bool CanApplyPayment(decimal saldoDisponibleDeposito, decimal montoTotalAplicar);
    bool AllowCancelWhenStamped { get; }
    bool RequiresStrictSpeiTracking { get; }
    int MaximumDaysToStampRep { get; }
    decimal CentToleranceSat { get; }
    (decimal baseIva16, decimal importeIva16, decimal retencionIva4) CalculateProportionalTaxes(decimal impPagado);
    string ComputeAuditDigest(string entidad, int entidadId, string accion, string payloadJson);
}

public class DefaultCustomerPaymentApplicationPolicy : ICustomerPaymentApplicationPolicy
{
    public int TenantId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string TenantCode { get; set; } = "STD";
    public string TenantName { get; set; } = "Standard Tenant";
    public string TenantRfc { get; set; } = string.Empty;
    public string DigestSalt { get; set; } = "STD_DIGEST";

    public bool AllowCancelWhenStamped { get; set; } = false;
    public bool RequiresStrictSpeiTracking { get; set; } = false;
    public int MaximumDaysToStampRep { get; set; } = 10;
    public decimal CentToleranceSat { get; set; } = 1.00m;
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatRetentionRate { get; set; } = 0.04m;

    public bool ValidateDepositIntegrity(decimal cantidad, decimal comisionBancaria, decimal compensacion, decimal factoraje, decimal totalDeclarado)
    {
        var suma = cantidad + comisionBancaria + compensacion + factoraje;
        return Math.Abs(suma - totalDeclarado) <= CentToleranceSat;
    }

    public bool CanApplyPayment(decimal saldoDisponibleDeposito, decimal montoTotalAplicar)
    {
        if (montoTotalAplicar <= 0) return false;
        return (saldoDisponibleDeposito + CentToleranceSat) >= montoTotalAplicar;
    }

    public (decimal baseIva16, decimal importeIva16, decimal retencionIva4) CalculateProportionalTaxes(decimal impPagado)
    {
        if (impPagado <= 0) return (0m, 0m, 0m);

        var divisor = 1.0m + VatRate - VatRetentionRate;
        var baseIva16 = Math.Round(impPagado / divisor, 2, MidpointRounding.AwayFromZero);
        var importeIva16 = Math.Round(baseIva16 * VatRate, 2, MidpointRounding.AwayFromZero);
        var retencionIva4 = Math.Round(baseIva16 * VatRetentionRate, 2, MidpointRounding.AwayFromZero);

        var calculado = baseIva16 + importeIva16 - retencionIva4;
        var diff = impPagado - calculado;
        if (Math.Abs(diff) > 0 && Math.Abs(diff) <= 0.05m)
        {
            baseIva16 += diff;
        }

        return (baseIva16, importeIva16, retencionIva4);
    }

    public string ComputeAuditDigest(string entidad, int entidadId, string accion, string payloadJson)
    {
        var raw = $"{TenantCode}:{entidad}:{entidadId}:{accion}:{payloadJson}:{DigestSalt}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class StrictProfileCustomerPaymentApplicationPolicy : ICustomerPaymentApplicationPolicy
{
    public int TenantId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string TenantCode { get; set; } = "SPEC";
    public string TenantName { get; set; } = "Specialized Tenant";
    public string TenantRfc { get; set; } = string.Empty;
    public string DigestSalt { get; set; } = "SPEC_DIGEST";

    public bool AllowCancelWhenStamped { get; set; } = false;
    public bool RequiresStrictSpeiTracking { get; set; } = true;
    public int MaximumDaysToStampRep { get; set; } = 3;
    public decimal CentToleranceSat { get; set; } = 0.05m;
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatRetentionRate { get; set; } = 0.04m;

    public bool ValidateDepositIntegrity(decimal cantidad, decimal comisionBancaria, decimal compensacion, decimal factoraje, decimal totalDeclarado)
    {
        var suma = cantidad + comisionBancaria + compensacion + factoraje;
        return Math.Abs(suma - totalDeclarado) <= CentToleranceSat;
    }

    public bool CanApplyPayment(decimal saldoDisponibleDeposito, decimal montoTotalAplicar)
    {
        if (montoTotalAplicar <= 0) return false;
        return saldoDisponibleDeposito >= montoTotalAplicar;
    }

    public (decimal baseIva16, decimal importeIva16, decimal retencionIva4) CalculateProportionalTaxes(decimal impPagado)
    {
        if (impPagado <= 0) return (0m, 0m, 0m);

        var divisor = 1.0m + VatRate - VatRetentionRate;
        var baseIva16 = Math.Round(impPagado / divisor, 2, MidpointRounding.AwayFromZero);
        var importeIva16 = Math.Round(baseIva16 * VatRate, 2, MidpointRounding.AwayFromZero);
        var retencionIva4 = Math.Round(baseIva16 * VatRetentionRate, 2, MidpointRounding.AwayFromZero);

        var netTotal = baseIva16 + importeIva16 - retencionIva4;
        var diff = impPagado - netTotal;
        if (Math.Abs(diff) > 0 && Math.Abs(diff) <= CentToleranceSat)
        {
            baseIva16 += diff;
        }

        return (baseIva16, importeIva16, retencionIva4);
    }

    public string ComputeAuditDigest(string entidad, int entidadId, string accion, string payloadJson)
    {
        var raw = $"{TenantCode}:{entidad}:{entidadId}:{accion}:{payloadJson}:{DigestSalt}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
