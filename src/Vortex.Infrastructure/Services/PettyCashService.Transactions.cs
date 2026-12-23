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
    public async Task<PagedResult<PettyCashTransactionResponseDto>> GetTransactionsAsync(PettyCashTransactionFilterDto filter, CancellationToken ct = default)
    {
        var query = _context.PettyCashTransactions
            .Include(t => t.PettyCashFund)
            .Include(t => t.ExpenseCategory)
            .Include(t => t.Items)
            .Where(t => !t.IsDeleted);

        if (filter.CompanyId.HasValue && filter.CompanyId.Value > 0)
            query = query.Where(t => t.CompanyId == filter.CompanyId.Value);

        if (filter.PettyCashFundId.HasValue && filter.PettyCashFundId.Value > 0)
            query = query.Where(t => t.PettyCashFundId == filter.PettyCashFundId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Status) && filter.Status != "TODOS")
            query = query.Where(t => t.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.TransactionType) && filter.TransactionType != "TODOS")
            query = query.Where(t => t.TransactionType == filter.TransactionType);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLower();
            query = query.Where(t => t.TransactionFolio.ToLower().Contains(term) ||
                                     t.BeneficiaryName.ToLower().Contains(term) ||
                                     t.ConceptDescription.ToLower().Contains(term) ||
                                     (t.SupplierRfc != null && t.SupplierRfc.ToLower().Contains(term)) ||
                                     (t.UnitEconomicNumber != null && t.UnitEconomicNumber.ToLower().Contains(term)));
        }

        if (filter.StartDate.HasValue)
            query = query.Where(t => t.TransactionDateUtc >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
            query = query.Where(t => t.TransactionDateUtc <= filter.EndDate.Value);

        var totalCount = await query.CountAsync(ct);

        var transactions = await query
            .OrderByDescending(t => t.TransactionDateUtc)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(t => new PettyCashTransactionResponseDto(
                t.Id,
                t.CompanyId,
                t.PettyCashFundId,
                t.PettyCashFund != null ? t.PettyCashFund.FundCode : "",
                t.PettyCashFund != null ? t.PettyCashFund.FundName : "",
                t.TransactionFolio,
                t.TransactionDateUtc,
                t.TransactionType,
                t.ExpenseCategoryId,
                t.ExpenseCategory != null ? t.ExpenseCategory.CategoryName : null,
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
            ))
            .ToListAsync(ct);

        return PagedResult<PettyCashTransactionResponseDto>.Create(transactions, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<Result<PettyCashTransactionResponseDto>> GetTransactionByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var t = await _context.PettyCashTransactions
            .Include(x => x.PettyCashFund)
            .Include(x => x.ExpenseCategory)
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (t == null)
            return Result<PettyCashTransactionResponseDto>.Failure($"Movimiento de caja chica {id} no encontrado.");

        var dto = new PettyCashTransactionResponseDto(
            t.Id,
            t.CompanyId,
            t.PettyCashFundId,
            t.PettyCashFund?.FundCode ?? "",
            t.PettyCashFund?.FundName ?? "",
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
        );

        return Result<PettyCashTransactionResponseDto>.Success(dto);
    }

    public async Task<Result<PettyCashTransactionResponseDto>> CreateTransactionAsync(RegisterPettyCashTransactionDto dto, CancellationToken ct = default)
    {
        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == dto.PettyCashFundId && f.CompanyId == dto.CompanyId && !f.IsDeleted, ct);

        if (fund == null)
            return Result<PettyCashTransactionResponseDto>.Failure($"El fondo de caja chica {dto.PettyCashFundId} no existe.");

        if (fund.Status != "ACTIVA")
            return Result<PettyCashTransactionResponseDto>.Failure($"El fondo '{fund.FundCode}' no está activo (Estatus actual: {fund.Status}).");

        var policy = _policyProvider.GetPolicy<IPettyCashPolicy>(dto.CompanyId);
        var hasCfdi = !string.IsNullOrWhiteSpace(dto.CfdiUuid);
        var (isAllowed, errorMsg) = policy.ValidateExpense(dto.TotalAmount, hasCfdi, null);

        if (!isAllowed)
            return Result<PettyCashTransactionResponseDto>.Failure(errorMsg ?? "Movimiento no permitido por política de caja chica.");

        if (dto.TransactionType != "REPOSICION_FONDO" && dto.TransactionType != "DEVOLUCION_EFECTIVO")
        {
            if (fund.CurrentBalance < dto.TotalAmount)
            {
                return Result<PettyCashTransactionResponseDto>.Failure(
                    $"Saldo insuficiente en el fondo '{fund.FundCode}'. Saldo actual: ${fund.CurrentBalance:N2}, Importe requerido: ${dto.TotalAmount:N2}. Solicite reposición.");
            }

            fund.CurrentBalance -= dto.TotalAmount;
            fund.PendingReplenishmentAmount += dto.TotalAmount;
        }
        else if (dto.TransactionType == "DEVOLUCION_EFECTIVO")
        {
            fund.CurrentBalance += dto.TotalAmount;
            fund.PendingReplenishmentAmount = Math.Max(0m, fund.PendingReplenishmentAmount - dto.TotalAmount);
        }

        var count = await _context.PettyCashTransactions.CountAsync(t => t.CompanyId == dto.CompanyId, ct);
        var folio = $"MOV-CC-{DateTime.UtcNow.Year}-{count + 1:D5}";

        var initialStatus = dto.TransactionType == "VALE_PROVISIONAL"
            ? "PENDIENTE_COMPROBAR"
            : "COMPROBADO";

        var transaction = new PettyCashTransaction
        {
            CompanyId = dto.CompanyId,
            PettyCashFundId = dto.PettyCashFundId,
            TransactionFolio = folio,
            TransactionDateUtc = DateTime.UtcNow,
            TransactionType = dto.TransactionType,
            ExpenseCategoryId = dto.ExpenseCategoryId,
            BeneficiaryEmployeeId = dto.BeneficiaryEmployeeId,
            BeneficiaryName = dto.BeneficiaryName.Trim(),
            SupplierRfc = dto.SupplierRfc?.Trim().ToUpperInvariant(),
            SupplierName = dto.SupplierName?.Trim(),
            ConceptDescription = dto.ConceptDescription.Trim(),
            Subtotal = dto.Subtotal > 0 ? dto.Subtotal : dto.TotalAmount,
            TaxAmount = dto.TaxAmount,
            RetainedTaxAmount = dto.RetainedTaxAmount,
            TotalAmount = dto.TotalAmount,
            Status = initialStatus,
            ProofTicketFolio = dto.ProofTicketFolio?.Trim(),
            CfdiUuid = dto.CfdiUuid?.Trim().ToUpperInvariant(),
            RequiresWorkOrder = dto.RequiresWorkOrder,
            WorkOrderId = dto.WorkOrderId,
            UnitEconomicNumber = dto.UnitEconomicNumber?.Trim(),
            Notes = dto.Notes?.Trim()
        };

        if (dto.Items != null && dto.Items.Any())
        {
            int idx = 1;
            foreach (var item in dto.Items)
            {
                transaction.Items.Add(new PettyCashTransactionItem
                {
                    CompanyId = dto.CompanyId,
                    ItemNumber = idx++,
                    ConceptDescription = item.ConceptDescription.Trim(),
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.Subtotal,
                    VatRate = item.VatRate,
                    VatAmount = item.VatAmount,
                    RetainedVatAmount = item.RetainedVatAmount,
                    RetainedIsrAmount = item.RetainedIsrAmount,
                    TotalAmount = item.TotalAmount,
                    CfdiUuid = item.CfdiUuid?.Trim().ToUpperInvariant(),
                    FiscalExpenseAccount = item.FiscalExpenseAccount.Trim()
                });
            }
        }

        _context.PettyCashTransactions.Add(transaction);
        await _context.SaveChangesAsync(ct);

        return await GetTransactionByIdAsync(transaction.Id, dto.CompanyId, ct);
    }

    public async Task<Result<PettyCashTransactionResponseDto>> AuthorizeTransactionAsync(AuthorizePettyCashTransactionDto dto, int companyId, CancellationToken ct = default)
    {
        var transaction = await _context.PettyCashTransactions
            .FirstOrDefaultAsync(t => t.Id == dto.TransactionId && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (transaction == null)
            return Result<PettyCashTransactionResponseDto>.Failure($"Movimiento {dto.TransactionId} no encontrado.");

        if (dto.Action == "AUTORIZAR")
        {
            transaction.Status = "AUTORIZADO";
            transaction.AuthorizedBy = dto.AuthorizedBy;
            transaction.AuthorizedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(dto.Notes))
                transaction.Notes = $"{transaction.Notes} | Aut: {dto.Notes}".Trim();
        }
        else
        {
            transaction.Status = "RECHAZADO";
            transaction.AuthorizedBy = dto.AuthorizedBy;
            transaction.AuthorizedAtUtc = DateTime.UtcNow;
            transaction.Notes = $"{transaction.Notes} | Rechazo: {dto.Notes}".Trim();

            var fund = await _context.PettyCashFunds.FirstOrDefaultAsync(f => f.Id == transaction.PettyCashFundId, ct);
            if (fund != null && transaction.TransactionType != "REPOSICION_FONDO")
            {
                fund.CurrentBalance += transaction.TotalAmount;
                fund.PendingReplenishmentAmount = Math.Max(0m, fund.PendingReplenishmentAmount - transaction.TotalAmount);
            }
        }

        await _context.SaveChangesAsync(ct);
        return await GetTransactionByIdAsync(transaction.Id, companyId, ct);
    }
}
