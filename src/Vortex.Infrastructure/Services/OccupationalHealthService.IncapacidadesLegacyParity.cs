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

public partial class OccupationalHealthService
{
    public async Task<Result<IReadOnlyList<OccupationalDisabilityLegacyDto>>> GetDisabilitiesLegacyAsync(
        int companyId,
        int? employeeId,
        string? category,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.OccupationalDisabilityRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == cid && !d.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(d => d.EmployeeId == employeeId.Value);

        var parents = await query.OrderByDescending(d => d.StartDate).ThenByDescending(d => d.Id).ToListAsync(ct);
        var ids = parents.Select(p => p.Id).ToList();
        var exts = await _dbContext.OccupationalDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == cid && !e.IsDeleted && ids.Contains(e.OccupationalDisabilityRecordId))
            .ToDictionaryAsync(e => e.OccupationalDisabilityRecordId, ct);

        IEnumerable<OccupationalDisabilityLegacyDto> items = parents
            .Select(p => MapLegacyDisabilityDto(p, exts.GetValueOrDefault(p.Id), string.Empty));

        if (!string.IsNullOrWhiteSpace(category))
            items = items.Where(i => string.Equals(i.IncidentCategory, category.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            items = items.Where(i =>
                i.EmployeeFullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || i.CauseCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                || i.ImssFolio.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return Result<IReadOnlyList<OccupationalDisabilityLegacyDto>>.Success(items.ToList());
    }

    public async Task<Result<OccupationalDisabilityLegacyDto>> GetDisabilityLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.OccupationalDisabilityRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == cid && !d.IsDeleted, ct);

        if (entity is null)
            return Result<OccupationalDisabilityLegacyDto>.Failure("Registro de incidencia/incapacidad no encontrado.");

        var ext = await _dbContext.OccupationalDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.OccupationalDisabilityRecordId == id && e.CompanyId == cid && !e.IsDeleted, ct);

