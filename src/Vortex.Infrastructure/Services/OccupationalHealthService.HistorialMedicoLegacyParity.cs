using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthService
{
    private const string SummaryReportToken = "QrHistorialMedico.rpt";
    private const string PrescriptionReportToken = "QrHistorialMedicoReceta.rpt";

    private static readonly Regex Time24HourRegex = new(
        @"^([0-1][0-9]|[2][0-3]):([0-5][0-9])$",
        RegexOptions.Compiled);

    public async Task<Result<IReadOnlyList<EmployeeMedicalHistoryLegacyDto>>> GetMedicalHistoriesLegacyAsync(
        int companyId,
        int? employeeId,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.EmployeeMedicalHistories
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(h => h.Details)
            .Where(h => h.CompanyId == cid && !h.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(h => h.EmployeeId == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(h =>
                h.EmployeeName.ToLower().Contains(term)
                || h.Religion.ToLower().Contains(term)
                || h.Notes.ToLower().Contains(term));
        }

        var list = await query
            .OrderByDescending(h => h.ElaborationDateUtc)
            .ThenByDescending(h => h.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<EmployeeMedicalHistoryLegacyDto>>.Success(list.Select(MapHistoryDto).ToList());
    }

    public async Task<Result<EmployeeMedicalHistoryLegacyDto>> GetMedicalHistoryLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.EmployeeMedicalHistories
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(h => h.Details)
            .FirstOrDefaultAsync(h => h.Id == id && h.CompanyId == cid && !h.IsDeleted, ct);

        if (entity is null)
            return Result<EmployeeMedicalHistoryLegacyDto>.Failure("Historial médico no encontrado.");

        return Result<EmployeeMedicalHistoryLegacyDto>.Success(MapHistoryDto(entity));
    }

    public async Task<Result<EmployeeMedicalHistorySaveResponseDto>> SaveMedicalHistoryLegacyAsync(
        SaveEmployeeMedicalHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.EmployeeId <= 0)
            return Result<EmployeeMedicalHistorySaveResponseDto>.Failure("El Operador es requerido");

        if (!request.ElaborationDateUtc.HasValue || request.ElaborationDateUtc.Value == default)
            return Result<EmployeeMedicalHistorySaveResponseDto>.Failure("Fecha Elaboracion es requerido");

        if (string.IsNullOrWhiteSpace(request.ElaborationTime))
            return Result<EmployeeMedicalHistorySaveResponseDto>.Failure("Hora de Elaboracion es Requerida.");

        var normalizedTime = request.ElaborationTime.Trim();
        if (!Time24HourRegex.IsMatch(normalizedTime))
            return Result<EmployeeMedicalHistorySaveResponseDto>.Failure("Hora Invalida.");

        var normalizedSex = NormalizeSex(request.Sex);
        if (normalizedSex is null)
            return Result<EmployeeMedicalHistorySaveResponseDto>.Failure("Sexo es requerido");

        if (string.IsNullOrWhiteSpace(request.Religion))
            return Result<EmployeeMedicalHistorySaveResponseDto>.Failure("Religion es requerido");

        var cid = request.CompanyId > 0 ? request.CompanyId : 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        EmployeeMedicalHistoryRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.EmployeeMedicalHistories
                .IgnoreQueryFilters()
                .Include(h => h.Details)
                .FirstOrDefaultAsync(h => h.Id == request.Id.Value && h.CompanyId == cid && !h.IsDeleted, ct);
        }

        if (entity is null)
        {
            entity = new EmployeeMedicalHistoryRecord
            {
                CompanyId = cid,
                EmployeeId = request.EmployeeId,
                EmployeeName = string.IsNullOrWhiteSpace(request.EmployeeName)
                    ? $"OPERADOR-{request.EmployeeId}"
                    : request.EmployeeName.Trim(),
                ElaborationDateUtc = DateTime.SpecifyKind(request.ElaborationDateUtc.Value, DateTimeKind.Utc),
                ElaborationTime = normalizedTime,
                Sex = normalizedSex,
                Religion = request.Religion.Trim().ToUpperInvariant(),
                Notes = request.Notes?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.EmployeeMedicalHistories.Add(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            foreach (var existingDetail in entity.Details.Where(d => !d.IsDeleted))
            {
                existingDetail.IsDeleted = true;
                existingDetail.DeletedAtUtc = now;
                existingDetail.DeletedBy = actor;
            }

            entity.EmployeeId = request.EmployeeId;
            if (!string.IsNullOrWhiteSpace(request.EmployeeName))
                entity.EmployeeName = request.EmployeeName.Trim();
            entity.ElaborationDateUtc = DateTime.SpecifyKind(request.ElaborationDateUtc.Value, DateTimeKind.Utc);
            entity.ElaborationTime = normalizedTime;
            entity.Sex = normalizedSex;
            entity.Religion = request.Religion.Trim().ToUpperInvariant();
            entity.Notes = request.Notes?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        if (request.Details is not null && request.Details.Count > 0)
        {
            var detailEntities = request.Details.Select(d => new EmployeeMedicalHistoryDetailItem
            {
                CompanyId = cid,
                MedicalHistoryId = entity.Id,
                MedicalTypeId = d.MedicalTypeId,
                MedicalSubTypeId = d.MedicalSubTypeId,
                TypeName = d.TypeName?.Trim() ?? string.Empty,
                SubTypeName = d.SubTypeName?.Trim() ?? string.Empty,
                IsReviewed = d.IsReviewed,
                Observations = d.Observations?.Trim() ?? string.Empty,
                CreatedAtUtc = now,
                CreatedBy = actor
            }).ToList();

            _dbContext.EmployeeMedicalHistoryDetails.AddRange(detailEntities);
        }

        await _dbContext.SaveChangesAsync(ct);
        await _dbContext.Entry(entity).Collection(h => h.Details).LoadAsync(ct);

        var dto = MapHistoryDto(entity);
        return Result<EmployeeMedicalHistorySaveResponseDto>.Success(
            new EmployeeMedicalHistorySaveResponseDto(dto, $"El registro <b>{entity.Id}</b> fue actualizado!."));
    }

    public async Task<Result<string>> DeleteMedicalHistoryLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.EmployeeMedicalHistories
            .IgnoreQueryFilters()
            .Include(h => h.Details)
            .FirstOrDefaultAsync(h => h.Id == id && h.CompanyId == cid && !h.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        foreach (var d in entity.Details.Where(x => !x.IsDeleted))
        {
            d.IsDeleted = true;
            d.DeletedAtUtc = now;
            d.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {id} fue Eliminado!.");
    }

    private static string? NormalizeSex(string? sex)
    {
        if (string.IsNullOrWhiteSpace(sex))
            return null;

        var trimmed = sex.Trim();
        if (string.Equals(trimmed, "Masculino", StringComparison.OrdinalIgnoreCase))
            return "Masculino";
        if (string.Equals(trimmed, "Femenino", StringComparison.OrdinalIgnoreCase))
            return "Femenino";

        return null;
    }

    private static EmployeeMedicalHistoryLegacyDto MapHistoryDto(EmployeeMedicalHistoryRecord entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            entity.EmployeeName,
            entity.ElaborationDateUtc,
            entity.ElaborationTime,
            entity.Sex,
            entity.Religion,
            entity.Notes,
            entity.Status,
            SummaryReportToken,
            PrescriptionReportToken,
            entity.Details
                .Where(d => !d.IsDeleted)
                .OrderBy(d => d.MedicalTypeId)
                .ThenBy(d => d.MedicalSubTypeId)
                .ThenBy(d => d.Id)
                .Select(d => new EmployeeMedicalHistoryDetailDto(
                    d.Id,
                    d.MedicalHistoryId,
                    d.MedicalTypeId,
                    d.MedicalSubTypeId,
                    d.TypeName,
                    d.SubTypeName,
                    d.IsReviewed,
                    d.Observations))
                .ToList(),
            entity.CreatedAtUtc);
}
