using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileCustomerCreditPolicy : ICustomerCreditPolicy
{
    public const int StrictOverdueDaysLimit = 7;
    public const decimal StrictCreditUtilizationThreshold = 0.90m; 

    public CreditAvailabilityCheck ValidateCreditAvailability(
        Customer customer,
        decimal requestedOrderAmount,
        IReadOnlyList<Invoice> customerInvoices)
    {
        var reasons = new List<string>();
        var profile = customer.CreditProfile ?? new CustomerCreditProfile(0, customer.Id, 0m);

        if (profile.IsCreditBlocked)
        {
            reasons.Add($"Vortex Logistics Credit Stop Activo: {profile.CreditBlockReason ?? "Bloqueado administrativamente"}.");
            return new CreditAvailabilityCheck(
                IsApproved: false,
                CurrentBalance: profile.CurrentBalance,
                CreditLimit: profile.CreditLimit,
                AvailableCredit: profile.AvailableCredit,
                RequestedAmount: requestedOrderAmount,
                OverdueInvoicesCount: 0,
                OverdueAmount: 0m,
                Decision: "BLOQUEO_MANUAL",
                Message: "Despacho denegado: El cliente se encuentra bajo suspensión manual en Vortex Logistics.",
                BlockingReasons: reasons);
        }

        var now = DateTime.UtcNow;
        var creditDays = profile.CreditDays > 0 ? profile.CreditDays : 30;

        var strictlyOverdue = customerInvoices
            .Where(i => i.Status == "TIMBRADO" && (now - i.IssueDateUtc).TotalDays > (creditDays + StrictOverdueDaysLimit))
            .ToList();

        var overdueAmount = strictlyOverdue.Sum(i => i.Totals?.Total ?? 0m);
        var overdueCount = strictlyOverdue.Count;

        if (strictlyOverdue.Count > 0)
        {
            reasons.Add($"Política Vortex Estricta: Cliente tiene {overdueCount} factura(s) con mora > {StrictOverdueDaysLimit} días por ${overdueAmount:N2} MXN.");
        }

        var maxPermittedExposure = profile.CreditLimit * StrictCreditUtilizationThreshold;
        var projectedExposure = profile.CurrentBalance + requestedOrderAmount;

        if (projectedExposure > maxPermittedExposure)
        {
            reasons.Add($"Política Vortex Estricta: La exposición proyectada (${projectedExposure:N2}) supera el umbral máximo de seguridad del 90% de la línea (${maxPermittedExposure:N2} de ${profile.CreditLimit:N2} MXN).");
        }

        var isApproved = reasons.Count == 0;
        var decision = isApproved ? "APROBADO" : (strictlyOverdue.Count > 0 ? "BLOQUEO_POR_MORA" : "BLOQUEO_POR_LIMITE");
        var message = isApproved
            ? "Crédito aprobado conforme al protocolo corporativo de solvencia y bajo riesgo de Vortex Logistics."
            : $"Despacho suspendido por Política Vortex Logistics: {string.Join(" ", reasons)}";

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
        if (bOver90 > 0 || b61To90 > 0 || (totalBalance > 0 && overdueTotal / totalBalance > 0.25m)) riskLevel = "CRITICO";
        else if (b31To60 > 0 || (totalBalance > 0 && overdueTotal / totalBalance > 0.10m)) riskLevel = "ALTO";
        else if (b1To30 > 0) riskLevel = "MEDIO";

        string recommendation = riskLevel switch
        {
            "CRITICO" => "BLOQUEO INMEDIATO VORTEX: Saldo en mora grave. Turnar a departamento jurídico e interrumpir tráficos activos.",
            "ALTO" => "ALERTA FINANCIERA: Superó umbral de 30 días de mora. No liberar cartas porte sin abono de al menos 50%.",
            "MEDIO" => "SEGUIMIENTO ESTRICTO: Monitorear compromisos de cobro en las próximas 48 horas.",
            _ => "Cliente calificado con grado de inversión AAA. Operación fluida autorizada."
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
            return Result<bool>.Failure($"Sobrepago denegado por Vortex: El abono (${amountToApply:N2}) excede el saldo pendiente (${previousBalance:N2}) de {invoice.Folio}.");
        }

        return Result<bool>.Success(true);
    }
}
