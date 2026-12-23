using System;
using System.Collections.Generic;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITripCashAdvanceDisbursementPolicy
{
    decimal MaxAdvancePercentageOverFreight { get; }
    bool RequirePreAdvanceClearance { get; }
    IReadOnlyList<string> AllowedDisbursementMethods { get; }
    bool AllowTeamDriverCustomSplit { get; }
    string SecurityStamp { get; }

    (bool IsValid, string? ErrorMessage) ValidateCashAdvanceRequest(TripCashAdvanceDisbursement advance, decimal estimatedFreight);
    (bool IsValid, string? ErrorMessage) ValidateVendorAdvanceRequest(VendorSubcontractorAdvance advance);
    (decimal PrimaryAmount, decimal SecondaryAmount) CalculateTeamDriverSplit(decimal totalAmount, decimal primaryPct, decimal secondaryPct);
    string GenerateTreasuryLayoutPayload(TreasuryDisbursementBatch batch, IEnumerable<TripCashAdvanceDisbursement> items);
}

public class DefaultTripCashAdvanceDisbursementPolicy : ITripCashAdvanceDisbursementPolicy
{
    public decimal MaxAdvancePercentageOverFreight => 70.0m; 
    public bool RequirePreAdvanceClearance => false; 
    public IReadOnlyList<string> AllowedDisbursementMethods => new[] { "SPEI", "BBVA", "SANTANDER", "BANAMEX", "BANORTE", "CASH", "CARD" };
    public bool AllowTeamDriverCustomSplit => true; 
    public string SecurityStamp => "VTX-CASH-ADVANCE-SHA256";

    public (bool IsValid, string? ErrorMessage) ValidateCashAdvanceRequest(TripCashAdvanceDisbursement advance, decimal estimatedFreight)
    {
        if (advance.Amount <= 0)
            return (false, "El monto del anticipo debe ser mayor a $0.00.");

        if (advance.OperatorId <= 0)
            return (false, "Debe especificarse el operador beneficiario del anticipo.");

        if (advance.AssignmentOrderId <= 0)
            return (false, "El anticipo debe asociarse a una bitácora o viaje de asignación activo.");

        if (estimatedFreight > 0)
        {
            var maxAllowed = estimatedFreight * (MaxAdvancePercentageOverFreight / 100m);
            if (advance.Amount > maxAllowed)
            {
                return (false, $"El anticipo de ${advance.Amount:N2} excede el {MaxAdvancePercentageOverFreight:N0}% del flete estimado (${maxAllowed:N2}).");
            }
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateVendorAdvanceRequest(VendorSubcontractorAdvance advance)
    {
        if (advance.Amount <= 0)
            return (false, "El importe del anticipo al proveedor permisionario debe ser mayor a cero.");

        if (advance.VendorId <= 0)
            return (false, "Debe seleccionarse un transportista permisionario válido.");

        if (string.IsNullOrWhiteSpace(advance.BankAccountNumber) && string.IsNullOrWhiteSpace(advance.Clabe))
            return (false, "Debe registrarse una cuenta o CLABE interbancaria para la transferencia al proveedor.");

        return (true, null);
    }

    public (decimal PrimaryAmount, decimal SecondaryAmount) CalculateTeamDriverSplit(decimal totalAmount, decimal primaryPct, decimal secondaryPct)
    {
        if (totalAmount <= 0) return (0, 0);
        if (primaryPct + secondaryPct == 0) return (totalAmount / 2m, totalAmount / 2m);

        var primary = Math.Round(totalAmount * (primaryPct / 100m), 2);
        var secondary = totalAmount - primary;
        return (primary, secondary);
    }

    public string GenerateTreasuryLayoutPayload(TreasuryDisbursementBatch batch, IEnumerable<TripCashAdvanceDisbursement> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"H|{batch.BatchFolio}|{batch.BankCode}|{batch.OriginAccountNumber}|{batch.GeneratedAtUtc:yyyyMMddHHmmss}|{SecurityStamp}");
        int line = 1;
        foreach (var item in items)
        {
            sb.AppendLine($"D|{line++}|{item.AdvanceNumber}|{item.OperatorName}|{item.RecipientBank}|{item.RecipientAccount}|{item.Amount:F2}|{item.Currency}|{item.TripReference}");
        }
        sb.AppendLine($"T|{batch.ItemCount}|{batch.TotalAmount:F2}");
        return sb.ToString();
    }
}

public class StrictProfileTripCashAdvanceDisbursementPolicy : ITripCashAdvanceDisbursementPolicy
{
    public decimal MaxAdvancePercentageOverFreight => 50.0m; 
    public bool RequirePreAdvanceClearance => true; 
    public IReadOnlyList<string> AllowedDisbursementMethods => new[] { "SPEI", "BBVA", "SANTANDER", "BANAMEX" }; 
    public bool AllowTeamDriverCustomSplit => false; 
    public string SecurityStamp => "VTX-SPEC-CASH-ADVANCE-SHA256";

