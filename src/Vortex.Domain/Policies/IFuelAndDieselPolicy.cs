using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IFuelAndDieselPolicy
{
    bool AllowFullTankVouchers { get; }
    decimal MaxLiterVarianceTolerance { get; }
    decimal MaxOdometerReversalToleranceKm { get; }
    bool RequireMonederoCardValidation { get; }
    decimal MaxTankCapacityLiters { get; }

    bool IsFuelVoucherAllowed(DieselFuelVoucher voucher, decimal previousOdometer, out string validationError);
    bool IsFuelChargeReconciliationAllowed(decimal voucherLiters, decimal chargedLiters, out decimal variance, out bool requiresManagementApproval, out string validationMessage);
}

public class DefaultFuelAndDieselPolicy : IFuelAndDieselPolicy
{

    public bool AllowFullTankVouchers => true;
    public decimal MaxLiterVarianceTolerance => 50.0m; 
    public decimal MaxOdometerReversalToleranceKm => 50.0m;
    public bool RequireMonederoCardValidation => false;
    public decimal MaxTankCapacityLiters => 1200.0m;

    public bool IsFuelVoucherAllowed(DieselFuelVoucher voucher, decimal previousOdometer, out string validationError)
    {
        if (voucher == null)
        {
            validationError = "El vale de combustible no puede ser nulo.";
            return false;
        }

        if (voucher.AuthorizedLiters <= 0 && !voucher.IsFullTankAllowed)
        {
            validationError = "Debe indicar los litros autorizados o marcar tanque lleno.";
            return false;
        }

        if (voucher.AuthorizedLiters > MaxTankCapacityLiters)
        {
            validationError = $"Los litros solicitados ({voucher.AuthorizedLiters} L) exceden la capacidad máxima del tanque ({MaxTankCapacityLiters} L).";
            return false;
        }

        if (previousOdometer > 0 && voucher.Odometer < (previousOdometer - MaxOdometerReversalToleranceKm))
        {
            validationError = $"El odómetro ({voucher.Odometer} km) presenta un retroceso inconsistente contra la última lectura ({previousOdometer} km).";
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public bool IsFuelChargeReconciliationAllowed(decimal voucherLiters, decimal chargedLiters, out decimal variance, out bool requiresManagementApproval, out string validationMessage)
    {
        variance = chargedLiters - voucherLiters;
        if (variance > MaxLiterVarianceTolerance)
        {
            requiresManagementApproval = true;
            validationMessage = $"La carga real ({chargedLiters} L) excede el vale ({voucherLiters} L) por {variance:F2} L, superando la tolerancia de {MaxLiterVarianceTolerance} L. Requiere autorización gerencial.";
            return false;
        }

        requiresManagementApproval = false;
        validationMessage = variance >= 0
            ? $"Variación de +{variance:F2} L dentro de la tolerancia normativa ({MaxLiterVarianceTolerance} L)."
            : $"Carga por debajo del vale en {Math.Abs(variance):F2} L. Conciliación aprobada.";
        return true;
    }
}

public class StrictProfileFuelAndDieselPolicy : IFuelAndDieselPolicy
{

    public bool AllowFullTankVouchers => false; 
    public decimal MaxLiterVarianceTolerance => 0.0m; 
    public decimal MaxOdometerReversalToleranceKm => 0.0m; 
    public bool RequireMonederoCardValidation => true; 
    public decimal MaxTankCapacityLiters => 950.0m;

    public bool IsFuelVoucherAllowed(DieselFuelVoucher voucher, decimal previousOdometer, out string validationError)
    {
        if (voucher == null)
        {
            validationError = "El vale de combustible no puede ser nulo.";
            return false;
        }

        if (voucher.IsFullTankAllowed)
        {
            validationError = "Regla NO_PERMITIR_COLOCAR_TANQUE activa: Está estrictamente prohibido emitir vales por tanque lleno sin litraje exacto.";
            return false;
        }

        if (voucher.AuthorizedLiters <= 0)
        {
            validationError = "Debe especificar un volumen exacto en litros mayor a cero.";
            return false;
        }

        if (voucher.AuthorizedLiters > MaxTankCapacityLiters)
        {
            validationError = $"El litraje solicitado ({voucher.AuthorizedLiters} L) supera el límite de seguridad de tanque de la flota ({MaxTankCapacityLiters} L).";
            return false;
        }

        if (previousOdometer > 0 && voucher.Odometer <= previousOdometer)
        {
            validationError = $"Regla de odómetro estricto: La lectura ({voucher.Odometer} km) debe ser estrictamente superior al último registro ({previousOdometer} km).";
            return false;
        }

        if (voucher.UnitPrice <= 0)
        {
            validationError = "Regla Costo_Unitario_Diesel_Obligatorio activa: El precio unitario pactado con la estación debe ser mayor a $0.00.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public bool IsFuelChargeReconciliationAllowed(decimal voucherLiters, decimal chargedLiters, out decimal variance, out bool requiresManagementApproval, out string validationMessage)
    {
        variance = chargedLiters - voucherLiters;
        if (variance > 0.0m)
        {
            requiresManagementApproval = true;
            validationMessage = $"Cero tolerancia activa: Se detectó un excedente de {variance:F2} L sobre el vale emitido ({voucherLiters} L). Bloqueo automático para autorización gerencial o cargo a operador.";
            return false;
        }

        requiresManagementApproval = false;
        validationMessage = variance == 0.0m
            ? "Carga idéntica al vale (Diferencia 0.00 L). Conciliación perfecta."
            : $"Consumo menor en {Math.Abs(variance):F2} L. Saldo remanente reintegrado a la empresa.";
        return true;
    }
}
