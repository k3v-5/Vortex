using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<IReadOnlyList<PettyCashExpenseCategoryResponseDto>> GetExpenseCategoriesAsync(int companyId, CancellationToken ct = default)
    {
        return await _context.PettyCashExpenseCategories
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.CategoryName)
            .Select(c => new PettyCashExpenseCategoryResponseDto(
                c.Id,
                c.CompanyId,
                c.CategoryCode,
                c.CategoryName,
                c.GeneralLedgerAccount,
                c.RequiresCfdiProof,
                c.RequiresManagerAuthorization,
                c.MaximumAmountAllowed,
                c.IsActive
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<PettyCashExpenseCategoryResponseDto>> CreateExpenseCategoryAsync(CreatePettyCashExpenseCategoryDto dto, CancellationToken ct = default)
    {
        var exists = await _context.PettyCashExpenseCategories
            .AnyAsync(c => c.CompanyId == dto.CompanyId && c.CategoryCode == dto.CategoryCode && !c.IsDeleted, ct);

        if (exists)
            return Result<PettyCashExpenseCategoryResponseDto>.Failure($"Ya existe la categoría con código '{dto.CategoryCode}'.");

        var cat = new PettyCashExpenseCategory
        {
            CompanyId = dto.CompanyId,
            CategoryCode = dto.CategoryCode.Trim().ToUpperInvariant(),
            CategoryName = dto.CategoryName.Trim(),
            GeneralLedgerAccount = dto.GeneralLedgerAccount.Trim(),
            RequiresCfdiProof = dto.RequiresCfdiProof,
            RequiresManagerAuthorization = dto.RequiresManagerAuthorization,
            MaximumAmountAllowed = dto.MaximumAmountAllowed,
            IsActive = true
        };

        _context.PettyCashExpenseCategories.Add(cat);
        await _context.SaveChangesAsync(ct);

        var res = new PettyCashExpenseCategoryResponseDto(
            cat.Id,
            cat.CompanyId,
            cat.CategoryCode,
            cat.CategoryName,
            cat.GeneralLedgerAccount,
            cat.RequiresCfdiProof,
            cat.RequiresManagerAuthorization,
            cat.MaximumAmountAllowed,
            cat.IsActive
        );

        return Result<PettyCashExpenseCategoryResponseDto>.Success(res);
    }

    public async Task<PagedResult<PettyCashAuditCountResponseDto>> GetAuditCountsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _context.PettyCashAuditCounts
            .Include(a => a.PettyCashFund)
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        var totalCount = await query.CountAsync(ct);

        var list = await query
            .OrderByDescending(a => a.AuditDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new PettyCashAuditCountResponseDto(
                a.Id,
                a.CompanyId,
                a.PettyCashFundId,
                a.PettyCashFund != null ? a.PettyCashFund.FundCode : "",
                a.PettyCashFund != null ? a.PettyCashFund.FundName : "",
                a.AuditFolio,
                a.AuditDateUtc,
                a.AuditorName,
                a.CashCountedAmount,
                a.PendingVouchersAmount,
                a.PendingInvoicesAmount,
                a.TotalPhysicalBalance,
                a.BookBalance,
                a.DifferenceAmount,
                a.AuditResult,
                a.CustodianSignatureToken,
                a.AuditorSignatureToken,
                a.Notes
            ))
            .ToListAsync(ct);

        return PagedResult<PettyCashAuditCountResponseDto>.Create(list, totalCount, page, pageSize);
    }

    public async Task<Result<PettyCashAuditCountResponseDto>> ProcessAuditCountAsync(ExecutePettyCashAuditCountDto dto, CancellationToken ct = default)
    {
        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == dto.PettyCashFundId && f.CompanyId == dto.CompanyId && !f.IsDeleted, ct);

        if (fund == null)
            return Result<PettyCashAuditCountResponseDto>.Failure($"Fondo de caja chica {dto.PettyCashFundId} no encontrado.");

        var policy = _policyProvider.GetPolicy<IPettyCashPolicy>(dto.CompanyId);

        var totalPhysical = dto.CashCountedAmount + dto.PendingVouchersAmount + dto.PendingInvoicesAmount;
        var bookBalance = fund.AssignedLimitAmount;
        var difference = totalPhysical - bookBalance;

        var (_, resultVerdict) = policy.EvaluateAuditResult(difference);

        var count = await _context.PettyCashAuditCounts.CountAsync(a => a.CompanyId == dto.CompanyId, ct);
        var folio = $"ARQ-CC-{DateTime.UtcNow.Year}-{count + 1:D5}";

        var audit = new PettyCashAuditCount
        {
            CompanyId = dto.CompanyId,
            PettyCashFundId = dto.PettyCashFundId,
            AuditFolio = folio,
            AuditDateUtc = DateTime.UtcNow,
            AuditorName = dto.AuditorName.Trim(),
            CashCountedAmount = dto.CashCountedAmount,
            PendingVouchersAmount = dto.PendingVouchersAmount,
            PendingInvoicesAmount = dto.PendingInvoicesAmount,
            TotalPhysicalBalance = totalPhysical,
            BookBalance = bookBalance,
            DifferenceAmount = difference,
            AuditResult = resultVerdict,
            CustodianSignatureToken = dto.CustodianSignatureToken ?? "TOKEN-FIRMA-CUSTODIO-VALIDADA",
            AuditorSignatureToken = dto.AuditorSignatureToken ?? "TOKEN-FIRMA-AUDITOR-VALIDADA",
            Notes = dto.Notes?.Trim()
        };

        _context.PettyCashAuditCounts.Add(audit);
        await _context.SaveChangesAsync(ct);

        var res = new PettyCashAuditCountResponseDto(
            audit.Id,
            audit.CompanyId,
            audit.PettyCashFundId,
            fund.FundCode,
            fund.FundName,
            audit.AuditFolio,
            audit.AuditDateUtc,
            audit.AuditorName,
            audit.CashCountedAmount,
            audit.PendingVouchersAmount,
            audit.PendingInvoicesAmount,
            audit.TotalPhysicalBalance,
            audit.BookBalance,
            audit.DifferenceAmount,
            audit.AuditResult,
            audit.CustodianSignatureToken,
            audit.AuditorSignatureToken,
            audit.Notes
        );

        return Result<PettyCashAuditCountResponseDto>.Success(res);
    }

    public async Task<Result<PettyCashAccountStatementDto>> GetAccountStatementAsync(int fundId, int companyId, CancellationToken ct = default)
    {
        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == fundId && f.CompanyId == companyId && !f.IsDeleted, ct);

        if (fund == null)
            return Result<PettyCashAccountStatementDto>.Failure("El fondo fijo de caja chica no existe.");

        var transactions = await _context.PettyCashTransactions
            .Include(t => t.ExpenseCategory)
            .Include(t => t.Items)
            .Where(t => t.PettyCashFundId == fundId && t.CompanyId == companyId && !t.IsDeleted)
            .OrderByDescending(t => t.TransactionDateUtc)
            .Take(20)
            .ToListAsync(ct);

        var pendingVouchersTotal = await _context.PettyCashTransactions
            .Where(t => t.PettyCashFundId == fundId && t.CompanyId == companyId && !t.IsDeleted && t.Status == "PENDIENTE_COMPROBAR")
            .SumAsync(t => (decimal?)t.TotalAmount, ct) ?? 0m;

        var inReplenishmentTotal = await _context.PettyCashTransactions
            .Where(t => t.PettyCashFundId == fundId && t.CompanyId == companyId && !t.IsDeleted && (t.Status == "EN_REPOSICION" || t.Status == "AUTORIZADO"))
            .SumAsync(t => (decimal?)t.TotalAmount, ct) ?? 0m;

        var movements = transactions.Select(t => new PettyCashTransactionResponseDto(
            t.Id,
            t.CompanyId,
            t.PettyCashFundId,
            fund.FundCode,
            fund.FundName,
            t.TransactionFolio,
            t.TransactionDateUtc,
            t.TransactionType,
            t.ExpenseCategoryId,
            t.ExpenseCategory?.CategoryName,
            t.BeneficiaryEmployeeId,
            t.BeneficiaryName,
            t.SupplierRfc,
            t.SupplierName,
            t.ConceptDescription,
            t.Subtotal,
            t.TaxAmount,
            t.RetainedTaxAmount,
            t.TotalAmount,
            t.Status,
            t.AuthorizedBy,
            t.AuthorizedAtUtc,
            t.ProofTicketFolio,
            t.CfdiUuid,
            t.ReplenishmentId,
            t.RequiresWorkOrder,
            t.WorkOrderId,
            t.UnitEconomicNumber,
            t.Notes,
            t.Items.Select(i => new PettyCashTransactionItemDto(
                i.ItemNumber,
                i.ConceptDescription,
                i.Quantity,
                i.UnitPrice,
                i.Subtotal,
                i.VatRate,
                i.VatAmount,
                i.RetainedVatAmount,
                i.RetainedIsrAmount,
                i.TotalAmount,
                i.CfdiUuid,
                i.FiscalExpenseAccount
            )).ToList()
        )).ToList();

        var statement = new PettyCashAccountStatementDto(
            fund.Id,
            fund.FundCode,
            fund.FundName,
            fund.CustodianFullName,
            fund.AssignedLimitAmount,
            fund.CurrentBalance,
            pendingVouchersTotal,
            inReplenishmentTotal,
            fund.CurrentBalance,
            movements
        );

        return Result<PettyCashAccountStatementDto>.Success(statement);
    }
}
