using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITripAdvancePolicy
{
    decimal MaxSingleAuthorizationThreshold { get; }
    bool AllowCashDisbursement { get; }
    bool AllowNonFiscalExpensesWithoutReceipt { get; }
    decimal MaxNonFiscalDailyFoodLimit { get; }
    decimal MaxFacilidadesAdministrativasPercentage { get; }
    bool RequiresCfdiXmlValidation { get; }

    bool RequiresDualAuthorization(decimal requestedAmount, string currency);
    (bool IsValid, string? ErrorMessage) ValidateAdvanceRequest(TripAdvanceRequest request);
    (bool IsValid, string? ErrorMessage) ValidateExpenseVoucher(TripExpenseVoucherExpense expense);
}

public class DefaultTripAdvancePolicy : ITripAdvancePolicy
{
    public decimal MaxSingleAuthorizationThreshold => 6000.0m; 
    public bool AllowCashDisbursement => true; 
    public bool AllowNonFiscalExpensesWithoutReceipt => true; 
    public decimal MaxNonFiscalDailyFoodLimit => 350.0m; 
    public decimal MaxFacilidadesAdministrativasPercentage => 8.0m; 
    public bool RequiresCfdiXmlValidation => false; 

    public bool RequiresDualAuthorization(decimal requestedAmount, string currency)
    {
        if (currency.Equals("USD", StringComparison.OrdinalIgnoreCase))
            return requestedAmount > 300.0m;

        return requestedAmount > MaxSingleAuthorizationThreshold;
    }

    public (bool IsValid, string? ErrorMessage) ValidateAdvanceRequest(TripAdvanceRequest request)
    {
        if (request.TotalRequestedAmount <= 0)
            return (false, "El monto total solicitado de anticipo debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(request.OperatorName))
            return (false, "Debe especificarse el operador beneficiario del anticipo.");

        if (string.IsNullOrWhiteSpace(request.UnitEconomicNumber))
            return (false, "Debe asignarse el número económico de la unidad de transporte.");

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateExpenseVoucher(TripExpenseVoucherExpense expense)
    {
        if (expense.TotalAmount <= 0)
            return (false, "El importe del gasto comprobado debe ser mayor a cero.");

        if (!expense.IsFiscalCfdi && expense.ExpenseCategory.Equals("ALIMENTOS", StringComparison.OrdinalIgnoreCase))
        {
            if (expense.TotalAmount > MaxNonFiscalDailyFoodLimit)
            {
                return (false, $"El gasto de alimentos sin factura (${expense.TotalAmount:N2}) supera el límite permitido de ${MaxNonFiscalDailyFoodLimit:N2} por día.");
            }
        }

        return (true, null);
    }
}

public class StrictProfileTripAdvancePolicy : ITripAdvancePolicy
{
    public decimal MaxSingleAuthorizationThreshold => 10000.0m;
    public bool AllowCashDisbursement => false; 
    public bool AllowNonFiscalExpensesWithoutReceipt => false; 
    public decimal MaxNonFiscalDailyFoodLimit => 0.0m; 
    public decimal MaxFacilidadesAdministrativasPercentage => 0.0m; 
    public bool RequiresCfdiXmlValidation => true; 

    public bool RequiresDualAuthorization(decimal requestedAmount, string currency)
    {

        if (currency.Equals("USD", StringComparison.OrdinalIgnoreCase))
            return requestedAmount > 500.0m;

        return requestedAmount > MaxSingleAuthorizationThreshold;
    }

    public (bool IsValid, string? ErrorMessage) ValidateAdvanceRequest(TripAdvanceRequest request)
    {
        if (request.TotalRequestedAmount <= 0)
            return (false, "El monto total solicitado de anticipo debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(request.OperatorName))
            return (false, "El operador beneficiario es obligatorio para la dispersión bancaria.");

        if (string.IsNullOrWhiteSpace(request.AssignmentOrderFolio))
            return (false, "Bajo certificación Seguridad, todo anticipo requiere estar estrictamente ligado a un folio de orden de asignación.");

        return (true, null);
    }

    public (bool IsValid, string? ErrorMessage) ValidateExpenseVoucher(TripExpenseVoucherExpense expense)
    {
        if (expense.TotalAmount <= 0)
            return (false, "El importe del comprobante debe ser mayor a cero.");

        if (!expense.IsFiscalCfdi)
        {
            return (false, "La política Seguridad / Eficiencia de Vortex Logistics prohíbe comprobaciones sin CFDI 4.0 fiscal con UUID válido.");
        }

        if (string.IsNullOrWhiteSpace(expense.CfdiUuid) || expense.CfdiUuid.Trim().Length != 36)
        {
            return (false, "Debe registrar un UUID fiscal SAT válido de 36 caracteres para la comprobación del gasto.");
        }

        if (expense.ExpenseCategory.Equals("ALIMENTOS", StringComparison.OrdinalIgnoreCase))
        {
            decimal dailyCap = expense.Currency.Equals("USD", StringComparison.OrdinalIgnoreCase) ? 75.0m : 750.0m;
            if (expense.TotalAmount > dailyCap)
            {
                return (false, $"El comprobante de alimentos excede el tope fiscal deducible diario de LISR Art. 28 Fracción V (${dailyCap:N2} {expense.Currency}).");
            }
        }

        return (true, null);
    }
}
