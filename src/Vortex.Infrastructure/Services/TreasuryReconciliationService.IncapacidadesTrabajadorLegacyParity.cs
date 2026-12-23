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

public partial class TreasuryReconciliationService
{
    public async Task<Result<IReadOnlyList<WorkerDisabilityLegacyDto>>> GetWorkerDisabilitiesLegacyAsync(
        int companyId,
        int? employeeId,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.WorkerMedicalDisabilities
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == cid && !d.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(d => d.EmployeeId == employeeId.Value);

        var parents = await query.OrderByDescending(d => d.StartDate).ThenByDescending(d => d.Id).ToListAsync(ct);
        var ids = parents.Select(p => p.Id).ToList();
        var exts = await _dbContext.WorkerDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == cid && !e.IsDeleted && ids.Contains(e.WorkerMedicalDisabilityId))
            .ToDictionaryAsync(e => e.WorkerMedicalDisabilityId, ct);

        IEnumerable<WorkerDisabilityLegacyDto> items = parents
            .Select(p => MapWorkerDisabilityLegacyDto(p, exts.GetValueOrDefault(p.Id), string.Empty));

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            items = items.Where(i =>
                i.EmployeeName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || i.CauseCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                || i.Folio.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return Result<IReadOnlyList<WorkerDisabilityLegacyDto>>.Success(items.ToList());
    }

