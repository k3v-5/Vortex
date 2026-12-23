using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCustomerCreditPolicy : ICustomerCreditPolicy
{
    public const int DefaultToleranceDays = 15;

    public CreditAvailabilityCheck ValidateCreditAvailability(
        Customer customer,
        decimal requestedOrderAmount,
        IReadOnlyList<Invoice> customerInvoices)
    {
        var reasons = new List<string>();
        var profile = customer.CreditProfile ?? new CustomerCreditProfile(0, customer.Id, 0m);

        if (profile.IsCreditBlocked)
        {
            reasons.Add($"Cliente en bloqueo manual: {profile.CreditBlockReason ?? "Sin motivo especificado"}.");
            return new CreditAvailabilityCheck(
                IsApproved: false,
                CurrentBalance: profile.CurrentBalance,
                CreditLimit: profile.CreditLimit,
                AvailableCredit: profile.AvailableCredit,
                RequestedAmount: requestedOrderAmount,
                OverdueInvoicesCount: 0,
                OverdueAmount: 0m,
                Decision: "BLOQUEO_MANUAL",
                Message: "El cliente tiene el crédito bloqueado administrativamente.",
                BlockingReasons: reasons);
        }

        var now = DateTime.UtcNow;
        var creditDays = profile.CreditDays > 0 ? profile.CreditDays : 30;
        var graceDays = profile.AllowGraceDays;

        var overdueInvoices = customerInvoices
            .Where(i => i.Status == "TIMBRADO" && (now - i.IssueDateUtc).TotalDays > (creditDays + graceDays))
            .ToList();

        var overdueCount = overdueInvoices.Count;
        var overdueAmount = overdueInvoices.Sum(i => i.Totals?.Total ?? 0m);

        if (profile.CurrentBalance + requestedOrderAmount > profile.CreditLimit)
        {
            var deficit = (profile.CurrentBalance + requestedOrderAmount) - profile.CreditLimit;
            reasons.Add($"El pedido excede el límite de crédito disponible por ${deficit:N2} MXN.");
        }

        var severelyOverdue = customerInvoices
            .Where(i => i.Status == "TIMBRADO" && (now - i.IssueDateUtc).TotalDays > (creditDays + graceDays + DefaultToleranceDays))
            .ToList();

        if (severelyOverdue.Count > 0)
        {
            reasons.Add($"Cliente cuenta con {severelyOverdue.Count} factura(s) con mora mayor a {DefaultToleranceDays} días por ${severelyOverdue.Sum(s => s.Totals?.Total ?? 0m):N2} MXN.");
        }

        var isApproved = reasons.Count == 0;
        var decision = isApproved ? "APROBADO" : (severelyOverdue.Count > 0 ? "BLOQUEO_POR_MORA" : "BLOQUEO_POR_LIMITE");
        var message = isApproved
            ? "Crédito aprobado bajo política estándar (línea suficiente y cartera al día)."
            : $"Crédito rechazado: {string.Join(" ", reasons)}";

        return new CreditAvailabilityCheck(
            IsApproved: isApproved,
            CurrentBalance: profile.CurrentBalance,
            CreditLimit: profile.CreditLimit,
            AvailableCredit: profile.AvailableCredit,
            RequestedAmount: requestedOrderAmount,
            OverdueInvoicesCount: overdueCount,
            OverdueAmount: overdueAmount,
            Decision: decision,
            Message: message,
            BlockingReasons: reasons);
    }

    public CustomerAgingReport CalculateAgingReport(
        Customer customer,
        IReadOnlyList<Invoice> customerInvoices,
        DateTime asOfDateUtc)
    {
        var profile = customer.CreditProfile ?? new CustomerCreditProfile(0, customer.Id, 0m);
        var creditDays = profile.CreditDays > 0 ? profile.CreditDays : 30;

        decimal current = 0m;
        decimal b1To30 = 0m;
        decimal b31To60 = 0m;
        decimal b61To90 = 0m;
        decimal bOver90 = 0m;
        int overdueCount = 0;

        var activeInvoices = customerInvoices
            .Where(i => i.Status == "TIMBRADO" && !i.IsDeleted)
            .ToList();

        foreach (var inv in activeInvoices)
        {
            var total = inv.Totals?.Total ?? 0m;
            var daysElapsed = (int)(asOfDateUtc - inv.IssueDateUtc).TotalDays;
            var daysOverdue = daysElapsed - creditDays;

            if (daysOverdue <= 0)
            {
                current += total;
            }
            else
            {
                overdueCount++;
                if (daysOverdue <= 30) b1To30 += total;
                else if (daysOverdue <= 60) b31To60 += total;
                else if (daysOverdue <= 90) b61To90 += total;
                else bOver90 += total;
            }
        }

        var totalBalance = current + b1To30 + b31To60 + b61To90 + bOver90;
        var overdueTotal = b1To30 + b31To60 + b61To90 + bOver90;

        string riskLevel = "BAJO";
        if (bOver90 > 0 || (totalBalance > 0 && overdueTotal / totalBalance > 0.50m)) riskLevel = "CRITICO";
        else if (b61To90 > 0 || (totalBalance > 0 && overdueTotal / totalBalance > 0.30m)) riskLevel = "ALTO";
        else if (b1To30 > 0 || b31To60 > 0) riskLevel = "MEDIO";

        string recommendation = riskLevel switch
        {
            "CRITICO" => "Suspender crédito de inmediato y gestionar cobranza jurídica.",
            "ALTO" => "Retener nuevos despachos hasta regularización de saldo vencido.",
            "MEDIO" => "Emitir recordatorio de cobro y dar seguimiento a promesa de pago.",
            _ => "Cartera al corriente. Proceder con operaciones normales."
        };

        return new CustomerAgingReport(
            CustomerId: customer.Id,
            CustomerCode: customer.CustomerCode,
            CustomerName: customer.LegalName,
            Rfc: customer.TaxProfile?.Rfc ?? "XAXX010101000",
            TotalBalance: totalBalance,
            CurrentAmount: current,
            Amount1To30: b1To30,
            Amount31To60: b31To60,
            Amount61To90: b61To90,
            AmountOver90: bOver90,
            TotalInvoicesCount: activeInvoices.Count,
            OverdueInvoicesCount: overdueCount,
            RiskLevel: riskLevel,
            PolicyRecommendation: recommendation);
    }

    public Result<bool> ValidatePaymentApplication(
        Customer customer,
        Invoice invoice,
        decimal amountToApply,
        decimal previousBalance)
    {
        if (amountToApply <= 0)
        {
            return Result<bool>.Failure("El importe a aplicar debe ser mayor a cero.");
        }

        if (amountToApply > previousBalance + 0.01m)
        {
            return Result<bool>.Failure($"El importe a aplicar (${amountToApply:N2}) no puede exceder el saldo insoluto (${previousBalance:N2}) de la factura {invoice.Folio}.");
        }

        return Result<bool>.Success(true);
    }
}
