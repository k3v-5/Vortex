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

public partial class CorporateGovernanceService
{
    public async Task<Result<PersonnelRequisitionLegacyCatalogsDto>> GetPersonnelRequisitionCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PersonnelRequisitionLegacyCatalogsDto>.Failure("Empresa requerida.");

        var departments = await _dbContext.CorporateDepartments.IgnoreQueryFilters().AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId)
            .OrderBy(d => d.Name)
            .Select(d => new AutomaticReportCatalogItemDto(d.Id.ToString(), d.Name))
            .ToListAsync(ct);

        var bosses = await _dbContext.Employees.IgnoreQueryFilters().AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == companyId)
            .OrderBy(e => e.FullName)
            .Take(200)
            .Select(e => new AutomaticReportCatalogItemDto(e.Id.ToString(), e.FullName))
            .ToListAsync(ct);

        var positions = await _dbContext.CorporateJobPositions.IgnoreQueryFilters().AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId)
            .OrderBy(p => p.Title)
            .Select(p => new AutomaticReportCatalogItemDto(p.Id.ToString(), p.Title))
            .ToListAsync(ct);

        var bases = await _dbContext.OperatingBases.IgnoreQueryFilters().AsNoTracking()
            .Where(b => !b.IsDeleted && b.CompanyId == companyId)
            .OrderBy(b => b.Name)
            .Select(b => new AutomaticReportCatalogItemDto(b.Id.ToString(), b.Name))
            .ToListAsync(ct);

        var workerTypes = new[]
        {
            new AutomaticReportCatalogItemDto("1", "OPERATIVO"),
            new AutomaticReportCatalogItemDto("2", "ADMINISTRATIVO")
        };

        return Result<PersonnelRequisitionLegacyCatalogsDto>.Success(
            new PersonnelRequisitionLegacyCatalogsDto(departments, bosses, positions, workerTypes, bases));
    }

    public async Task<Result<PersonnelRequisitionLegacyDto>> GetPersonnelRequisitionLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PersonnelRequisitionLegacyDto>.Failure("Empresa requerida.");

        var req = await _dbContext.PersonnelRequisitions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);
        if (req is null)
            return Result<PersonnelRequisitionLegacyDto>.Failure("Requisición de personal no encontrada.");

        var ext = await _dbContext.PersonnelRequisitionLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.PersonnelRequisitionId == req.Id, ct);

        return Result<PersonnelRequisitionLegacyDto>.Success(MapPersonnelRequisitionDto(req, ext, string.Empty));
    }

    public async Task<Result<PersonnelRequisitionLegacyDto>> SavePersonnelRequisitionLegacyAsync(
        int companyId,
        SavePersonnelRequisitionLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PersonnelRequisitionLegacyDto>.Failure("Empresa requerida.");
        if (request.DepartmentId <= 0 || request.JobPositionId <= 0 || request.BaseId <= 0)
            return Result<PersonnelRequisitionLegacyDto>.Failure("Departamento, puesto y base son obligatorios.");
        if (request.MaxSalaryMxn < request.MinSalaryMxn)
            return Result<PersonnelRequisitionLegacyDto>.Failure("El salario máximo no puede ser menor al mínimo.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var isUpdate = request.Id.HasValue && request.Id.Value > 0;
        PersonnelRequisition? entity;

        if (isUpdate)
        {
            entity = await _dbContext.PersonnelRequisitions.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.Id!.Value, ct);
            if (entity is null)
                return Result<PersonnelRequisitionLegacyDto>.Failure("Requisición de personal no encontrada.");
        }
        else
        {
            entity = new PersonnelRequisition
            {
                CompanyId = companyId,
                Folio = $"RP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.PersonnelRequisitions.Add(entity);
        }

        entity.DepartmentId = request.DepartmentId;
        entity.JobPositionId = request.JobPositionId;
        entity.BaseId = request.BaseId;
        entity.DirectBossName = (request.DirectBossName ?? string.Empty).Trim().ToUpperInvariant();
        entity.PositionsRequestedCount = Math.Max(1, request.PositionsRequestedCount);
        entity.ContractType = request.IsHonorarium ? "HONORARIOS"
            : request.IsTemporary ? "TEMPORAL"
            : request.IsFixedTerm ? "POR_TIEMPO"
            : "PERMANENTE";
        entity.RequisitionReason = (request.RequisitionReason ?? (request.IsReplacement ? "REPOSICION" : "NUEVA_CREACION")).Trim().ToUpperInvariant();
        entity.MinOfferedSalaryMxn = request.MinSalaryMxn;
        entity.MaxOfferedSalaryMxn = request.MaxSalaryMxn;
        entity.RequestedByName = (request.RequestedByName ?? actor).Trim().ToUpperInvariant();
        entity.HrApproverName = request.HrApproverName?.Trim().ToUpperInvariant();
        entity.DirectorApproverName = request.DirectorApproverName?.Trim().ToUpperInvariant();
        entity.InternalCandidatePreferred = request.InternalCandidatePreferred;
        entity.Notes = (request.Observations ?? string.Empty).Trim().ToUpperInvariant();
        entity.Status = request.IsRequisitionCancelled ? "CANCELADA"
            : request.IsCandidateHired ? "CUBIERTA"
            : entity.Status == "CANCELADA" ? "PENDIENTE" : entity.Status;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.PersonnelRequisitionLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.PersonnelRequisitionId == entity.Id, ct);
        if (ext is null)
        {
            ext = new PersonnelRequisitionLegacyExtension
            {
                CompanyId = companyId,
                PersonnelRequisitionId = entity.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.PersonnelRequisitionLegacyExtensions.Add(ext);
        }

        ext.JobPositionTypeId = request.JobPositionTypeId;
        ext.DirectBossEmployeeId = request.DirectBossEmployeeId;
        ext.DurationMonths = request.DurationMonths;
        ext.CandidateReason = (request.CandidateReason ?? string.Empty).Trim().ToUpperInvariant();
        ext.IsTemporary = request.IsTemporary;
        ext.IsFixedTerm = request.IsFixedTerm;
        ext.IsHonorarium = request.IsHonorarium;
        ext.IsReplacement = request.IsReplacement;
        ext.IsPermanent = request.IsPermanent;
        ext.IsNewlyCreated = request.IsNewlyCreated;
        ext.IsCandidateHired = request.IsCandidateHired;
        ext.IsRequisitionCancelled = request.IsRequisitionCancelled;
        ext.Status = entity.Status;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var msg = isUpdate ? $"Requisición Actualizada {entity.Id}" : $"Requisición Guardada {entity.Id}";
        return Result<PersonnelRequisitionLegacyDto>.Success(MapPersonnelRequisitionDto(entity, ext, msg));
    }

    public async Task<Result<string>> DeletePersonnelRequisitionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var entity = await _dbContext.PersonnelRequisitions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);
        if (entity is null)
            return Result<string>.Failure("Requisición de personal no encontrada.");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADA";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;

        var ext = await _dbContext.PersonnelRequisitionLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.PersonnelRequisitionId == id, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Se elimino la requisición {id}");
    }

    private static PersonnelRequisitionLegacyDto MapPersonnelRequisitionDto(
        PersonnelRequisition req,
        PersonnelRequisitionLegacyExtension? ext,
        string message) =>
        new(
            req.Id,
            req.CompanyId,
            req.Folio,
            req.DepartmentId,
            req.JobPositionId,
            ext?.JobPositionTypeId ?? 0,
            ext?.DirectBossEmployeeId ?? 0,
            req.DirectBossName,
            req.BaseId,
            ext?.DurationMonths ?? 0,
            req.RequisitionReason,
            ext?.CandidateReason ?? string.Empty,
            req.Notes,
            req.RequestedByName,
            req.HrApproverName,
            req.DirectorApproverName,
            req.MinOfferedSalaryMxn,
            req.MaxOfferedSalaryMxn,
            ext?.IsNewlyCreated ?? true,
            ext?.IsPermanent ?? true,
            ext?.IsReplacement ?? false,
            ext?.IsHonorarium ?? false,
            ext?.IsTemporary ?? false,
            ext?.IsFixedTerm ?? false,
            req.InternalCandidatePreferred,
            ext?.IsCandidateHired ?? false,
            ext?.IsRequisitionCancelled ?? false,
            req.Status,
            message);
}
