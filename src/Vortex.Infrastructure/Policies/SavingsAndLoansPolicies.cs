using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultSavingsAndLoansPolicy : ISavingsAndLoansPolicy
{
    public bool ValidateLoanApplication(
        decimal requestedAmount,
        decimal currentSavingsBalance,
        int installments,
        out decimal calculatedInterestRate,
        out string error)
    {
        error = string.Empty;
        calculatedInterestRate = 18.0m; 

        if (requestedAmount <= 0)
        {
            error = "El monto del préstamo debe ser mayor a cero.";
            return false;
        }

        if (installments < 2 || installments > 24)
        {
            error = "El plazo debe estar comprendido entre 2 y 24 quincenas (1 año máximo).";
            return false;
        }

        decimal maxBorrowable = Math.Max(currentSavingsBalance * 2.0m, 5000.0m);
        if (requestedAmount > maxBorrowable)
        {
            error = $"El monto solicitado (${requestedAmount:N2}) excede el límite autorizado del 200% del fondo acumulado (${maxBorrowable:N2}).";
            return false;
        }

        return true;
    }

    public bool ValidateEconomicSupport(
        string supportType,
        decimal amount,
        bool isNonRefundable,
        out string error)
    {
        error = string.Empty;

        if (amount <= 0)
        {
            error = "El importe del apoyo económico debe ser mayor a cero.";
            return false;
        }

        var normalizedType = (supportType ?? "").Trim().ToUpperInvariant();

        switch (normalizedType)
        {
            case "DEFUNCION":
                if (isNonRefundable && amount > 15000.0m)
                {
                    error = "El apoyo no recuperable por defunción no puede exceder $15,000.00 MXN en política estándar.";
                    return false;
                }
                break;

            case "GASTOS_MEDICOS":
                if (isNonRefundable && amount > 10000.0m)
                {
                    error = "El subsidio a fondo perdido por gastos médicos no puede superar $10,000.00 MXN.";
                    return false;
                }
                if (!isNonRefundable && amount > 25000.0m)
                {
                    error = "El apoyo reembolsable por gastos médicos no puede exceder $25,000.00 MXN.";
                    return false;
                }
                break;

            case "CONTINGENCIA":
            case "FONDO_MUTUALISTA":
                if (amount > 20000.0m)
                {
                    error = "El auxilio por contingencia económica o fondo mutualista no puede superar $20,000.00 MXN.";
                    return false;
                }
                break;

            default:
                error = $"Tipo de apoyo desconocido o no regulado: '{supportType}'.";
                return false;
        }

        return true;
    }

    public bool ValidateBiweeklyContribution(
        decimal biweeklyAmount,
        decimal workerSalary,
        out string error)
    {
        error = string.Empty;

        if (biweeklyAmount <= 0)
        {
            error = "La aportación quincenal debe ser mayor a cero.";
            return false;
        }

        if (workerSalary > 0)
        {
            decimal maxContribution = workerSalary * 0.20m; 
            if (biweeklyAmount > maxContribution)
            {
                error = $"La aportación quincenal (${biweeklyAmount:N2}) supera el 20% permitido del salario (${maxContribution:N2}).";
                return false;
            }
        }

        return true;
    }
}

public class StrictProfileSavingsAndLoansPolicy : ISavingsAndLoansPolicy
{
    public bool ValidateLoanApplication(
        decimal requestedAmount,
        decimal currentSavingsBalance,
        int installments,
        out decimal calculatedInterestRate,
        out string error)
    {
        error = string.Empty;
        calculatedInterestRate = 12.0m; 

        if (requestedAmount <= 0)
        {
            error = "El monto del préstamo debe ser mayor a cero.";
            return false;
        }

        if (installments < 2 || installments > 48)
        {
            error = "El plazo corporativo debe estar comprendido entre 2 y 48 quincenas (hasta 2 años).";
            return false;
        }

        decimal maxBorrowable = Math.Max(currentSavingsBalance * 3.0m, 10000.0m);
        if (requestedAmount > maxBorrowable)
        {
            error = $"El monto solicitado (${requestedAmount:N2}) excede el límite preferencial corporativo del 300% (${maxBorrowable:N2}).";
            return false;
        }

        return true;
    }

    public bool ValidateEconomicSupport(
        string supportType,
        decimal amount,
        bool isNonRefundable,
        out string error)
    {
        error = string.Empty;

        if (amount <= 0)
        {
            error = "El importe del auxilio solidario debe ser mayor a cero.";
            return false;
        }

        var normalizedType = (supportType ?? "").Trim().ToUpperInvariant();

        switch (normalizedType)
        {
            case "DEFUNCION":
                if (isNonRefundable && amount > 30000.0m)
                {
                    error = "El fondo solidario por defunción no puede exceder $30,000.00 MXN en política corporativa.";
                    return false;
                }
                break;

            case "GASTOS_MEDICOS":
                if (amount > 50000.0m)
                {
                    error = "El apoyo para contingencias médicas no puede exceder $50,000.00 MXN.";
                    return false;
                }
                break;

            case "CONTINGENCIA":
                if (amount > 35000.0m)
                {
                    error = "El fondo de contingencia no puede superar $35,000.00 MXN.";
                    return false;
                }
                break;

            case "FONDO_MUTUALISTA":
                if (amount > 40000.0m)
                {
                    error = "El fondo mutualista especializado no puede superar $40,000.00 MXN.";
                    return false;
                }
                break;

            default:
                error = $"Tipo de apoyo corporativo no contemplado: '{supportType}'.";
                return false;
        }

        return true;
    }

    public bool ValidateBiweeklyContribution(
        decimal biweeklyAmount,
        decimal workerSalary,
        out string error)
    {
        error = string.Empty;

        if (biweeklyAmount <= 0)
        {
            error = "La aportación quincenal debe ser mayor a cero.";
            return false;
        }

        if (workerSalary > 0)
        {
            decimal maxContribution = workerSalary * 0.30m; 
            if (biweeklyAmount > maxContribution)
            {
                error = $"La aportación quincenal (${biweeklyAmount:N2}) supera el 30% corporativo del salario (${maxContribution:N2}).";
                return false;
            }
        }

        return true;
    }
}
