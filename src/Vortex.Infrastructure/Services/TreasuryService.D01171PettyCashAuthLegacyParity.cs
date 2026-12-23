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
    private static Result<(DateTime Start, DateTime End)> ResolvePettyCashWindow(DateTime? startDateUtc, DateTime? endDateUtc)
    {
        var winStart = (startDateUtc ?? DateTime.UtcNow.Date.AddDays(-30)).Date;
        var winEnd = (endDateUtc ?? DateTime.UtcNow.Date).Date;
        return winStart > winEnd
            ? Result<(DateTime, DateTime)>.Failure("La fecha inicial no puede superar a la fecha final.", "INVALID_DATE_RANGE")
            : Result<(DateTime, DateTime)>.Success((winStart, winEnd));
    }

    public async Task<Result<List<PettyCashMovementAuthLegacyDto>>> QueryPettyCashAuthMovementsLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? pettyCashBoxName = null,
        string? userFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PettyCashMovementAuthLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var win = ResolvePettyCashWindow(startDateUtc, endDateUtc);
        if (!win.IsSuccess)
            return Result<List<PettyCashMovementAuthLegacyDto>>.Failure(win.Error!, win.ErrorCode);

        var query = _context.PettyCashMovementAuthRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.MovementDateUtc.Date >= win.Value.Start && x.MovementDateUtc.Date <= win.Value.End);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(pettyCashBoxName))
            query = query.Where(x => x.PettyCashBoxName.Contains(pettyCashBoxName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(userFilter))
            query = query.Where(x => x.ApplicantName.Contains(userFilter.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.MovementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PettyCashMovementAuthLegacyDto>>.Success(rows.Select(MapPettyCashAuthDto).ToList());
    }

    public async Task<Result<PettyCashMovementAuthLegacyDto>> SavePettyCashAuthMovementLegacyAsync(
        SavePettyCashMovementAuthLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePettyCashMovementAuthLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashMovementAuthLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.MovementFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var movDate = (request.MovementDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _context.PettyCashMovementAuthRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.MovementFolio == folio, ct);

        if (entity == null)
        {
            entity = new PettyCashMovementAuthRecord
            {
                CompanyId = request.CompanyId,
                MovementFolio = folio,
                PettyCashBoxName = request.PettyCashBoxName.Trim(),
                ApplicantName = request.ApplicantName.Trim(),
                ConceptName = request.ConceptName.Trim(),
                Amount = request.Amount,
                MovementDateUtc = movDate,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "PENDIENTE" : request.Status.Trim().ToUpperInvariant(),
                Observations = request.Observations.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashMovementAuthRecords.Add(entity);
        }
        else
        {
            if (entity.Status == "AUTORIZADO")
                return Result<PettyCashMovementAuthLegacyDto>.Failure("Un movimiento ya autorizado no puede editarse.", "ALREADY_AUTHORIZED");

            entity.PettyCashBoxName = request.PettyCashBoxName.Trim();
            entity.ApplicantName = request.ApplicantName.Trim();
            entity.ConceptName = request.ConceptName.Trim();
            entity.Amount = request.Amount;
            entity.MovementDateUtc = movDate;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim().ToUpperInvariant();
            entity.Observations = request.Observations.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashMovementAuthLegacyDto>.Success(MapPettyCashAuthDto(entity));
    }

    public async Task<Result<List<PettyCashMovementAuthLegacyDto>>> ProcessPettyCashAuthDecisionLegacyAsync(
        BatchPettyCashDecisionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new BatchPettyCashDecisionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<PettyCashMovementAuthLegacyDto>>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.MovementIds.Distinct().ToList();
        var records = await _context.PettyCashMovementAuthRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (records.Count == 0)
            return Result<List<PettyCashMovementAuthLegacyDto>>.Failure("No se encontraron movimientos para procesar.", "NOT_FOUND");

        // Legacy brwMovimientoCajaChicaAut.aspx.cs hides authorize/reject actions once Status == "AUTORIZADO".
        if (records.Any(r => r.Status == "AUTORIZADO"))
            return Result<List<PettyCashMovementAuthLegacyDto>>.Failure("Existen movimientos ya autorizados en la selección.", "ALREADY_AUTHORIZED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var nextStatus = request.Authorize ? "AUTORIZADO" : "RECHAZADO";

        foreach (var rec in records)
        {
            rec.Status = nextStatus;
            rec.DecisionBy = actor;
            rec.DecisionAtUtc = now;
            rec.UpdatedAtUtc = now;
            rec.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<PettyCashMovementAuthLegacyDto>>.Success(records.Select(MapPettyCashAuthDto).ToList());
    }

    public async Task<Result<bool>> DeletePettyCashAuthMovementLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<bool>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.PettyCashMovementAuthRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<bool>.Failure("No se encontró el movimiento para eliminar.", "NOT_FOUND");
        if (entity.Status == "AUTORIZADO")
            return Result<bool>.Failure("No se puede eliminar un movimiento autorizado.", "CANNOT_DELETE_AUTHORIZED_MOVEMENT");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static PettyCashMovementAuthLegacyDto MapPettyCashAuthDto(PettyCashMovementAuthRecord e) =>
        new(
            e.Id, e.CompanyId, e.MovementFolio, e.PettyCashBoxName, e.ApplicantName, e.ConceptName,
            e.Amount, e.MovementDateUtc, e.Status, e.Observations, e.DecisionBy, e.DecisionAtUtc,
            e.Status != "AUTORIZADO");
}
