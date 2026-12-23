using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<PettyCashReplenishmentReleaseSummaryLegacyDto>> QueryPettyCashReplenishmentReleasesLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? pettyCashBoxName = null,
        string? userFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PettyCashReplenishmentReleaseSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMovimientoReposicionAut.aspx.cs defaults range to [Today.AddDays(-30), Today].
        var winStart = (startDateUtc ?? DateTime.UtcNow.Date.AddDays(-30)).Date;
        var winEnd = (endDateUtc ?? DateTime.UtcNow.Date).Date;
        if (winStart > winEnd)
            return Result<PettyCashReplenishmentReleaseSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _dbContext.PettyCashReplenishmentReleaseRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.RequestDateUtc.Date >= winStart && x.RequestDateUtc.Date <= winEnd);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(pettyCashBoxName))
            query = query.Where(x => x.PettyCashBoxName.Contains(pettyCashBoxName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(userFilter))
            query = query.Where(x => x.BeneficiaryName.Contains(userFilter.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.RequestDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var dtos = rows.Select(MapReleaseDto).ToList();
        return Result<PettyCashReplenishmentReleaseSummaryLegacyDto>.Success(
            new PettyCashReplenishmentReleaseSummaryLegacyDto(winStart, winEnd, dtos.Sum(d => d.Amount), dtos));
    }

    public async Task<Result<PettyCashReplenishmentReleaseLegacyDto>> SavePettyCashReplenishmentReleaseLegacyAsync(
        SavePettyCashReplenishmentReleaseLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePettyCashReplenishmentReleaseLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PettyCashReplenishmentReleaseLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.ReplenishmentFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var reqDate = (request.RequestDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _dbContext.PettyCashReplenishmentReleaseRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ReplenishmentFolio == folio, ct);

        if (entity == null)
        {
            entity = new PettyCashReplenishmentReleaseRecord
            {
                CompanyId = request.CompanyId,
                ReplenishmentFolio = folio,
                PettyCashBoxName = request.PettyCashBoxName.Trim(),
                BeneficiaryName = request.BeneficiaryName.Trim(),
                Amount = request.Amount,
                RequestDateUtc = reqDate,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PettyCashReplenishmentReleaseRecords.Add(entity);
        }
        else
        {
            entity.PettyCashBoxName = request.PettyCashBoxName.Trim();
            entity.BeneficiaryName = request.BeneficiaryName.Trim();
            entity.Amount = request.Amount;
            entity.RequestDateUtc = reqDate;
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PettyCashReplenishmentReleaseLegacyDto>.Success(MapReleaseDto(entity));
    }

    public async Task<Result<PettyCashReplenishmentReleaseLegacyDto>> DecidePettyCashReplenishmentReleaseLegacyAsync(
        int companyId,
        int recordId,
        bool authorize,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PettyCashReplenishmentReleaseLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.PettyCashReplenishmentReleaseRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PettyCashReplenishmentReleaseLegacyDto>.Failure("No se encontró la reposición.", "NOT_FOUND");

        // Legacy brwMovimientoReposicionAut.aspx.cs allows accept/reject only while Status == "ACTIVO".
        if (entity.Status != "ACTIVO")
            return Result<PettyCashReplenishmentReleaseLegacyDto>.Failure("Solo reposiciones en estatus ACTIVO pueden autorizarse o rechazarse.", "INVALID_STATUS_FOR_AUTH");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = authorize ? "LIBERADO" : "RECHAZADO";
        entity.DecisionBy = actor;
        entity.DecisionAtUtc = now;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PettyCashReplenishmentReleaseLegacyDto>.Success(MapReleaseDto(entity));
    }

    public async Task<Result<PettyCashReplenishmentReleaseLegacyDto>> UnauthorizePettyCashReplenishmentReleaseLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PettyCashReplenishmentReleaseLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.PettyCashReplenishmentReleaseRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PettyCashReplenishmentReleaseLegacyDto>.Failure("No se encontró la reposición.", "NOT_FOUND");

        // Legacy brwMovimientoReposicionAut.aspx.cs allows lnkDesAutorizar only when Status == "LIBERADO".
        if (entity.Status != "LIBERADO")
            return Result<PettyCashReplenishmentReleaseLegacyDto>.Failure("Solo reposiciones en estatus LIBERADO pueden desautorizarse.", "NOT_RELEASED_FOR_UNAUTH");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = "ACTIVO";
        entity.DecisionBy = actor;
        entity.DecisionAtUtc = now;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PettyCashReplenishmentReleaseLegacyDto>.Success(MapReleaseDto(entity));
    }

    private static PettyCashReplenishmentReleaseLegacyDto MapReleaseDto(PettyCashReplenishmentReleaseRecord e) =>
        new(
            e.Id, e.CompanyId, e.ReplenishmentFolio, e.PettyCashBoxName, e.BeneficiaryName,
            e.Amount, e.RequestDateUtc, e.Status, e.DecisionBy, e.DecisionAtUtc,
            e.Status == "ACTIVO", e.Status == "LIBERADO");
}