    public async Task<Result<WorkerDisabilityLegacyDto>> GetWorkerDisabilityLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.WorkerMedicalDisabilities
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == cid && !d.IsDeleted, ct);

        if (entity is null)
            return Result<WorkerDisabilityLegacyDto>.Failure("No se encontró la incidencia del trabajador.");

        var ext = await _dbContext.WorkerDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.WorkerMedicalDisabilityId == id && e.CompanyId == cid && !e.IsDeleted, ct);

        return Result<WorkerDisabilityLegacyDto>.Success(MapWorkerDisabilityLegacyDto(entity, ext, string.Empty));
    }

    public async Task<Result<WorkerDisabilityLegacyDto>> SaveWorkerDisabilityLegacyAsync(
        int companyId,
        SaveWorkerDisabilityLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.EmployeeId <= 0)
            return Result<WorkerDisabilityLegacyDto>.Failure("Nombre es requerido.");

        if (string.IsNullOrWhiteSpace(request.CauseCode) || request.CauseCode.Trim() == "0" || string.Equals(request.CauseCode.Trim(), "SELECCIONE", StringComparison.OrdinalIgnoreCase))
            return Result<WorkerDisabilityLegacyDto>.Failure("¡Debe Seleccionar un Tipo de Incidencia!");

        if (!request.StartDateUtc.HasValue || request.StartDateUtc.Value == default)
            return Result<WorkerDisabilityLegacyDto>.Failure("Fecha Inicio es requerido.");

        var cid = companyId > 0 ? companyId : 1;
        var startDate = DateTime.SpecifyKind(request.StartDateUtc.Value.Date, DateTimeKind.Utc);
        var endDate = request.EndDateUtc.HasValue && request.EndDateUtc.Value != default
            ? DateTime.SpecifyKind(request.EndDateUtc.Value.Date, DateTimeKind.Utc)
            : (request.Days.HasValue && request.Days.Value > 0 ? startDate.AddDays(request.Days.Value - 1) : startDate);

        if (endDate < startDate)
            return Result<WorkerDisabilityLegacyDto>.Failure("Fecha Fin no puede ser menor a Fecha Inicio.");

        var excludeId = request.Id ?? 0;
        var overlapExists = await _dbContext.WorkerMedicalDisabilities
            .IgnoreQueryFilters()
            .AnyAsync(
                d => d.CompanyId == cid
                    && !d.IsDeleted
                    && d.Id != excludeId
                    && d.EmployeeId == request.EmployeeId
                    && d.StartDate <= endDate
                    && d.EndDate >= startDate,
                ct);

        if (overlapExists)
            return Result<WorkerDisabilityLegacyDto>.Failure(
                "Ya existe una incidencia en ese rango de Fechas. Favor de Eliminarla.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var daysAuthorized = (int)(endDate - startDate).TotalDays + 1;
        var isNew = !request.Id.HasValue || request.Id.Value <= 0;
        var folio = string.IsNullOrWhiteSpace(request.Folio)
            ? $"TRA-{startDate:yyyyMMdd}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 10000:D4}"
            : request.Folio.Trim().ToUpperInvariant();

        var riskBranch = ResolveRiskBranch(request.RamoSeguroSat, request.IsWorkRisk, request.IsMaternityControl);
        var certStatus = ResolveCertificateStatus(request.TipoIncapacidadSat, request.TipoIncapacidadStage);
        var subsidyPct = riskBranch is DisabilityRiskBranchType.RiesgoTrabajoAccidente or DisabilityRiskBranchType.RiesgoTrabajoTrayecto or DisabilityRiskBranchType.MaternidadPrenatal or DisabilityRiskBranchType.MaternidadPostnatal
            ? 100m
            : 60m;

        WorkerMedicalDisability? entity = null;
        if (!isNew)
        {
            entity = await _dbContext.WorkerMedicalDisabilities
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.Id == request.Id!.Value && d.CompanyId == cid && !d.IsDeleted, ct);
            if (entity is null)
                return Result<WorkerDisabilityLegacyDto>.Failure("No se encontró la incidencia para actualizar.");
        }

        if (entity is null)
        {
            entity = new WorkerMedicalDisability
            {
                CompanyId = cid,
                CertificateFolioImss = folio,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber?.Trim() ?? string.Empty,
                EmployeeName = string.IsNullOrWhiteSpace(request.EmployeeName) ? $"EMP-{request.EmployeeId}" : request.EmployeeName.Trim(),
                Nss = request.Nss?.Trim() ?? string.Empty,
                RiskBranch = riskBranch,
                CertificateStatus = certStatus,
                StartDate = startDate,
                EndDate = endDate,
                DaysAuthorized = daysAuthorized,
                SubsidyPercentage = subsidyPct,
                BaseDailySalary = Math.Max(0m, request.BaseDailySalary),
                TotalEstimatedSubsidyAmount = Math.Round(Math.Max(0m, request.BaseDailySalary) * daysAuthorized * (subsidyPct / 100m), 2, MidpointRounding.AwayFromZero),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.WorkerMedicalDisabilities.Add(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            entity.CertificateFolioImss = folio;
            entity.RiskBranch = riskBranch;
            entity.CertificateStatus = certStatus;
            entity.StartDate = startDate;
            entity.EndDate = endDate;
            entity.DaysAuthorized = daysAuthorized;
            entity.SubsidyPercentage = subsidyPct;
            entity.BaseDailySalary = Math.Max(0m, request.BaseDailySalary);
            entity.TotalEstimatedSubsidyAmount = Math.Round(entity.BaseDailySalary * daysAuthorized * (subsidyPct / 100m), 2, MidpointRounding.AwayFromZero);
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        var ext = await _dbContext.WorkerDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.WorkerMedicalDisabilityId == entity.Id && !e.IsDeleted, ct);

        if (ext is null)
        {
            ext = new WorkerDisabilityLegacyExtension
            {
                CompanyId = cid,
                WorkerMedicalDisabilityId = entity.Id,
                CauseCode = request.CauseCode.Trim(),
                CauseName = request.CauseName?.Trim() ?? request.CauseCode.Trim(),
                RamoSeguroSat = request.RamoSeguroSat?.Trim() ?? string.Empty,
                TipoIncapacidadSat = request.TipoIncapacidadSat?.Trim() ?? string.Empty,
                MotivoCode = request.MotivoCode?.Trim() ?? string.Empty,
                TipoIncapacidadStage = request.TipoIncapacidadStage?.Trim() ?? string.Empty,
                IsWorkRisk = request.IsWorkRisk,
                IsMaternityControl = request.IsMaternityControl,
                AccumulatedDays = Math.Max(0, request.AccumulatedDays),
                Comments = request.Comments?.Trim() ?? string.Empty,
                AuthorizationStatus = "PENDIENTE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.WorkerDisabilityLegacyExtensions.Add(ext);
        }
        else
        {
            ext.CauseCode = request.CauseCode.Trim();
            ext.CauseName = request.CauseName?.Trim() ?? request.CauseCode.Trim();
            ext.RamoSeguroSat = request.RamoSeguroSat?.Trim() ?? string.Empty;
            ext.TipoIncapacidadSat = request.TipoIncapacidadSat?.Trim() ?? string.Empty;
            ext.MotivoCode = request.MotivoCode?.Trim() ?? string.Empty;
            ext.TipoIncapacidadStage = request.TipoIncapacidadStage?.Trim() ?? string.Empty;
            ext.IsWorkRisk = request.IsWorkRisk;
            ext.IsMaternityControl = request.IsMaternityControl;
            ext.AccumulatedDays = Math.Max(0, request.AccumulatedDays);
            ext.Comments = request.Comments?.Trim() ?? string.Empty;
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        var message = isNew ? "El registro fue Agregado!." : "El registro fue Actualizado!.";
        return Result<WorkerDisabilityLegacyDto>.Success(MapWorkerDisabilityLegacyDto(entity, ext, message));
    }

    public async Task<Result<WorkerDisabilityLegacyDto>> AuthorizeWorkerDisabilityLegacyAsync(
        int companyId,
        int id,
        bool authorize,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.WorkerMedicalDisabilities
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == cid && !d.IsDeleted, ct);

        if (entity is null)
            return Result<WorkerDisabilityLegacyDto>.Failure("No se encontró la incidencia del trabajador.");

        var ext = await _dbContext.WorkerDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.WorkerMedicalDisabilityId == id && e.CompanyId == cid && !e.IsDeleted, ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        if (ext is null)
        {
            ext = new WorkerDisabilityLegacyExtension
            {
                CompanyId = cid,
                WorkerMedicalDisabilityId = id,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.WorkerDisabilityLegacyExtensions.Add(ext);
        }

        ext.AuthorizationStatus = authorize ? "AUTORIZADO" : "DESAUTORIZADO";
        ext.AuthorizedAtUtc = authorize ? now : null;
        ext.AuthorizedBy = authorize ? actor : null;
        ext.UpdatedAtUtc = now;
        ext.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkerDisabilityLegacyDto>.Success(MapWorkerDisabilityLegacyDto(entity, ext, "El registro fue Actualizado!."));
    }

    public async Task<Result<string>> DeleteWorkerDisabilityLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.WorkerMedicalDisabilities
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == cid && !d.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("No se encontró la incidencia del trabajador.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.WorkerDisabilityLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.WorkerMedicalDisabilityId == id && !e.IsDeleted, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.AuthorizationStatus = "CANCELADO";
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue Eliminado!.");
    }

    private static DisabilityRiskBranchType ResolveRiskBranch(string? ramo, bool isWorkRisk, bool isMaternity)
    {
        if (isMaternity || (ramo?.Contains("MATER", StringComparison.OrdinalIgnoreCase) ?? false))
            return DisabilityRiskBranchType.MaternidadPrenatal;
        if (isWorkRisk || (ramo?.Contains("RIESGO", StringComparison.OrdinalIgnoreCase) ?? false))
            return DisabilityRiskBranchType.RiesgoTrabajoAccidente;
        return DisabilityRiskBranchType.EnfermedadGeneral;
    }

    private static DisabilityCertificateStatus ResolveCertificateStatus(string? satType, string? stage)
    {
        var candidate = !string.IsNullOrWhiteSpace(satType) ? satType : stage ?? string.Empty;
        if (candidate.Contains("SUBSECUENTE", StringComparison.OrdinalIgnoreCase))
            return DisabilityCertificateStatus.Subsecuente;
        if (candidate.Contains("ALTA", StringComparison.OrdinalIgnoreCase) || candidate.Contains("TERMINO", StringComparison.OrdinalIgnoreCase))
            return DisabilityCertificateStatus.AltaMedica;
        return DisabilityCertificateStatus.Inicial;
    }

    private static WorkerDisabilityLegacyDto MapWorkerDisabilityLegacyDto(
        WorkerMedicalDisability d,
        WorkerDisabilityLegacyExtension? ext,
        string message)
    {
        var status = ext?.AuthorizationStatus ?? "PENDIENTE";
        var isAuthorized = string.Equals(status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase);
        return new(
            d.Id,
            d.CompanyId,
            d.EmployeeId,
            d.EmployeeName,
            ext?.CauseCode ?? string.Empty,
            ext?.CauseName ?? string.Empty,
            ext?.RamoSeguroSat ?? d.RiskBranch.ToString(),
            ext?.TipoIncapacidadSat ?? d.CertificateStatus.ToString(),
            ext?.IsWorkRisk ?? (d.RiskBranch == DisabilityRiskBranchType.RiesgoTrabajoAccidente),
            ext?.IsMaternityControl ?? (d.RiskBranch is DisabilityRiskBranchType.MaternidadPrenatal or DisabilityRiskBranchType.MaternidadPostnatal),
            ext?.AccumulatedDays ?? 0,
            ext?.MotivoCode ?? string.Empty,
            ext?.TipoIncapacidadStage ?? string.Empty,
            d.CertificateFolioImss,
            d.StartDate,
            d.EndDate,
            d.DaysAuthorized,
            ext?.Comments ?? string.Empty,
            status,
            ext?.AuthorizedAtUtc,
            !isAuthorized,
            isAuthorized,
            true,
            message);
    }
}
