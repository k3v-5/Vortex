using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.ProfitSharing.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProfitSharingService
{
    public async Task<Result<List<PayrollProvisionDto>>> GetProvisionsCatalogAsync(int companyId, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, DateTime.UtcNow.Year, cancellationToken);

        var list = await _dbContext.PayrollProvisions
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync(cancellationToken);

        return Result<List<PayrollProvisionDto>>.Success(list.Select(p => new PayrollProvisionDto(
            p.Id,
            p.CompanyId,
            p.ProvisionCode,
            p.ProvisionName,
            p.Category,
            p.CalculationFormula,
            p.PercentageRate,
            p.FixedMonthlyAmount,
            p.PaymentPeriodicity,
            p.IsActive,
            p.DebitAccountingAccount,
            p.CreditAccountingAccount,
            p.DisplayOrder
        )).ToList());
    }

    public async Task<Result<PayrollProvisionDto>> CreateProvisionAsync(CreatePayrollProvisionRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.PayrollProvisions.AnyAsync(p => p.CompanyId == request.CompanyId && p.ProvisionCode == request.ProvisionCode, cancellationToken);
        if (exists)
            return Result<PayrollProvisionDto>.Failure($"La provisión con clave '{request.ProvisionCode}' ya existe para esta empresa.");

        var provision = new PayrollProvision
        {
            CompanyId = request.CompanyId,
            ProvisionCode = request.ProvisionCode,
            ProvisionName = request.ProvisionName,
            Category = request.Category,
            CalculationFormula = request.CalculationFormula,
            PercentageRate = request.PercentageRate,
            FixedMonthlyAmount = request.FixedMonthlyAmount,
            PaymentPeriodicity = request.PaymentPeriodicity,
            DebitAccountingAccount = request.DebitAccountingAccount,
            CreditAccountingAccount = request.CreditAccountingAccount,
            IsActive = true,
            CreatedBy = "API_USER"
        };

        _dbContext.PayrollProvisions.Add(provision);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PayrollProvisionDto>.Success(new PayrollProvisionDto(
            provision.Id,
            provision.CompanyId,
            provision.ProvisionCode,
            provision.ProvisionName,
            provision.Category,
            provision.CalculationFormula,
            provision.PercentageRate,
            provision.FixedMonthlyAmount,
            provision.PaymentPeriodicity,
            provision.IsActive,
            provision.DebitAccountingAccount,
            provision.CreditAccountingAccount,
            provision.DisplayOrder
        ));
    }

    public async Task<Result<List<PayrollProvisionEntryDto>>> GetProvisionEntriesAsync(int companyId, int fiscalYear, int? month = null, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, fiscalYear, cancellationToken);

        var query = _dbContext.PayrollProvisionEntries
            .Where(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear);

        if (month.HasValue)
            query = query.Where(p => p.Month == month.Value);

        var list = await query.OrderBy(p => p.Month).ThenBy(p => p.CostCenterCode).ToListAsync(cancellationToken);

        return Result<List<PayrollProvisionEntryDto>>.Success(list.Select(p => new PayrollProvisionEntryDto(
            p.Id,
            p.CompanyId,
            p.FiscalYear,
            p.Month,
            p.EntryFolio,
            p.ProvisionId,
            p.ProvisionCode,
            p.CostCenterCode,
            p.DepartmentName,
            p.BasePayrollAmount,
            p.ProvisionRateApplied,
            p.ProvisionAmountCalculated,
            p.AccumulatedYearToDateAmount,
            p.Status,
            p.PostedBy,
            p.PostedAtUtc
        )).ToList());
    }

    public async Task<Result<List<PayrollProvisionEntryDto>>> PostProvisionMonthlyBatchAsync(PostProvisionMonthlyBatchRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(request.CompanyId, request.FiscalYear, cancellationToken);

        var provisions = await _dbContext.PayrollProvisions
            .Where(p => p.CompanyId == request.CompanyId && p.IsActive)
            .ToListAsync(cancellationToken);

        var entries = new List<PayrollProvisionEntry>();
        var basePayroll = 1500000.00m; 

        foreach (var p in provisions)
        {
            var calculatedAmount = Math.Round(basePayroll * p.PercentageRate, 2);
            var prevSum = await _dbContext.PayrollProvisionEntries
                .Where(e => e.CompanyId == request.CompanyId && e.FiscalYear == request.FiscalYear && e.ProvisionCode == p.ProvisionCode)
                .SumAsync(e => e.ProvisionAmountCalculated, cancellationToken);

            var entry = new PayrollProvisionEntry
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                Month = request.Month,
                EntryFolio = $"PRV-{request.FiscalYear}-{request.Month:D2}-{p.ProvisionCode}",
                ProvisionId = p.Id,
                ProvisionCode = p.ProvisionCode,
                CostCenterCode = "CC-FLOTA-NORTE",
                DepartmentName = "Operaciones de Transporte",
                BasePayrollAmount = basePayroll,
                ProvisionRateApplied = p.PercentageRate,
                ProvisionAmountCalculated = calculatedAmount,
                AccumulatedYearToDateAmount = prevSum + calculatedAmount,
                Status = "POSTED",
                PostedBy = request.PostedBy,
                PostedAtUtc = DateTime.UtcNow,
                CreatedBy = request.PostedBy
            };
            entries.Add(entry);
        }

        _dbContext.PayrollProvisionEntries.AddRange(entries);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<List<PayrollProvisionEntryDto>>.Success(entries.Select(p => new PayrollProvisionEntryDto(
            p.Id,
            p.CompanyId,
            p.FiscalYear,
            p.Month,
            p.EntryFolio,
            p.ProvisionId,
            p.ProvisionCode,
            p.CostCenterCode,
            p.DepartmentName,
            p.BasePayrollAmount,
            p.ProvisionRateApplied,
            p.ProvisionAmountCalculated,
            p.AccumulatedYearToDateAmount,
            p.Status,
            p.PostedBy,
            p.PostedAtUtc
        )).ToList());
    }

    public async Task<Result<List<PayrollEmployerLiabilityDto>>> GetEmployerLiabilitiesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, DateTime.UtcNow.Year, cancellationToken);

        var list = await _dbContext.PayrollEmployerLiabilities
            .Where(l => l.CompanyId == companyId)
            .OrderBy(l => l.DisplayOrder)
            .ToListAsync(cancellationToken);

        return Result<List<PayrollEmployerLiabilityDto>>.Success(list.Select(l => new PayrollEmployerLiabilityDto(
            l.Id,
            l.CompanyId,
            l.LiabilityCode,
            l.ConceptName,
            l.LiabilityType,
            l.RatePercentage,
            l.IsFiscal,
            l.DebitAccount,
            l.CreditAccount,
            l.SatCode,
            l.IsActive,
            l.DisplayOrder
        )).ToList());
    }

    public async Task<Result<PayrollEmployerLiabilityDto>> UpdateEmployerLiabilityAsync(UpsertEmployerLiabilityRequest request, CancellationToken cancellationToken = default)
    {
        var liability = await _dbContext.PayrollEmployerLiabilities
            .FirstOrDefaultAsync(l => l.CompanyId == request.CompanyId && l.LiabilityCode == request.LiabilityCode, cancellationToken);

        if (liability == null)
        {
            liability = new PayrollEmployerLiability
            {
                CompanyId = request.CompanyId,
                LiabilityCode = request.LiabilityCode,
                ConceptName = request.ConceptName,
                LiabilityType = request.LiabilityType,
                RatePercentage = request.RatePercentage,
                IsFiscal = request.IsFiscal,
                DebitAccount = request.DebitAccount,
                CreditAccount = request.CreditAccount,
                SatCode = request.SatCode,
                IsActive = true,
                CreatedBy = "API_USER"
            };
            _dbContext.PayrollEmployerLiabilities.Add(liability);
        }
        else
        {
            liability.ConceptName = request.ConceptName;
            liability.RatePercentage = request.RatePercentage;
            liability.DebitAccount = request.DebitAccount;
            liability.CreditAccount = request.CreditAccount;
            liability.SatCode = request.SatCode;
            liability.IsFiscal = request.IsFiscal;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PayrollEmployerLiabilityDto>.Success(new PayrollEmployerLiabilityDto(
            liability.Id,
            liability.CompanyId,
            liability.LiabilityCode,
            liability.ConceptName,
            liability.LiabilityType,
            liability.RatePercentage,
            liability.IsFiscal,
            liability.DebitAccount,
            liability.CreditAccount,
            liability.SatCode,
            liability.IsActive,
            liability.DisplayOrder
        ));
    }
}
