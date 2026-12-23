using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceAttendanceService
{
    public async Task<Result<EmployeeSeparationReasonDto>> GetSeparationReasonByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.EmployeeSeparationReasons
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<EmployeeSeparationReasonDto>.Failure("Causa de baja no encontrada.");

        return Result<EmployeeSeparationReasonDto>.Success(new EmployeeSeparationReasonDto(
            item.Id,
            item.CompanyId,
            item.Code,
            item.Description,
            item.SeveranceCategory,
            item.RequiresBoardApproval,
            item.Status));
    }

    public async Task<Result<LegacySeparationReasonSaveResultDto>> SaveLegacySeparationReasonAsync(
        int companyId,
        SaveLegacySeparationReasonRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Description))
            return Result<LegacySeparationReasonSaveResultDto>.Failure("No se pudo guardar, por favor contacte a soporte");

        var upperCode = request.Code.Trim().ToUpperInvariant();
        var description = request.Description.Trim();
        var category = string.IsNullOrWhiteSpace(request.SeveranceCategory) ? "VOLUNTARY_RESIGNATION" : request.SeveranceCategory.Trim();
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var activeDuplicate = await _dbContext.EmployeeSeparationReasons
            .AnyAsync(x => x.CompanyId == companyId && x.Code == upperCode && !x.IsDeleted && x.Id != request.Id, cancellationToken);

        if (activeDuplicate)
            return Result<LegacySeparationReasonSaveResultDto>.Failure($"El código de motivo de baja '{upperCode}' ya existe.", "DUPLICATE_CODE");

        EmployeeSeparationReason entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.EmployeeSeparationReasons
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<LegacySeparationReasonSaveResultDto>.Failure("No se pudo guardar, por favor contacte a soporte");

            existing.Code = upperCode;
            existing.Description = description;
            existing.SeveranceCategory = category;
            existing.RequiresBoardApproval = request.RequiresBoardApproval;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var deletedMatch = await _dbContext.EmployeeSeparationReasons
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Code == upperCode && x.IsDeleted, cancellationToken);

            if (deletedMatch != null)
            {
                deletedMatch.IsDeleted = false;
                deletedMatch.DeletedAtUtc = null;
                deletedMatch.DeletedBy = null;
                deletedMatch.Status = "ACTIVE";
                deletedMatch.Description = description;
                deletedMatch.SeveranceCategory = category;
                deletedMatch.RequiresBoardApproval = request.RequiresBoardApproval;
                deletedMatch.UpdatedAtUtc = DateTime.UtcNow;
                deletedMatch.UpdatedBy = performer;
                entity = deletedMatch;
            }
            else
            {
                entity = new EmployeeSeparationReason
                {
                    CompanyId = companyId,
                    Code = upperCode,
                    Description = description,
                    SeveranceCategory = category,
                    RequiresBoardApproval = request.RequiresBoardApproval,
                    Status = "ACTIVE",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = performer
                };
                _dbContext.EmployeeSeparationReasons.Add(entity);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacySeparationReasonSaveResultDto>.Success(
            new LegacySeparationReasonSaveResultDto(
                entity.Id,
                entity.CompanyId,
                entity.Code,
                entity.Description,
                entity.SeveranceCategory,
                entity.RequiresBoardApproval,
                entity.Status,
                "Guardado Correctamente"));
    }

    public async Task<Result<string>> DeleteLegacySeparationReasonAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.EmployeeSeparationReasons
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        existing.IsDeleted = true;
        existing.Status = "INACTIVE";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado Correctamente");
    }
}
