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

public partial class BillingAndCfdiService
{
    // =========================================================================
    // L706: brwCasetasCFDI.aspx (TollConcessionCfdiReconciliationRecords)
    // =========================================================================

    public async Task<Result<List<TollConcessionCfdiReconciliationItemLegacyDto>>> GetTollConcessionCfdiReconciliationsAsync(
        int companyId,
        int? tripLogId = null,
        string? fiscalUuid = null,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TollConcessionCfdiReconciliationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (tripLogId.HasValue && tripLogId.Value > 0)
            {
                query = query.Where(x => x.TripLogId == tripLogId.Value);
            }

            if (!string.IsNullOrWhiteSpace(fiscalUuid))
            {
                var term = fiscalUuid.Trim().ToUpperInvariant();
                query = query.Where(x => x.FiscalUuid.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var term = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.ReconciliationStatus.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new TollConcessionCfdiReconciliationItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.TripLogId,
                    x.TollExpenseId,
                    x.CfdiInvoiceId,
                    x.FiscalUuid,
                    x.Series,
                    x.Folio,
                    x.ConcessionaireRfc,
                    x.ExpenseAmount,
                    x.CfdiAmount,
                    x.VarianceAmount,
                    x.TolerancePercentage,
                    x.ReconciliationStatus,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<TollConcessionCfdiReconciliationItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<TollConcessionCfdiReconciliationItemLegacyDto>>.Failure($"Error al consultar conciliaciones CFDI de casetas: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<TollConcessionCfdiReconciliationItemLegacyDto>> LinkTollCfdiExpenseAsync(
        LinkTollCfdiExpenseLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new LinkTollCfdiExpenseLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<TollConcessionCfdiReconciliationItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            decimal variance = Math.Abs(request.ExpenseAmount - request.CfdiAmount);
            decimal tolerancePct = request.ExpenseAmount > 0 ? Math.Round((variance / request.ExpenseAmount) * 100m, 4) : 0m;

            var entity = new TollConcessionCfdiReconciliationRecord
            {
                CompanyId = request.CompanyId,
                TripLogId = request.TripLogId,
                TollExpenseId = request.TollExpenseId,
                CfdiInvoiceId = request.CfdiInvoiceId,
                FiscalUuid = request.FiscalUuid.Trim(),
                Series = request.Series.Trim(),
                Folio = request.Folio.Trim(),
                ConcessionaireRfc = request.ConcessionaireRfc.Trim().ToUpperInvariant(),
                ExpenseAmount = request.ExpenseAmount,
                CfdiAmount = request.CfdiAmount,
                VarianceAmount = variance,
                TolerancePercentage = tolerancePct,
                ReconciliationStatus = "VINCULADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _dbContext.TollConcessionCfdiReconciliationRecords.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new TollConcessionCfdiReconciliationItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.TripLogId,
                entity.TollExpenseId,
                entity.CfdiInvoiceId,
                entity.FiscalUuid,
                entity.Series,
                entity.Folio,
                entity.ConcessionaireRfc,
                entity.ExpenseAmount,
                entity.CfdiAmount,
                entity.VarianceAmount,
                entity.TolerancePercentage,
                entity.ReconciliationStatus,
                entity.Notes,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<TollConcessionCfdiReconciliationItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<TollConcessionCfdiReconciliationItemLegacyDto>.Failure($"Error al vincular gasto de caseta con CFDI: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> DeleteTollCfdiRelationAsync(
        DeleteTollCfdiRelationLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new DeleteTollCfdiRelationLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var record = await _dbContext.TollConcessionCfdiReconciliationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (record == null)
            {
                return Result<bool>.Failure("Relación CFDI-caseta no encontrada.", "NOT_FOUND");
            }

            var now = DateTime.UtcNow;
            if (request.DeleteAllForTrip)
            {
                var allTrip = await _dbContext.TollConcessionCfdiReconciliationRecords
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripLogId == record.TripLogId)
                    .ToListAsync(ct);

                foreach (var item in allTrip)
                {
                    item.IsDeleted = true;
                    item.DeletedAtUtc = now;
                    item.DeletedBy = request.User.Trim();
                    item.ReconciliationStatus = "DESVINCULADO";
                }
            }
            else
            {
                record.IsDeleted = true;
                record.DeletedAtUtc = now;
                record.DeletedBy = request.User.Trim();
                record.ReconciliationStatus = "DESVINCULADO";
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al eliminar relación CFDI-caseta: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
