using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CustomerCreditService
{
    private const string CreditControlRuleCode = "VALIDA_IMPORTE_CREDITO_FACTURAS_VENCIDAD";

    public async Task<Result<CustomerCreditControlCheckLegacyDto>> ValidateCustomerCreditControlLegacyAsync(
        ValidateCustomerCreditControlLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new ValidateCustomerCreditControlLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<CustomerCreditControlCheckLegacyDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var customer = await _dbContext.Customers
            .IgnoreQueryFilters()
            .Include(c => c.CreditProfile)
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == request.CompanyId && c.Id == request.CustomerId, ct);

        if (customer is null)
        {
            return Result<CustomerCreditControlCheckLegacyDto>.Failure("Cliente no encontrado en la empresa.");
        }

        var creditProfile = customer.CreditProfile;
        var agreement = request.AgreementId.HasValue
            ? await _dbContext.CustomerCommercialAgreements
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => !a.IsDeleted
                    && a.CompanyId == request.CompanyId
                    && a.CustomerId == request.CustomerId
                    && a.Id == request.AgreementId.Value, ct)
            : null;

        var creditLimit = agreement is not null && agreement.CreditLimitMxn > 0m
            ? agreement.CreditLimitMxn
            : creditProfile?.CreditLimit ?? 0m;
        var currentBalance = creditProfile?.CurrentBalance ?? 0m;
        var projectedOrderAmount = decimal.Round(
            (request.OrderAmountOverride ?? 0m) * request.OrderReplicationCount,
            2,
            MidpointRounding.AwayFromZero);
        var availableCredit = creditLimit - currentBalance;

        var isControlRuleActive = await ResolveCreditControlActiveAsync(request.CompanyId, request.Username, ct);
        if (!isControlRuleActive)
        {
            return Result<CustomerCreditControlCheckLegacyDto>.Success(new CustomerCreditControlCheckLegacyDto(
                IsAllowed: true,
                ResultCode: 0,
                RuleBypassed: true,
                OverdueInvoicesCount: 0,
                OverdueAmount: 0m,
                CreditLimit: creditLimit,
                CurrentBalance: currentBalance,
                ProjectedOrderAmount: projectedOrderAmount,
                AvailableCredit: availableCredit,
                Message: "Validación de parada de crédito omitida por configuración de regla activa."));
        }

        if (creditProfile?.IsCreditBlocked == true)
        {
            return Result<CustomerCreditControlCheckLegacyDto>.Success(new CustomerCreditControlCheckLegacyDto(
                IsAllowed: false,
                ResultCode: -2,
                RuleBypassed: false,
                OverdueInvoicesCount: 0,
                OverdueAmount: 0m,
                CreditLimit: creditLimit,
                CurrentBalance: currentBalance,
                ProjectedOrderAmount: projectedOrderAmount,
                AvailableCredit: availableCredit,
                Message: $"Cliente bloqueado en control de crédito: {creditProfile.CreditBlockReason ?? "Sin motivo especificado"}"));
        }

        var utcNow = DateTime.UtcNow;
        var creditDays = agreement?.BillingCycleDays ?? creditProfile?.CreditDays ?? 30;
        var graceDays = creditProfile?.AllowGraceDays ?? 0;

        var overdueAr = await _dbContext.AccountsReceivableInvoices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => !i.IsDeleted
                && i.CompanyId == request.CompanyId
                && i.CustomerId == request.CustomerId
                && i.OutstandingBalance > 0m
                && i.DueDateUtc.AddDays(graceDays) < utcNow)
            .Select(i => new { i.InvoiceFolio, i.OutstandingBalance })
            .ToListAsync(ct);

        var arFolios = overdueAr.Select(x => x.InvoiceFolio).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var stampedInvoices = await _dbContext.FreightInvoices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(f => !f.IsDeleted
                && f.CompanyId == request.CompanyId
                && f.CustomerId == request.CustomerId
                && f.Status == FreightInvoiceStatus.Stamped)
            .Select(f => new { f.Folio, f.TotalAmount, AnchorDate = f.TimbradoAtUtc ?? f.CreatedAtUtc })
            .ToListAsync(ct);

        var overdueFreight = stampedInvoices
            .Where(f => !arFolios.Contains(f.Folio) && f.AnchorDate.AddDays(creditDays + graceDays) < utcNow)
            .ToList();

        var overdueCount = overdueAr.Count + overdueFreight.Count;
        var overdueAmount = overdueAr.Sum(x => x.OutstandingBalance) + overdueFreight.Sum(x => x.TotalAmount);

        if (overdueCount > 0)
        {
            return Result<CustomerCreditControlCheckLegacyDto>.Success(new CustomerCreditControlCheckLegacyDto(
                IsAllowed: false,
                ResultCode: -3,
                RuleBypassed: false,
                OverdueInvoicesCount: overdueCount,
                OverdueAmount: overdueAmount,
                CreditLimit: creditLimit,
                CurrentBalance: currentBalance,
                ProjectedOrderAmount: projectedOrderAmount,
                AvailableCredit: availableCredit,
                Message: $"Cliente con {overdueCount} factura(s) vencida(s) por {overdueAmount:C2}."));
        }

        if (creditLimit > 0m && (currentBalance + projectedOrderAmount) > creditLimit)
        {
            return Result<CustomerCreditControlCheckLegacyDto>.Success(new CustomerCreditControlCheckLegacyDto(
                IsAllowed: false,
                ResultCode: -4,
                RuleBypassed: false,
                OverdueInvoicesCount: 0,
                OverdueAmount: 0m,
                CreditLimit: creditLimit,
                CurrentBalance: currentBalance,
                ProjectedOrderAmount: projectedOrderAmount,
                AvailableCredit: availableCredit,
                Message: $"El saldo actual más el importe proyectado ({currentBalance + projectedOrderAmount:C2}) rebasa el límite de crédito ({creditLimit:C2})."));
        }

        return Result<CustomerCreditControlCheckLegacyDto>.Success(new CustomerCreditControlCheckLegacyDto(
            IsAllowed: true,
            ResultCode: 1,
            RuleBypassed: false,
            OverdueInvoicesCount: 0,
            OverdueAmount: 0m,
            CreditLimit: creditLimit,
            CurrentBalance: currentBalance,
            ProjectedOrderAmount: projectedOrderAmount,
            AvailableCredit: availableCredit,
            Message: "Control de crédito aprobado."));
    }

    private async Task<bool> ResolveCreditControlActiveAsync(int companyId, string? username, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(username))
        {
            var normalizedUser = username.Trim().ToLowerInvariant();
            var userOverride = await _dbContext.UserValidationOverrideSettings
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(u => !u.IsDeleted
                    && u.CompanyId == companyId
                    && u.Username == normalizedUser
                    && u.RuleCode == CreditControlRuleCode, ct);

            if (userOverride is not null)
            {
                return userOverride.IsEnabled;
            }
        }

        var flag = await _dbContext.CompanyDynamicValidationFlags
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(f => !f.IsDeleted
                && f.CompanyId == companyId
                && (f.RuleCode.ToUpper() == CreditControlRuleCode || f.FlagFieldName.ToUpper() == CreditControlRuleCode), ct);

        if (flag is not null)
        {
            return flag.IsEnabled;
        }

        var rule = await _dbContext.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted
                && r.CompanyId == companyId
                && r.ValidationRuleCode.ToUpper() == CreditControlRuleCode, ct);

        return rule?.IsActiveForCompany ?? true;
    }
}
