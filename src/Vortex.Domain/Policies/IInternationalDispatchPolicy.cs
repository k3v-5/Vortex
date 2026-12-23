using System;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IInternationalDispatchPolicy
{
    int CompanyId { get; }
    int MaxBridgeWaitMinutesBeforeDemurrage { get; }
    int WarningBridgeWaitMinutes { get; }
    bool RequiresMandatoryFastCard { get; }
    bool RequiresStrictSecuritySealInspection { get; }
    bool RequiresReeferColdChainVerification { get; }
    decimal DryRunChargePercentage { get; }
    decimal DefaultVatPercentage { get; }
    decimal DefaultVatRetentionPercentage { get; }

    Result<bool> ValidateCrossingDispatch(TransferCustomsCrossing crossing);
    Result<bool> ValidateManeuverVoucher(CustomsManeuverVoucher voucher);
    Result<bool> ValidateVoucherReconciliation(CustomsManeuverVoucher voucher, decimal invoiceAmount);
}

public class DefaultInternationalDispatchPolicy : IInternationalDispatchPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public int MaxBridgeWaitMinutesBeforeDemurrage => 180;
    public int WarningBridgeWaitMinutes => 120;
    public bool RequiresMandatoryFastCard => false;
    public bool RequiresStrictSecuritySealInspection => false;
    public bool RequiresReeferColdChainVerification => false;
    public decimal DryRunChargePercentage => 50.0m;
    public decimal DefaultVatPercentage => 16.0m;
    public decimal DefaultVatRetentionPercentage => 4.0m;

    public Result<bool> ValidateCrossingDispatch(TransferCustomsCrossing crossing)
    {
        if (crossing == null)
            return Result<bool>.Failure("El cruce transfer no puede ser nulo.");

        if (string.IsNullOrWhiteSpace(crossing.TractorUnitCode) && !crossing.TractorUnitId.HasValue)
            return Result<bool>.Failure("Debe especificarse el tractocamión asignado al movimiento transfer.");

        if (string.IsNullOrWhiteSpace(crossing.CustomsBridgeName))
            return Result<bool>.Failure("Debe especificarse el puente o cruce aduanal.");

        if (crossing.CrossingType == TransferCrossingType.ExportacionMexUsa || crossing.CrossingType == TransferCrossingType.ImportacionUsaMex)
        {
            if (string.IsNullOrWhiteSpace(crossing.DodaQrBarcode) && string.IsNullOrWhiteSpace(crossing.MexicanCustomsPedimentoNumber))
            {
                return Result<bool>.Failure("Para exportación o importación es obligatorio contar con DODA o Pedimento Aduanal SAT.");
            }
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateManeuverVoucher(CustomsManeuverVoucher voucher)
    {
        if (voucher == null)
            return Result<bool>.Failure("El vale de maniobra no puede ser nulo.");

        if (voucher.Subtotal <= 0)
            return Result<bool>.Failure("El importe del vale de maniobra debe ser mayor a cero.");

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateVoucherReconciliation(CustomsManeuverVoucher voucher, decimal invoiceAmount)
    {
        if (voucher == null)
            return Result<bool>.Failure("El vale de maniobra no puede ser nulo.");

        if (invoiceAmount <= 0)
            return Result<bool>.Failure("El importe de la factura debe ser mayor a cero.");

        var diff = Math.Abs(invoiceAmount - voucher.TotalAmount);
        if (diff > 1.0m) 
        {
            return Result<bool>.Failure($"Existe discrepancia de ${diff:N2} entre la factura (${invoiceAmount:N2}) y el vale (${voucher.TotalAmount:N2}).");
        }

        return Result<bool>.Success(true);
    }
}

public class StrictProfileInternationalDispatchPolicy : IInternationalDispatchPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public int MaxBridgeWaitMinutesBeforeDemurrage => 120;
    public int WarningBridgeWaitMinutes => 90;
    public bool RequiresMandatoryFastCard => true;
    public bool RequiresStrictSecuritySealInspection => true;
    public bool RequiresReeferColdChainVerification => true;
    public decimal DryRunChargePercentage => 100.0m;
    public decimal DefaultVatPercentage => 16.0m;
    public decimal DefaultVatRetentionPercentage => 4.0m;

    public Result<bool> ValidateCrossingDispatch(TransferCustomsCrossing crossing)
    {
        if (crossing == null)
            return Result<bool>.Failure("El cruce transfer no puede ser nulo.");

        if (string.IsNullOrWhiteSpace(crossing.TractorUnitCode) && !crossing.TractorUnitId.HasValue)
            return Result<bool>.Failure("Debe especificarse el tractocamión asignado al movimiento transfer.");

        if (string.IsNullOrWhiteSpace(crossing.CustomsBridgeName))
            return Result<bool>.Failure("Debe especificarse el puente aduanal certificado.");

        if (string.IsNullOrWhiteSpace(crossing.DriverGafeteUnico))
            return Result<bool>.Failure("Seguridad Seguridad: El operador transfer debe contar con Gafete Único Armonizado de la ANAM.");

        if (string.IsNullOrWhiteSpace(crossing.DriverFastCardId))
            return Result<bool>.Failure("Seguridad Seguridad / FAST: Es mandatorio el número de credencial FAST / Visa B1 para cruces de Vortex Logistics.");

        if (crossing.CrossingType == TransferCrossingType.ExportacionMexUsa || crossing.CrossingType == TransferCrossingType.ImportacionUsaMex)
        {
            if (string.IsNullOrWhiteSpace(crossing.SecuritySealNumber))
            {
                return Result<bool>.Failure("Seguridad Seguridad: Es mandatorio registrar el número de sello de alta seguridad ISO 17712 (Bolt Seal).");
            }

            if (string.IsNullOrWhiteSpace(crossing.DodaQrBarcode) && string.IsNullOrWhiteSpace(crossing.MexicanCustomsPedimentoNumber))
            {
                return Result<bool>.Failure("Para exportación o importación es obligatorio contar con DODA o Pedimento Aduanal SAT validado.");
            }
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateManeuverVoucher(CustomsManeuverVoucher voucher)
    {
        if (voucher == null)
            return Result<bool>.Failure("El vale de maniobra no puede ser nulo.");

        if (voucher.Subtotal <= 0)
            return Result<bool>.Failure("El importe del vale de maniobra debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(voucher.ProviderName) && !voucher.ProviderId.HasValue)
            return Result<bool>.Failure("Debe especificarse el proveedor de maniobras homologado.");

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateVoucherReconciliation(CustomsManeuverVoucher voucher, decimal invoiceAmount)
    {
        if (voucher == null)
            return Result<bool>.Failure("El vale de maniobra no puede ser nulo.");

        if (invoiceAmount <= 0)
            return Result<bool>.Failure("El importe de la factura debe ser mayor a cero.");

        var diff = Math.Abs(invoiceAmount - voucher.TotalAmount);
        if (diff > 0.10m) 
        {
            return Result<bool>.Failure($"Auditoría Seguridad: Discrepancia no permitida de ${diff:N2} entre factura (${invoiceAmount:N2}) y vale (${voucher.TotalAmount:N2}).");
        }

        return Result<bool>.Success(true);
    }
}
