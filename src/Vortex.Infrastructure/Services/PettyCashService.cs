using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService : IPettyCashService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public PettyCashService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _policyProvider = policyProvider;
    }

    private static string ComputeAuditHash(string input)
    {
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(input);
    }

    public async Task<Result<PettyCashDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var funds = await _context.PettyCashFunds
            .Where(f => f.CompanyId == companyId && !f.IsDeleted)
            .ToListAsync(ct);

        var totalActiveFunds = funds.Count(f => f.Status == "ACTIVA");
        var totalAssignedLimit = funds.Sum(f => f.AssignedLimitAmount);
        var totalCurrentCash = funds.Sum(f => f.CurrentBalance);
        var totalPendingReplenishments = funds.Sum(f => f.PendingReplenishmentAmount);

        var pendingVouchers = await _context.PettyCashTransactions
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.Status == "PENDIENTE_COMPROBAR")
            .ToListAsync(ct);

        var currentMonthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthlyExpenses = await _context.PettyCashTransactions
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.TransactionDateUtc >= currentMonthStart && t.Status != "CANCELADO" && t.Status != "RECHAZADO")
            .ToListAsync(ct);

        var auditsThisMonth = await _context.PettyCashAuditCounts
            .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && a.AuditDateUtc >= currentMonthStart, ct);

        var healthPercentage = totalAssignedLimit > 0
            ? Math.Round((totalCurrentCash / totalAssignedLimit) * 100m, 2)
            : 100m;

        var summary = new PettyCashDashboardSummaryDto(
            TotalActiveFunds: totalActiveFunds,
            TotalAssignedLimitFunds: totalAssignedLimit,
            TotalCurrentPhysicalCash: totalCurrentCash,
            TotalPendingReplenishments: totalPendingReplenishments,
            PendingVouchersCount: pendingVouchers.Count,
            PendingVouchersAmount: pendingVouchers.Sum(v => v.TotalAmount),
            TotalMonthlyExpensesCount: monthlyExpenses.Count,
            TotalMonthlyExpensesAmount: monthlyExpenses.Sum(m => m.TotalAmount),
            TotalAuditsExecutedThisMonth: auditsThisMonth,
            FundHealthIndexPercentage: healthPercentage
        );

        return Result<PettyCashDashboardSummaryDto>.Success(summary);
    }

    public async Task<PagedResult<PettyCashFundResponseDto>> GetFundsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _context.PettyCashFunds
            .Where(f => f.CompanyId == companyId && !f.IsDeleted);

        var totalCount = await query.CountAsync(ct);
        var funds = await query
            .OrderBy(f => f.FundCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(f => new PettyCashFundResponseDto(
                f.Id,
                f.CompanyId,
                f.FundCode,
                f.FundName,
                f.CustodianEmployeeId,
                f.CustodianFullName,
                f.AssignedLimitAmount,
                f.CurrentBalance,
                f.PendingReplenishmentAmount,
                f.Status,
                f.GeneralLedgerAccount,
                f.BankAccountId,
                f.OperatingYardCode,
                f.Notes,
                f.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<PettyCashFundResponseDto>.Create(funds, totalCount, page, pageSize);
    }

    public async Task<Result<PettyCashFundResponseDto>> GetFundByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var f = await _context.PettyCashFunds
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (f == null)
            return Result<PettyCashFundResponseDto>.Failure($"Fondo de caja chica con ID {id} no encontrado.");

        var dto = new PettyCashFundResponseDto(
            f.Id,
            f.CompanyId,
            f.FundCode,
            f.FundName,
            f.CustodianEmployeeId,
            f.CustodianFullName,
            f.AssignedLimitAmount,
            f.CurrentBalance,
            f.PendingReplenishmentAmount,
            f.Status,
            f.GeneralLedgerAccount,
            f.BankAccountId,
            f.OperatingYardCode,
            f.Notes,
            f.CreatedAtUtc
        );

        return Result<PettyCashFundResponseDto>.Success(dto);
    }

    public async Task<Result<PettyCashFundResponseDto>> CreateFundAsync(CreatePettyCashFundDto dto, CancellationToken ct = default)
    {
        var exists = await _context.PettyCashFunds
            .AnyAsync(f => f.CompanyId == dto.CompanyId && f.FundCode == dto.FundCode && !f.IsDeleted, ct);

        if (exists)
            return Result<PettyCashFundResponseDto>.Failure($"Ya existe un fondo con el código '{dto.FundCode}' en esta empresa.");

        var fund = new PettyCashFund
        {
            CompanyId = dto.CompanyId,
            FundCode = dto.FundCode.Trim().ToUpperInvariant(),
            FundName = dto.FundName.Trim(),
            CustodianEmployeeId = dto.CustodianEmployeeId,
            CustodianFullName = dto.CustodianFullName.Trim(),
            AssignedLimitAmount = dto.AssignedLimitAmount,
            CurrentBalance = dto.AssignedLimitAmount,
            PendingReplenishmentAmount = 0m,
            Status = "ACTIVA",
            GeneralLedgerAccount = dto.GeneralLedgerAccount.Trim(),
            BankAccountId = dto.BankAccountId,
            OperatingYardCode = dto.OperatingYardCode?.Trim(),
            Notes = dto.Notes?.Trim()
        };

        _context.PettyCashFunds.Add(fund);
        await _context.SaveChangesAsync(ct);

        return await GetFundByIdAsync(fund.Id, dto.CompanyId, ct);
    }

    public async Task<Result<PettyCashFundResponseDto>> UpdateFundAsync(UpdatePettyCashFundDto dto, int companyId, CancellationToken ct = default)
    {
        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == dto.Id && f.CompanyId == companyId && !f.IsDeleted, ct);

        if (fund == null)
            return Result<PettyCashFundResponseDto>.Failure($"Fondo de caja chica con ID {dto.Id} no encontrado.");

        fund.FundName = dto.FundName.Trim();
        fund.CustodianEmployeeId = dto.CustodianEmployeeId;
        fund.CustodianFullName = dto.CustodianFullName.Trim();
        fund.AssignedLimitAmount = dto.AssignedLimitAmount;
        fund.Status = dto.Status;
        fund.GeneralLedgerAccount = dto.GeneralLedgerAccount.Trim();
        fund.BankAccountId = dto.BankAccountId;
        fund.OperatingYardCode = dto.OperatingYardCode?.Trim();
        fund.Notes = dto.Notes?.Trim();

        await _context.SaveChangesAsync(ct);

        return await GetFundByIdAsync(fund.Id, companyId, ct);
    }
}
