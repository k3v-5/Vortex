using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedPayrollService
{
    public async Task<Result<IReadOnlyList<PayrollLaborLiabilityProvisionRuleDto>>> GetPayrollProvisionRulesAsync(int companyId)
    {

        var list = await _dbContext.PayrollLaborLiabilityProvisionRules
            .OrderBy(r => r.ProvisionCode)
            .Select(r => new PayrollLaborLiabilityProvisionRuleDto(
                r.Id,
                r.CompanyId,
                r.ProvisionCode,
                r.Name,
                r.Description,
                r.MonthlyAccrualPercentage,
                r.DebitAccountingAccountId,
                r.CreditAccountingAccountId,
                r.AccountingAccountCode,
                r.LiabilityAccountCode,
                r.DepartmentScope,
                r.AutoGenerateMonthlyLedgerPolicy,
                r.Status,
                r.CreatedAtUtc
            ))
            .ToListAsync();

        return Result<IReadOnlyList<PayrollLaborLiabilityProvisionRuleDto>>.Success(list);
    }

    public async Task<Result<PayrollLaborLiabilityProvisionRuleDto>> CreatePayrollProvisionRuleAsync(int companyId, CreatePayrollProvisionRuleRequest request, string user)
    {

        var entity = new PayrollLaborLiabilityProvisionRule
        {
            CompanyId = companyId,
            ProvisionCode = request.ProvisionCode,
            Name = request.Name,
            Description = request.Description ?? string.Empty,
            MonthlyAccrualPercentage = request.MonthlyAccrualPercentage,
            AccountingAccountCode = request.AccountingAccountCode ?? "501-02-099",
            LiabilityAccountCode = request.LiabilityAccountCode ?? "205-01-099",
            DepartmentScope = request.DepartmentScope,
            AutoGenerateMonthlyLedgerPolicy = request.AutoGenerateMonthlyLedgerPolicy,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.PayrollLaborLiabilityProvisionRules.Add(entity);
        await _dbContext.SaveChangesAsync();

        var dto = new PayrollLaborLiabilityProvisionRuleDto(
            entity.Id,
            entity.CompanyId,
            entity.ProvisionCode,
            entity.Name,
            entity.Description,
            entity.MonthlyAccrualPercentage,
            entity.DebitAccountingAccountId,
            entity.CreditAccountingAccountId,
            entity.AccountingAccountCode,
            entity.LiabilityAccountCode,
            entity.DepartmentScope,
            entity.AutoGenerateMonthlyLedgerPolicy,
            entity.Status,
            entity.CreatedAtUtc
        );

        return Result<PayrollLaborLiabilityProvisionRuleDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<StatePayrollTaxRateConfigurationDto>>> GetStateTaxRatesAsync(int companyId)
    {

        var list = await _dbContext.StatePayrollTaxRateConfigurations
            .OrderBy(s => s.StateCode)
            .Select(s => new StatePayrollTaxRateConfigurationDto(
                s.Id,
                s.CompanyId,
                s.StateCode,
                s.StateName,
                s.TaxRatePercentage,
                s.AppliesToBonuses,
                s.AppliesToOvertime,
                s.AppliesToFoodVouchersExempt,
                s.MonthlyEstimatedBase,
                s.MonthlyTaxPayable,
                s.Status,
                s.CreatedAtUtc
            ))
            .ToListAsync();

        return Result<IReadOnlyList<StatePayrollTaxRateConfigurationDto>>.Success(list);
    }

    public async Task<Result<StatePayrollTaxRateConfigurationDto>> UpdateStateTaxRateAsync(int companyId, UpsertStatePayrollTaxRateRequest request, string user)
    {

        var existing = await _dbContext.StatePayrollTaxRateConfigurations
            .FirstOrDefaultAsync(s => s.StateCode == request.StateCode);

        var taxPayable = Math.Round(request.MonthlyEstimatedBase * (request.TaxRatePercentage / 100.0m), 2);

        if (existing != null)
        {
            existing.StateName = request.StateName;
            existing.TaxRatePercentage = request.TaxRatePercentage;
            existing.AppliesToBonuses = request.AppliesToBonuses;
            existing.AppliesToOvertime = request.AppliesToOvertime;
            existing.AppliesToFoodVouchersExempt = request.AppliesToFoodVouchersExempt;
            existing.MonthlyEstimatedBase = request.MonthlyEstimatedBase;
            existing.MonthlyTaxPayable = taxPayable;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
        }
        else
        {
            existing = new StatePayrollTaxRateConfiguration
            {
                CompanyId = companyId,
                StateCode = request.StateCode,
                StateName = request.StateName,
                TaxRatePercentage = request.TaxRatePercentage,
                AppliesToBonuses = request.AppliesToBonuses,
                AppliesToOvertime = request.AppliesToOvertime,
                AppliesToFoodVouchersExempt = request.AppliesToFoodVouchersExempt,
                MonthlyEstimatedBase = request.MonthlyEstimatedBase,
                MonthlyTaxPayable = taxPayable,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.StatePayrollTaxRateConfigurations.Add(existing);
        }

        await _dbContext.SaveChangesAsync();

        var dto = new StatePayrollTaxRateConfigurationDto(
            existing.Id,
            existing.CompanyId,
            existing.StateCode,
            existing.StateName,
            existing.TaxRatePercentage,
            existing.AppliesToBonuses,
            existing.AppliesToOvertime,
            existing.AppliesToFoodVouchersExempt,
            existing.MonthlyEstimatedBase,
            existing.MonthlyTaxPayable,
            existing.Status,
            existing.CreatedAtUtc
        );

        return Result<StatePayrollTaxRateConfigurationDto>.Success(dto);
    }
}