    public (bool IsValid, string? ErrorMessage) ValidateCashAdvanceRequest(TripCashAdvanceDisbursement advance, decimal estimatedFreight)
    {
        if (advance.Amount <= 0)
            return (false, "Bajo norma Seguridad, el anticipo debe ser un valor positivo comprobable.");

        if (advance.OperatorId <= 0)
            return (false, "El operador beneficiario es obligatorio para la dispersión bancaria certificada.");

        if (advance.AssignmentOrderId <= 0)
            return (false, "Es mandatorio asociar el anticipo a una orden de asignación formal.");

        if (advance.DisbursementMethod.Equals("CASH", StringComparison.OrdinalIgnoreCase))
            return (false, "Política de seguridad Seguridad prohíbe la dispersión de anticipos en efectivo.");

        if (string.IsNullOrWhiteSpace(advance.RecipientAccount))
            return (false, "Se requiere cuenta o CLABE bancaria validada del operador para dispersión electrónica.");

        if (estimatedFreight > 0)
        {
            var maxAllowed = estimatedFreight * (MaxAdvancePercentageOverFreight / 100m);
            if (advance.Amount > maxAllowed)
            {
                return (false, $"Certificación Seguridad restringe el anticipo al {MaxAdvancePercentageOverFreight:N0}% (${maxAllowed:N2}) del flete.");
            }
        }

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateVendorAdvanceRequest(VendorSubcontractorAdvance advance)
    {
        if (advance.Amount <= 0)
            return (false, "El anticipo al permisionario B1 debe ser mayor a cero.");

        if (advance.VendorId <= 0)
            return (false, "El permisionario debe estar certificado y activo en el catálogo.");

        if (string.IsNullOrWhiteSpace(advance.Clabe) || advance.Clabe.Trim().Length != 18)
            return (false, "Es mandatoria una CLABE interbancaria válida de 18 dígitos para dispersión a permisionarios Seguridad.");

        return (true, null);
    }

    public (decimal PrimaryAmount, decimal SecondaryAmount) CalculateTeamDriverSplit(decimal totalAmount, decimal primaryPct, decimal secondaryPct)
    {
        if (totalAmount <= 0) return (0, 0);

        var half = Math.Round(totalAmount / 2m, 2);
        return (half, totalAmount - half);
    }

    public string GenerateTreasuryLayoutPayload(TreasuryDisbursementBatch batch, IEnumerable<TripCashAdvanceDisbursement> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"H|VTXSEC-ISO20022|{batch.BatchFolio}|{batch.BankCode}|{batch.OriginAccountNumber}|{batch.GeneratedAtUtc:yyyyMMddTHHmmssZ}|{SecurityStamp}");
        int line = 1;
        foreach (var item in items)
        {
            sb.AppendLine($"D|{line++}|{item.AdvanceNumber}|{item.OperatorName}|{item.RecipientBank}|{item.RecipientAccount}|{item.Amount:F2}|{item.Currency}|VTXSEC-TRIP-{item.TripReference}");
        }
        sb.AppendLine($"T|{batch.ItemCount}|{batch.TotalAmount:F2}|SECURE-CHECKSUM");
        return sb.ToString();
    }
}
