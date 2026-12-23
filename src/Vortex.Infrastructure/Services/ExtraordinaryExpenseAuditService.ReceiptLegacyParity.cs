using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExtraordinaryExpenseAuditService
{
    public async Task<Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>> GetExpenseReceiptLegacyByIdAsync(
        int companyId,
        int receiptId,
        IReadOnlyList<int>? excludeIds = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Empresa requerida.");
        var receipt = await _dbContext.ExpenseSettlementReceipts
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == receiptId && !r.IsDeleted, ct);

        if (receipt is null)
            return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Recibo de gastos extraordinarios no encontrado.");

        return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Success(
            await BuildLegacyReceiptDtoAsync(companyId, receipt.DriverEmployeeId, receipt.DriverFullName, receipt, excludeIds, ct));
    }

    public async Task<Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>> GetOperatorPendingExpenseItemsLegacyAsync(
        int companyId,
        int driverEmployeeId,
        int? receiptId = null,
        IReadOnlyList<int>? excludeIds = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Empresa requerida.");
        if (driverEmployeeId <= 0) return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Operador requerido.");

        ExpenseSettlementReceipt? receipt = receiptId.HasValue && receiptId.Value > 0
            ? await _dbContext.ExpenseSettlementReceipts.AsNoTracking()
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == receiptId.Value && !r.IsDeleted, ct)
            : null;

        if (receiptId.HasValue && receiptId.Value > 0 && receipt is null)
            return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Recibo de gastos extraordinarios no encontrado.");

        return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Success(
            await BuildLegacyReceiptDtoAsync(companyId, driverEmployeeId, receipt?.DriverFullName ?? string.Empty, receipt, excludeIds, ct));
    }

    public async Task<Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>> SavePendingExpenseReceiptLegacyAsync(
        SavePendingExtraordinaryReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0) return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Empresa requerida.");
        if (request.DriverEmployeeId <= 0) return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Operador requerido.");
        if (request.PaymentStartDateUtc == default)
            return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("La fecha inicial de pago es obligatoria!");

        int computedDays = request.PaidDaysCount;
        if (computedDays == 0 && request.PaymentEndDateUtc.HasValue)
        {
            computedDays = Math.Max(0, (request.PaymentEndDateUtc.Value.Date - request.PaymentStartDateUtc.Date).Days);
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        ExpenseSettlementReceipt? receipt = null;
        ExpenseSettlementReceiptLegacyExtension? ext = null;

        if (request.Id > 0)
        {
            receipt = await _dbContext.ExpenseSettlementReceipts
                .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.Id && !r.IsDeleted, ct);

            if (receipt is null)
                return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Recibo no encontrado para la empresa.");

            ext = await _dbContext.ExpenseSettlementReceiptLegacyExtensions
                .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.ExpenseSettlementReceiptId == receipt.Id, ct);

            bool isModifiable = (ext?.IsModifiable ?? true) && receipt.Status != "PAGADO" && receipt.Status != "CANCELADO";
            if (!isModifiable)
                return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure(
                    "Este registro no es modificable. Verifique si su estatus es Pediente o que no tenga un deposito aplicado.");
        }
        else
        {
            var count = await _dbContext.ExpenseSettlementReceipts.CountAsync(r => r.CompanyId == request.CompanyId, ct);
            receipt = new ExpenseSettlementReceipt
            {
                CompanyId = request.CompanyId,
                ReceiptFolio = $"REC-GEX-{DateTime.UtcNow:yyyy}-{count + 1:D5}",
                DriverEmployeeId = request.DriverEmployeeId,
                DriverFullName = request.DriverFullName?.Trim() ?? string.Empty,
                SettlementDateUtc = DateTime.UtcNow,
                Status = "PENDIENTE",
                GeneratedByUser = actor,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.ExpenseSettlementReceipts.Add(receipt);
            await _dbContext.SaveChangesAsync(ct);

            ext = new ExpenseSettlementReceiptLegacyExtension
            {
                CompanyId = request.CompanyId,
                ExpenseSettlementReceiptId = receipt.Id,
                IsModifiable = true,
                CreatedBy = actor
            };
            _dbContext.ExpenseSettlementReceiptLegacyExtensions.Add(ext);
        }

        ext ??= new ExpenseSettlementReceiptLegacyExtension
        {
            CompanyId = request.CompanyId,
            ExpenseSettlementReceiptId = receipt.Id,
            IsModifiable = true,
            CreatedBy = actor
        };
        if (ext.Id == 0) _dbContext.ExpenseSettlementReceiptLegacyExtensions.Add(ext);

        ext.PaymentStartDateUtc = request.PaymentStartDateUtc;
        ext.PaymentEndDateUtc = request.PaymentEndDateUtc;
        ext.PaidDaysCount = computedDays;
        ext.UpdatedBy = actor;

        var excludeSet = request.ExcludedExpenseIds?.ToHashSet() ?? new HashSet<int>();
        var candidateExpenses = await _dbContext.ExtraordinaryExpenses
            .Where(e => e.CompanyId == request.CompanyId && e.DriverEmployeeId == request.DriverEmployeeId && !e.IsDeleted &&
                        (e.ReceiptId == null || e.ReceiptId == receipt.Id))
            .ToListAsync(ct);

        foreach (var exp in candidateExpenses)
        {
            if (excludeSet.Contains(exp.Id))
            {
                if (exp.ReceiptId == receipt.Id)
                {
                    exp.ReceiptId = null;
                    exp.ReceiptGenerated = false;
                    exp.Status = ExtraordinaryExpenseStatus.PendienteAutorizar;
                }
            }
            else if (exp.ReceiptId == null && exp.Status != ExtraordinaryExpenseStatus.Cancelado)
            {
                exp.ReceiptId = receipt.Id;
                exp.ReceiptGenerated = true;
                exp.Status = ExtraordinaryExpenseStatus.ComprobadoEnRecibo;
            }
        }

        var attached = candidateExpenses.Where(e => e.ReceiptId == receipt.Id).ToList();
        receipt.TotalExpensesPerception = attached.Where(e => e.ExpenseType == 1).Sum(e => e.Amount);
        receipt.TotalDeductions = attached.Where(e => e.ExpenseType == -1).Sum(e => e.Amount);
        receipt.NetSettlementAmount = receipt.TotalExpensesPerception - receipt.TotalDeductions;
        receipt.UpdatedAtUtc = DateTime.UtcNow;
        receipt.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Success(
            await BuildLegacyReceiptDtoAsync(request.CompanyId, receipt.DriverEmployeeId, receipt.DriverFullName, receipt, null, ct));
    }

    public async Task<Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>> MarkExpenseReceiptForPaymentSignatureAsync(
        int companyId,
        int receiptId,
        string user,
        bool lockAsPaidOrDeposited = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Empresa requerida.");
        var receipt = await _dbContext.ExpenseSettlementReceipts
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == receiptId && !r.IsDeleted, ct);
        if (receipt is null)
            return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("Recibo no encontrado.");
        if (receipt.Status == "CANCELADO")
            return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Failure("El recibo ya está Cancelado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var ext = await _dbContext.ExpenseSettlementReceiptLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ExpenseSettlementReceiptId == receipt.Id, ct);

        if (ext is null)
        {
            ext = new ExpenseSettlementReceiptLegacyExtension
            {
                CompanyId = companyId,
                ExpenseSettlementReceiptId = receipt.Id,
                PaymentStartDateUtc = receipt.SettlementDateUtc,
                CreatedBy = actor
            };
            _dbContext.ExpenseSettlementReceiptLegacyExtensions.Add(ext);
        }

        ext.IsMarkedForPaymentSignature = true;
        ext.MarkedForPaymentBy = actor;
        ext.MarkedForPaymentAtUtc = DateTime.UtcNow;
        if (lockAsPaidOrDeposited)
        {
            ext.IsModifiable = false;
            ext.HasAppliedDeposit = true;
            receipt.Status = "PAGADO";
        }
        receipt.UpdatedAtUtc = DateTime.UtcNow;
        receipt.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExtraordinaryExpenseReceiptLegacyHeaderDto>.Success(
            await BuildLegacyReceiptDtoAsync(companyId, receipt.DriverEmployeeId, receipt.DriverFullName, receipt, null, ct));
    }

    public async Task<Result<string>> CancelExpenseReceiptLegacyAsync(
        int companyId,
        int receiptId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var receipt = await _dbContext.ExpenseSettlementReceipts
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == receiptId && !r.IsDeleted, ct);
        if (receipt is null)
            return Result<string>.Failure("Recibo no encontrado.");

        if (receipt.Status == "PAGADO" || receipt.Status == "CANCELADO")
            return Result<string>.Failure("El recibo ya fue Pagado o ya esta Cancelado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        receipt.Status = "CANCELADO";
        receipt.UpdatedAtUtc = DateTime.UtcNow;
        receipt.UpdatedBy = actor;

        var ext = await _dbContext.ExpenseSettlementReceiptLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ExpenseSettlementReceiptId == receipt.Id, ct);
        if (ext is not null)
        {
            ext.IsModifiable = false;
            ext.UpdatedBy = actor;
        }

        var linked = await _dbContext.ExtraordinaryExpenses
            .Where(e => e.CompanyId == companyId && e.ReceiptId == receipt.Id && !e.IsDeleted)
            .ToListAsync(ct);

        foreach (var item in linked)
        {
            item.ReceiptId = null;
            item.ReceiptGenerated = false;
            item.Status = ExtraordinaryExpenseStatus.PendienteAutorizar;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {receipt.Id} fue Cancelado y liberados los gastos!.");
    }

    public async Task<Result<string>> UnlinkExpenseFromReceiptLegacyAsync(
        int companyId,
        int receiptId,
        int expenseId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var receipt = await _dbContext.ExpenseSettlementReceipts
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == receiptId && !r.IsDeleted, ct);
        if (receipt is null)
            return Result<string>.Failure("Recibo no encontrado.");

        var ext = await _dbContext.ExpenseSettlementReceiptLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ExpenseSettlementReceiptId == receipt.Id, ct);
        if ((ext is not null && !ext.IsModifiable) || receipt.Status == "PAGADO" || receipt.Status == "CANCELADO")
            return Result<string>.Failure("El registro no fue actualizado! Verifique el estatus del recibo.");

        var expense = await _dbContext.ExtraordinaryExpenses
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == expenseId && e.ReceiptId == receiptId && !e.IsDeleted, ct);
        if (expense is null)
            return Result<string>.Failure("Gasto extraordinario no ligado al recibo.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        expense.ReceiptId = null;
        expense.ReceiptGenerated = false;
        expense.Status = ExtraordinaryExpenseStatus.PendienteAutorizar;
        expense.UpdatedAtUtc = DateTime.UtcNow;
        expense.UpdatedBy = actor;

        var remaining = await _dbContext.ExtraordinaryExpenses
            .Where(e => e.CompanyId == companyId && e.ReceiptId == receiptId && e.Id != expenseId && !e.IsDeleted)
            .ToListAsync(ct);

        receipt.TotalExpensesPerception = remaining.Where(e => e.ExpenseType == 1).Sum(e => e.Amount);
        receipt.TotalDeductions = remaining.Where(e => e.ExpenseType == -1).Sum(e => e.Amount);
        receipt.NetSettlementAmount = receipt.TotalExpensesPerception - receipt.TotalDeductions;
        receipt.UpdatedAtUtc = DateTime.UtcNow;
        receipt.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {expense.Id} fue liberado del recibo!.");
    }

    public async Task<Result<string>> DeleteExtraordinaryExpenseItemLegacyAsync(
        int companyId,
        int expenseId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var expense = await _dbContext.ExtraordinaryExpenses
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == expenseId && !e.IsDeleted, ct);
        if (expense is null)
            return Result<string>.Failure("El gasto extraordinario no existe.");
        if (expense.ReceiptId.HasValue)
            return Result<string>.Failure("El gasto ya está ligado a un recibo, libérelo primero.");

        expense.IsDeleted = true;
        expense.DeletedAtUtc = DateTime.UtcNow;
        expense.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        expense.Status = ExtraordinaryExpenseStatus.Cancelado;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {expense.Id} fue eliminado!.");
    }

    private async Task<ExtraordinaryExpenseReceiptLegacyHeaderDto> BuildLegacyReceiptDtoAsync(
        int companyId,
        int driverEmployeeId,
        string driverFullName,
        ExpenseSettlementReceipt? receipt,
        IReadOnlyList<int>? excludeIds,
        CancellationToken ct)
    {
        var ext = receipt is null
            ? null
            : await _dbContext.ExpenseSettlementReceiptLegacyExtensions
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ExpenseSettlementReceiptId == receipt.Id, ct);

        var excludeSet = excludeIds?.ToHashSet() ?? new HashSet<int>();
        var items = await _dbContext.ExtraordinaryExpenses
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.DriverEmployeeId == driverEmployeeId && !e.IsDeleted &&
                        ((receipt == null && e.ReceiptId == null && e.Status != ExtraordinaryExpenseStatus.Cancelado) ||
                         (receipt != null && (e.ReceiptId == receipt.Id || e.ReceiptId == null && e.Status != ExtraordinaryExpenseStatus.Cancelado))))
            .OrderBy(e => e.Id)
            .ToListAsync(ct);

        var activeItems = items.Where(e => !excludeSet.Contains(e.Id)).ToList();
        var perceptions = activeItems.Where(e => e.ExpenseType == 1)
            .Select(e => new ExtraordinaryExpenseReceiptItemLegacyDto(e.Id, e.ConceptId, e.ConceptName, e.Amount, e.ExpenseType, e.ExpenseDateUtc, e.Notes))
            .ToList();
        var deductions = activeItems.Where(e => e.ExpenseType == -1)
            .Select(e => new ExtraordinaryExpenseReceiptItemLegacyDto(e.Id, e.ConceptId, e.ConceptName, e.Amount, e.ExpenseType, e.ExpenseDateUtc, e.Notes))
            .ToList();

        var sumPerceptions = perceptions.Sum(p => p.AmountMxn);
        var sumDeductions = deductions.Sum(d => d.AmountMxn);

        return new ExtraordinaryExpenseReceiptLegacyHeaderDto(
            receipt?.Id ?? 0,
            companyId,
            receipt?.ReceiptFolio ?? string.Empty,
            receipt?.SettlementDateUtc ?? DateTime.UtcNow,
            driverEmployeeId,
            driverFullName,
            ext?.PaymentStartDateUtc ?? DateTime.UtcNow,
            ext?.PaymentEndDateUtc,
            ext?.PaidDaysCount ?? 0,
            receipt is null || ((ext?.IsModifiable ?? true) && receipt.Status != "PAGADO" && receipt.Status != "CANCELADO"),
            ext?.HasAppliedDeposit ?? false,
            ext?.IsMarkedForPaymentSignature ?? false,
            receipt?.Status ?? "PENDIENTE",
            sumPerceptions,
            sumDeductions,
            sumPerceptions - sumDeductions,
            ext?.LastLiquidationDateUtc,
            perceptions,
            deductions);
    }
}
