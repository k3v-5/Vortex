using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<PettyCashStatementSummaryLegacyDto>> QueryPettyCashAccountStatementLegacyAsync(
        int companyId,
        int pettyCashBoxId,
        DateTime startDateUtc,
        DateTime endDateUtc,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || pettyCashBoxId <= 0)
            return Result<PettyCashStatementSummaryLegacyDto>.Failure("CompanyId y PettyCashBoxId son obligatorios.", "VALIDATION_ERROR");

        if (startDateUtc > endDateUtc)
            return Result<PettyCashStatementSummaryLegacyDto>.Failure("Debe Seleccionar una Fecha Inicial valida.", "VALIDATION_ERROR");

        var boxMovements = _context.PettyCashStatementMovementRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.PettyCashBoxId == pettyCashBoxId);

        var prior = await boxMovements
            .Where(x => x.MovementDateUtc < startDateUtc)
            .ToListAsync(ct);

        decimal initialBalance = prior.Sum(m => m.ChargeAmount - m.CreditAmount);

        var periodQuery = boxMovements.Where(x => x.MovementDateUtc >= startDateUtc && x.MovementDateUtc <= endDateUtc);
        if (!string.IsNullOrWhiteSpace(status))
            periodQuery = periodQuery.Where(x => x.MovementStatus == status.Trim().ToUpperInvariant());

        var rows = await periodQuery.OrderBy(x => x.MovementDateUtc).ThenBy(x => x.Id).ToListAsync(ct);

        decimal saldo = initialBalance;
        decimal totalCharges = 0m;
        decimal totalCredits = 0m;
        var lines = new List<PettyCashStatementLineLegacyDto>(rows.Count);

        foreach (var r in rows)
        {
            saldo += r.ChargeAmount;
            saldo -= r.CreditAmount;
            totalCharges += r.ChargeAmount;
            totalCredits += r.CreditAmount;

            string displayBeneficiary = r.Concept.Equals("REPOSICION", StringComparison.OrdinalIgnoreCase)
                ? r.RequesterName
                : r.BeneficiaryName;

            lines.Add(new PettyCashStatementLineLegacyDto(
                r.Id, r.MovementDateUtc, r.MovementStatus, r.Concept,
                displayBeneficiary, r.ChargeAmount, r.CreditAmount, saldo));
        }

        return Result<PettyCashStatementSummaryLegacyDto>.Success(new PettyCashStatementSummaryLegacyDto(
            pettyCashBoxId, initialBalance, totalCharges, totalCredits, saldo, lines));
    }

    public async Task<Result<PettyCashStatementLineLegacyDto>> RecordPettyCashStatementMovementLegacyAsync(
        RecordPettyCashStatementMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordPettyCashStatementMovementLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashStatementLineLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = new PettyCashStatementMovementRecord
        {
            CompanyId = request.CompanyId,
            PettyCashBoxId = request.PettyCashBoxId,
            PettyCashBoxName = request.PettyCashBoxName.Trim(),
            MovementDateUtc = request.MovementDateUtc,
            MovementStatus = request.MovementStatus.Trim().ToUpperInvariant(),
            Concept = request.Concept.Trim().ToUpperInvariant(),
            RequesterName = request.RequesterName.Trim(),
            BeneficiaryName = request.BeneficiaryName.Trim(),
            ChargeAmount = request.ChargeAmount,
            CreditAmount = request.CreditAmount,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.PettyCashStatementMovementRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        string displayBeneficiary = entity.Concept == "REPOSICION" ? entity.RequesterName : entity.BeneficiaryName;
        return Result<PettyCashStatementLineLegacyDto>.Success(new PettyCashStatementLineLegacyDto(
            entity.Id, entity.MovementDateUtc, entity.MovementStatus, entity.Concept,
            displayBeneficiary, entity.ChargeAmount, entity.CreditAmount,
            entity.ChargeAmount - entity.CreditAmount));
    }

    public async Task<Result<List<UnlinkedAuditedTravelExpenseLegacyDto>>> ListUnlinkedAuditedExpensesLegacyAsync(
        int companyId,
        string? operatorName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<UnlinkedAuditedTravelExpenseLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.UnlinkedAuditedTravelExpenseRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && !x.HasLinkedDeposit);

        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim()));

        var rows = await query.OrderByDescending(x => x.ExpenseDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<UnlinkedAuditedTravelExpenseLegacyDto>>.Success(rows.Select(MapUnlinkedExpenseDto).ToList());
    }

    public async Task<Result<UnlinkedAuditedTravelExpenseLegacyDto>> RecordUnlinkedAuditedExpenseLegacyAsync(
        RecordUnlinkedAuditedExpenseLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordUnlinkedAuditedExpenseLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UnlinkedAuditedTravelExpenseLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = new UnlinkedAuditedTravelExpenseRecord
        {
            CompanyId = request.CompanyId,
            ExpenseFolio = request.ExpenseFolio.Trim().ToUpperInvariant(),
            OperatorName = request.OperatorName.Trim(),
            TripFolio = request.TripFolio.Trim().ToUpperInvariant(),
            ExpenseConcept = request.ExpenseConcept.Trim(),
            AuditedAmount = request.AuditedAmount,
            ExpenseDateUtc = request.ExpenseDateUtc,
            HasLinkedDeposit = request.HasLinkedDeposit,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.UnlinkedAuditedTravelExpenseRecords.Add(entity);
        await _dbContextSaveHelper(ct);
        return Result<UnlinkedAuditedTravelExpenseLegacyDto>.Success(MapUnlinkedExpenseDto(entity));
    }

    public async Task<Result<bool>> DeleteUnlinkedAuditedExpenseLegacyAsync(
        int companyId,
        int expenseId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || expenseId <= 0 || string.IsNullOrWhiteSpace(user))
            return Result<bool>.Failure("CompanyId, ExpenseId y User son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.UnlinkedAuditedTravelExpenseRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == expenseId, ct);

        if (entity == null)
            return Result<bool>.Failure("Registro de gasto no encontrado.", "NOT_FOUND");

        if (entity.HasLinkedDeposit)
            return Result<bool>.Failure("No se puede eliminar un gasto con anticipo depositado vinculado.", "HAS_LINKED_DEPOSIT");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private Task<int> _dbContextSaveHelper(CancellationToken ct) => _context.SaveChangesAsync(ct);

    private static UnlinkedAuditedTravelExpenseLegacyDto MapUnlinkedExpenseDto(UnlinkedAuditedTravelExpenseRecord x)
    {
        return new UnlinkedAuditedTravelExpenseLegacyDto(
            x.Id, x.CompanyId, x.ExpenseFolio, x.OperatorName, x.TripFolio,
            x.ExpenseConcept, x.AuditedAmount, x.ExpenseDateUtc, x.HasLinkedDeposit);
    }
}