        return Result<OccupationalDisabilityLegacyDto>.Success(MapLegacyDisabilityDto(entity, ext, string.Empty));
    }

    public async Task<Result<OccupationalDisabilityLegacyDto>> SaveDisabilityLegacyAsync(
        SaveOccupationalDisabilityLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.EmployeeId <= 0)
            return Result<OccupationalDisabilityLegacyDto>.Failure("Trabajador es requerido.");

        if (string.IsNullOrWhiteSpace(request.CauseCode))
            return Result<OccupationalDisabilityLegacyDto>.Failure("Causa es requerido.");

        if (!request.StartDateUtc.HasValue || request.StartDateUtc.Value == default)
            return Result<OccupationalDisabilityLegacyDto>.Failure("Fecha Inicio es requerido.");

        var startDate = DateTime.SpecifyKind(request.StartDateUtc.Value.Date, DateTimeKind.Utc);
        var endDate = request.EndDateUtc.HasValue && request.EndDateUtc.Value != default
            ? DateTime.SpecifyKind(request.EndDateUtc.Value.Date, DateTimeKind.Utc)
            : (request.Days.HasValue && request.Days.Value > 0 ? startDate.AddDays(request.Days.Value - 1) : startDate);

        if (endDate < startDate)
            return Result<OccupationalDisabilityLegacyDto>.Failure("Fecha Fin no puede ser menor a Fecha Inicio.");

        var category = string.IsNullOrWhiteSpace(request.IncidentCategory)
            ? "AUSENCIA"
            : request.IncidentCategory.Trim().ToUpperInvariant();

        DateTime? disStart = request.DisabilityStartDateUtc.HasValue && request.DisabilityStartDateUtc.Value != default
            ? DateTime.SpecifyKind(request.DisabilityStartDateUtc.Value.Date, DateTimeKind.Utc)
            : null;
        DateTime? disEnd = request.DisabilityEndDateUtc.HasValue && request.DisabilityEndDateUtc.Value != default
            ? DateTime.SpecifyKind(request.DisabilityEndDateUtc.Value.Date, DateTimeKind.Utc)
            : null;

        if (category == "INCAPACIDAD" && (!disStart.HasValue || !disEnd.HasValue || disEnd.Value < disStart.Value))
            return Result<OccupationalDisabilityLegacyDto>.Failure("Fecha Inicio y Fin de Incapacidad son requeridos.");

        var cid = request.CompanyId > 0 ? request.CompanyId : 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var daysCount = (int)(endDate - startDate).TotalDays + 1;
        var folio = string.IsNullOrWhiteSpace(request.Folio)
            ? $"INC-{startDate:yyyyMMdd}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 10000:D4}"
            : request.Folio.Trim().ToUpperInvariant();

        OccupationalDisabilityRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.OccupationalDisabilityRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == cid && !d.IsDeleted, ct);
            if (entity is null)
                return Result<OccupationalDisabilityLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        if (entity is null)
        {
            entity = new OccupationalDisabilityRecord
            {
                CompanyId = cid,
                ImssFolio = folio,
                EmployeeId = request.EmployeeId,
                EmployeeFullName = string.IsNullOrWhiteSpace(request.EmployeeFullName) ? $"EMP-{request.EmployeeId}" : request.EmployeeFullName.Trim(),
                DisabilityType = request.IsWorkRisk ? DisabilityType.WorkAccidentST7 : DisabilityType.GeneralIllness,
                StartDate = startDate,
                EndDate = endDate,
                AuthorizedDays = daysCount,
                MedicalDiagnosisCie10 = request.MedicalDiagnosisCie10?.Trim() ?? string.Empty,
                TreatingDoctorName = request.TreatingDoctorName?.Trim() ?? string.Empty,
                ImssClinicNumber = request.ImssClinicNumber?.Trim() ?? string.Empty,
                Status = DisabilityStatus.AuthorizedByHR,
                SubsidyPercentage = request.IsWorkRisk ? 100m : 60m,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.OccupationalDisabilityRecords.Add(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            entity.ImssFolio = folio;
            entity.DisabilityType = request.IsWorkRisk ? DisabilityType.WorkAccidentST7 : DisabilityType.GeneralIllness;
            entity.StartDate = startDate;
            entity.EndDate = endDate;
            entity.AuthorizedDays = daysCount;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        var ext = await _dbContext.OccupationalDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.OccupationalDisabilityRecordId == entity.Id && !e.IsDeleted, ct);

        if (ext is null)
        {
            ext = new OccupationalDisabilityLegacyExtension
            {
                CompanyId = cid,
                OccupationalDisabilityRecordId = entity.Id,
                IncidentCategory = category,
                CauseCode = request.CauseCode.Trim(),
                CauseName = request.CauseName?.Trim() ?? request.CauseCode.Trim(),
                DisabilityTypeSubCode = request.DisabilityTypeSubCode?.Trim() ?? string.Empty,
                ImssInsuranceBranch = request.ImssInsuranceBranch?.Trim() ?? string.Empty,
                IsWorkRisk = request.IsWorkRisk,
                AccumulatedDays = Math.Max(0, request.AccumulatedDays),
                DisabilityStartDateUtc = disStart,
                DisabilityEndDateUtc = disEnd,
                Comments = request.Comments?.Trim() ?? string.Empty,
                LegacyStatus = string.IsNullOrWhiteSpace(request.LegacyStatus) ? "ACTIVO" : request.LegacyStatus.Trim().ToUpperInvariant(),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.OccupationalDisabilityLegacyExtensions.Add(ext);
        }
        else
        {
            ext.IncidentCategory = category;
            ext.CauseCode = request.CauseCode.Trim();
            ext.CauseName = request.CauseName?.Trim() ?? request.CauseCode.Trim();
            ext.DisabilityTypeSubCode = request.DisabilityTypeSubCode?.Trim() ?? string.Empty;
            ext.ImssInsuranceBranch = request.ImssInsuranceBranch?.Trim() ?? string.Empty;
            ext.IsWorkRisk = request.IsWorkRisk;
            ext.AccumulatedDays = Math.Max(0, request.AccumulatedDays);
            ext.DisabilityStartDateUtc = disStart;
            ext.DisabilityEndDateUtc = disEnd;
            ext.Comments = request.Comments?.Trim() ?? string.Empty;
            ext.LegacyStatus = string.IsNullOrWhiteSpace(request.LegacyStatus) ? ext.LegacyStatus : request.LegacyStatus.Trim().ToUpperInvariant();
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<OccupationalDisabilityLegacyDto>.Success(
            MapLegacyDisabilityDto(entity, ext, "El registro se ha guardado correctamente."));
    }

    public async Task<Result<string>> DeleteDisabilityLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.OccupationalDisabilityRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == cid && !d.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Registro de incidencia/incapacidad no encontrado.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.OccupationalDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.OccupationalDisabilityRecordId == id && !e.IsDeleted, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.LegacyStatus = "ELIMINADO";
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro <b></b> fue Eliminado!.");
    }

    private static OccupationalDisabilityLegacyDto MapLegacyDisabilityDto(
        OccupationalDisabilityRecord d,
        OccupationalDisabilityLegacyExtension? ext,
        string message) =>
        new(
            d.Id,
            d.CompanyId,
            d.EmployeeId,
            d.EmployeeFullName,
            ext?.IncidentCategory ?? "INCAPACIDAD",
            ext?.CauseCode ?? d.MedicalDiagnosisCie10,
            ext?.CauseName ?? d.MedicalDiagnosisCie10,
            d.ImssFolio,
            d.StartDate,
            d.EndDate,
            d.AuthorizedDays,
            ext?.Comments ?? string.Empty,
            ext?.LegacyStatus ?? "ACTIVO",
            ext?.DisabilityTypeSubCode ?? string.Empty,
            ext?.DisabilityStartDateUtc,
            ext?.DisabilityEndDateUtc,
            ext?.IsWorkRisk ?? (d.DisabilityType == DisabilityType.WorkAccidentST7),
            ext?.AccumulatedDays ?? 0,
            ext?.ImssInsuranceBranch ?? string.Empty,
            message);
}
