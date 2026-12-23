using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies
{
        public class DefaultVendorPayableMatchingPolicy : IVendorPayableMatchingPolicy
    {
        public bool RequiresValidSatUuidForMatching(int companyId) => false;

        public decimal GetMaxPriceTolerancePercentage(int companyId) => 3.0m;

        public bool IsDualApprovalRequiredForNetting(int companyId, decimal nettingAmount) => nettingAmount > 100000m;

        public bool AllowExpenseWithoutXml(int companyId, string? conceptCode)
        {
            if (string.IsNullOrWhiteSpace(conceptCode)) return false;
            var code = conceptCode.Trim().ToUpperInvariant();
            return code is "PEAJE_LOCAL" or "ESTACIONAMIENTO" or "GASTO_MENOR" or "MANIOBRA_LOCAL";
        }

        public (bool IsAllowed, string Message) ValidatePaymentApplication(int companyId, decimal invoiceBalance, decimal paymentAmount)
        {
            if (paymentAmount <= 0)
                return (false, "El monto de la aplicación de pago debe ser mayor a cero.");

            if (paymentAmount > invoiceBalance)
                return (false, $"El monto a pagar (${paymentAmount:N2}) excede el saldo insoluto de la factura (${invoiceBalance:N2}).");

            return (true, "Validación de pago exitosa.");
        }

        public (bool IsAllowed, string Message) ValidateNettingOperation(int companyId, decimal cxpBalance, decimal cxcBalance, decimal nettingAmount)
        {
            if (nettingAmount <= 0)
                return (false, "El importe de compensación de neteo debe ser mayor a cero.");

            if (nettingAmount > cxpBalance)
                return (false, $"El importe a netear (${nettingAmount:N2}) excede el saldo pendiente en Cuentas por Pagar (${cxpBalance:N2}).");

            if (nettingAmount > cxcBalance)
                return (false, $"El importe a netear (${nettingAmount:N2}) excede el saldo por cobrar en Cuentas por Cobrar (${cxcBalance:N2}).");

            return (true, "Validación de neteo exitosa.");
        }
    }

        public class StrictProfileVendorPayableMatchingPolicy : IVendorPayableMatchingPolicy
    {
        public bool RequiresValidSatUuidForMatching(int companyId) => true;

        public decimal GetMaxPriceTolerancePercentage(int companyId) => 0.0m;

        public bool IsDualApprovalRequiredForNetting(int companyId, decimal nettingAmount) => nettingAmount > 50000m;

        public bool AllowExpenseWithoutXml(int companyId, string? conceptCode) => false;

        public (bool IsAllowed, string Message) ValidatePaymentApplication(int companyId, decimal invoiceBalance, decimal paymentAmount)
        {
            if (paymentAmount <= 0)
                return (false, "El monto a aplicar debe ser estrictamente positivo.");

            if (paymentAmount > invoiceBalance)
                return (false, $"Auditoría Especializada: El pago (${paymentAmount:N2}) sobrepasa el saldo insoluto de la factura (${invoiceBalance:N2}).");

            return (true, "Pago validado según directivas ejecutivas especializadas.");
        }

        public (bool IsAllowed, string Message) ValidateNettingOperation(int companyId, decimal cxpBalance, decimal cxcBalance, decimal nettingAmount)
        {
            if (nettingAmount <= 0)
                return (false, "El importe de neteo debe ser mayor a cero.");

            if (nettingAmount > cxpBalance)
                return (false, $"Auditoría Especializada: El neteo solicitado (${nettingAmount:N2}) excede el pasivo CXP (${cxpBalance:N2}).");

            if (nettingAmount > cxcBalance)
                return (false, $"Auditoría Especializada: El neteo solicitado (${nettingAmount:N2}) excede el activo CXC (${cxcBalance:N2}).");

            return (true, "Operación de neteo autorizada bajo directiva especializada.");
        }
    }
}
