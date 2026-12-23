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

public partial class TreasuryService
{
    public async Task<Result<List<PettyCashReplenishmentHistoryLegacyDto>>> QueryPettyCashReplenishmentHistoryLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? pettyCashBoxName = null,
        string? userFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PettyCashReplenishmentHistoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var win = ResolvePettyCashWindow(startDateUtc, endDateUtc);
        if (!win.IsSuccess)
            return Result<List<PettyCashReplenishmentHistoryLegacyDto>>.Failure(win.Error!, win.ErrorCode);

        var query = _context.PettyCashReplenishmentHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.MovementDateUtc.Date >= win.Value.Start && x.MovementDateUtc.Date <= win.Value.End);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.ReplenishmentStatus == st);
        }

        if (!string.IsNullOrWhiteSpace(pettyCashBoxName))
            query = query.Where(x => x.PettyCashBoxName.Contains(pettyCashBoxName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(userFilter))
            query = query.Where(x => x.BeneficiaryName.Contains(userFilter.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.MovementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PettyCashReplenishmentHistoryLegacyDto>>.Success(rows.Select(MapReplenishmentHistDto).ToList());
    }

    public async Task<Result<PettyCashReplenishmentHistoryLegacyDto>> SavePettyCashReplenishmentHistoryLegacyAsync(
        SavePettyCashReplenishmentHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePettyCashReplenishmentHistoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashReplenishmentHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.MovementFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var movDate = (request.MovementDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _context.PettyCashReplenishmentHistoryRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.MovementFolio == folio, ct);

        if (entity == null)
        {
            entity = new PettyCashReplenishmentHistoryRecord
            {
                CompanyId = request.CompanyId,
                MovementFolio = folio,
                PettyCashBoxName = request.PettyCashBoxName.Trim(),
                ReplenishmentBatchFolio = request.ReplenishmentBatchFolio.Trim().ToUpperInvariant(),
                BeneficiaryName = request.BeneficiaryName.Trim(),
                Amount = request.Amount,
                MovementDateUtc = movDate,
                ReplenishmentStatus = string.IsNullOrWhiteSpace(request.ReplenishmentStatus) ? "PENDIENTE" : request.ReplenishmentStatus.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashReplenishmentHistoryRecords.Add(entity);
        }
        else
        {
            entity.PettyCashBoxName = request.PettyCashBoxName.Trim();
            entity.ReplenishmentBatchFolio = request.ReplenishmentBatchFolio.Trim().ToUpperInvariant();
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.Amount = request.Amount;
            entity.MovementDateUtc = movDate;
            entity.ReplenishmentStatus = string.IsNullOrWhiteSpace(request.ReplenishmentStatus) ? entity.ReplenishmentStatus : request.ReplenishmentStatus.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashReplenishmentHistoryLegacyDto>.Success(MapReplenishmentHistDto(entity));
    }

    public async Task<Result<PettyCashReplenishmentHistoryLegacyDto>> DecidePettyCashReplenishmentHistoryLegacyAsync(
        int companyId,
        int recordId,
        bool authorize,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PettyCashReplenishmentHistoryLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.PettyCashReplenishmentHistoryRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PettyCashReplenishmentHistoryLegacyDto>.Failure("No se encontró el registro histórico de reposición.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.ReplenishmentStatus = authorize ? "AUTORIZADO" : "RECHAZADO";
        entity.DecisionBy = actor;
        entity.DecisionAtUtc = now;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashReplenishmentHistoryLegacyDto>.Success(MapReplenishmentHistDto(entity));
    }

    public async Task<Result<List<PettyCashReplenishmentQueueLegacyDto>>> QueryPettyCashReplenishmentQueueLegacyAsync(
        int companyId,
        bool withoutReplenishment,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? pettyCashBoxName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PettyCashReplenishmentQueueLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var win = ResolvePettyCashWindow(startDateUtc, endDateUtc);
        if (!win.IsSuccess)
            return Result<List<PettyCashReplenishmentQueueLegacyDto>>.Failure(win.Error!, win.ErrorCode);

        var query = _context.PettyCashReplenishmentQueueRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.AuthorizationStatus == "AUTORIZADO" && !x.IsReplenished && x.MovementDateUtc.Date >= win.Value.Start && x.MovementDateUtc.Date <= win.Value.End);

        if (withoutReplenishment)
            query = query.Where(x => x.ReplenishmentMode == "PENDIENTE" || x.ReplenishmentMode == "SIN_REPOSICION");

        if (!string.IsNullOrWhiteSpace(pettyCashBoxName))
            query = query.Where(x => x.PettyCashBoxName.Contains(pettyCashBoxName.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.MovementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PettyCashReplenishmentQueueLegacyDto>>.Success(rows.Select(MapReplenishmentQueueDto).ToList());
    }

    public async Task<Result<PettyCashReplenishmentQueueLegacyDto>> SavePettyCashReplenishmentQueueLegacyAsync(
        SavePettyCashReplenishmentQueueLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePettyCashReplenishmentQueueLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashReplenishmentQueueLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.MovementFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var movDate = (request.MovementDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _context.PettyCashReplenishmentQueueRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.MovementFolio == folio, ct);

        if (entity == null)
        {
            entity = new PettyCashReplenishmentQueueRecord
            {
                CompanyId = request.CompanyId,
                MovementFolio = folio,
                PettyCashBoxName = request.PettyCashBoxName.Trim(),
                BeneficiaryName = request.BeneficiaryName.Trim(),
                ConceptName = request.ConceptName.Trim(),
                Amount = request.Amount,
                MovementDateUtc = movDate,
                AuthorizationStatus = string.IsNullOrWhiteSpace(request.AuthorizationStatus) ? "AUTORIZADO" : request.AuthorizationStatus.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashReplenishmentQueueRecords.Add(entity);
        }
        else
        {
            entity.PettyCashBoxName = request.PettyCashBoxName.Trim();
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.ConceptName = request.ConceptName.Trim();
            entity.Amount = request.Amount;
            entity.MovementDateUtc = movDate;
            entity.AuthorizationStatus = string.IsNullOrWhiteSpace(request.AuthorizationStatus) ? entity.AuthorizationStatus : request.AuthorizationStatus.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashReplenishmentQueueLegacyDto>.Success(MapReplenishmentQueueDto(entity));
    }

    public async Task<Result<PettyCashReplenishmentBatchResultLegacyDto>> GeneratePettyCashReplenishmentBatchLegacyAsync(
        GeneratePettyCashReplenishmentBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GeneratePettyCashReplenishmentBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashReplenishmentBatchResultLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.MovementIds.Distinct().ToList();
        var records = await _context.PettyCashReplenishmentQueueRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (records.Count == 0)
            return Result<PettyCashReplenishmentBatchResultLegacyDto>.Failure("No se encontraron movimientos seleccionados.", "NOT_FOUND");
        if (records.Any(r => r.AuthorizationStatus != "AUTORIZADO"))
            return Result<PettyCashReplenishmentBatchResultLegacyDto>.Failure("Solo se pueden reponer movimientos autorizados.", "MOVEMENT_NOT_AUTHORIZED");
        if (records.Any(r => r.IsReplenished))
            return Result<PettyCashReplenishmentBatchResultLegacyDto>.Failure("Existen movimientos ya incluidos en otra reposición.", "ALREADY_REPLENISHED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var mode = request.WithoutReplenishment ? "SIN_REPOSICION" : "CON_REPOSICION";
        var prefix = request.WithoutReplenishment ? "CCH-SR" : "CCH-RP";
        var batchFolio = $"{prefix}-{now:yyyyMMddHHmmss}";

        foreach (var rec in records)
        {
            rec.IsReplenished = true;
            rec.ReplenishmentMode = mode;
            rec.ReplenishmentBatchFolio = batchFolio;
            rec.ReplenishedBy = actor;
            rec.ReplenishedAtUtc = now;
            rec.UpdatedAtUtc = now;
            rec.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        var dtos = records.Select(MapReplenishmentQueueDto).ToList();
        return Result<PettyCashReplenishmentBatchResultLegacyDto>.Success(
            new PettyCashReplenishmentBatchResultLegacyDto(batchFolio, mode, dtos.Count, dtos.Sum(d => d.Amount), dtos));
    }

    private static PettyCashReplenishmentHistoryLegacyDto MapReplenishmentHistDto(PettyCashReplenishmentHistoryRecord e) =>
        new(
            e.Id, e.CompanyId, e.MovementFolio, e.PettyCashBoxName, e.ReplenishmentBatchFolio,
            e.BeneficiaryName, e.Amount, e.MovementDateUtc, e.ReplenishmentStatus, e.DecisionBy, e.DecisionAtUtc);

    private static PettyCashReplenishmentQueueLegacyDto MapReplenishmentQueueDto(PettyCashReplenishmentQueueRecord e) =>
        new(
            e.Id, e.CompanyId, e.MovementFolio, e.PettyCashBoxName, e.BeneficiaryName, e.ConceptName,
            e.Amount, e.MovementDateUtc, e.AuthorizationStatus, e.IsReplenished, e.ReplenishmentMode,
            e.ReplenishmentBatchFolio, e.ReplenishedBy, e.ReplenishedAtUtc);
}
