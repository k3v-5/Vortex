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
    public async Task<Result<PettyCashReplenishmentRequestSummaryLegacyDto>> QueryPettyCashReplenishmentRequestsLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? pettyCashBoxName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PettyCashReplenishmentRequestSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var winStart = (startDateUtc ?? DateTime.UtcNow.Date.AddDays(-30)).Date;
        var winEnd = (endDateUtc ?? DateTime.UtcNow.Date).Date;
        if (winStart > winEnd)
            return Result<PettyCashReplenishmentRequestSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var effectiveStatus = string.IsNullOrWhiteSpace(status) ? "COMPROBADO" : status.Trim().ToUpperInvariant();
        var query = _context.PettyCashReplenishmentRequestRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.MovementDateUtc.Date >= winStart && x.MovementDateUtc.Date <= winEnd);

        if (effectiveStatus != "TODOS")
            query = query.Where(x => x.Status == effectiveStatus);

        if (!string.IsNullOrWhiteSpace(pettyCashBoxName))
            query = query.Where(x => x.PettyCashBoxName.Contains(pettyCashBoxName.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.MovementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var dtos = rows.Select(MapReplenishmentReqDto).ToList();
        return Result<PettyCashReplenishmentRequestSummaryLegacyDto>.Success(
            new PettyCashReplenishmentRequestSummaryLegacyDto(winStart, winEnd, dtos.Sum(d => d.VerifiedAmount), dtos));
    }

    public async Task<Result<PettyCashReplenishmentRequestLegacyDto>> SavePettyCashReplenishmentRequestLegacyAsync(
        SavePettyCashReplenishmentRequestLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePettyCashReplenishmentRequestLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashReplenishmentRequestLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.MovementFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var movDate = (request.MovementDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _context.PettyCashReplenishmentRequestRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.MovementFolio == folio, ct);

        if (entity == null)
        {
            entity = new PettyCashReplenishmentRequestRecord
            {
                CompanyId = request.CompanyId,
                MovementFolio = folio,
                PettyCashBoxId = request.PettyCashBoxId,
                PettyCashBoxName = request.PettyCashBoxName.Trim(),
                ApplicantName = request.ApplicantName.Trim(),
                VerifiedAmount = request.VerifiedAmount,
                MovementDateUtc = movDate,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "COMPROBADO" : request.Status.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PettyCashReplenishmentRequestRecords.Add(entity);
        }
        else
        {
            entity.PettyCashBoxId = request.PettyCashBoxId;
            entity.PettyCashBoxName = request.PettyCashBoxName.Trim();
            entity.ApplicantName = request.ApplicantName.Trim();
            entity.VerifiedAmount = request.VerifiedAmount;
            entity.MovementDateUtc = movDate;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<PettyCashReplenishmentRequestLegacyDto>.Success(MapReplenishmentReqDto(entity));
    }

    public async Task<Result<List<PettyCashReplenishmentRequestLegacyDto>>> SubmitPettyCashReplenishmentRequestsLegacyAsync(
        SubmitPettyCashReplenishmentRequestsLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SubmitPettyCashReplenishmentRequestsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<PettyCashReplenishmentRequestLegacyDto>>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.MovementIds.Distinct().ToList();
        var records = await _context.PettyCashReplenishmentRequestRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (records.Count == 0)
            return Result<List<PettyCashReplenishmentRequestLegacyDto>>.Failure("No se encontraron movimientos para solicitar reposición.", "NOT_FOUND");
        if (records.Any(r => r.Status != "COMPROBADO"))
            return Result<List<PettyCashReplenishmentRequestLegacyDto>>.Failure("Solo los movimientos COMPROBADO pueden solicitar reposición.", "INVALID_STATUS_FOR_REQUEST");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var token = $"{actor.ToUpperInvariant()}-{now:ddMMyyHHmmss}";
        var method = request.PaymentMethod.Trim().ToUpperInvariant();

        foreach (var rec in records)
        {
            rec.Status = "SOLICITADO";
            rec.PaymentMethod = method;
            rec.RequestToken = token;
            rec.RequestedBy = actor;
            rec.RequestedAtUtc = now;
            rec.UpdatedAtUtc = now;
            rec.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<PettyCashReplenishmentRequestLegacyDto>>.Success(records.Select(MapReplenishmentReqDto).ToList());
    }

    private static PettyCashReplenishmentRequestLegacyDto MapReplenishmentReqDto(PettyCashReplenishmentRequestRecord e) =>
        new(
            e.Id, e.CompanyId, e.MovementFolio, e.PettyCashBoxId, e.PettyCashBoxName, e.ApplicantName,
            e.VerifiedAmount, e.MovementDateUtc, e.Status, e.PaymentMethod, e.RequestToken,
            e.RequestedBy, e.RequestedAtUtc);
}
