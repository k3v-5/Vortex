using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RouteHighwayService
{
    public async Task<Result<LegacySegmentMovementClassificationResultDto>> GetLegacyMovementClassificationByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var item = await _dbContext.SegmentMovementClassifications
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (item == null)
            return Result<LegacySegmentMovementClassificationResultDto>.Failure("Clasificación no encontrada.");

        return Result<LegacySegmentMovementClassificationResultDto>.Success(
            new LegacySegmentMovementClassificationResultDto(item.Id, item.CompanyId, item.ClassificationCode, 200, string.Empty));
    }

    public async Task<Result<LegacySegmentMovementClassificationResultDto>> SaveLegacyMovementClassificationAsync(
        SaveLegacySegmentMovementClassificationRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<LegacySegmentMovementClassificationResultDto>.Failure("El campo Nombre es requerido");

        var companyId = CurrentCompanyId;
        var normalizedName = request.Name.Trim().ToUpperInvariant();
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var duplicateExists = await _dbContext.SegmentMovementClassifications
            .AnyAsync(c => c.CompanyId == companyId
                && !c.IsDeleted
                && c.Id != request.Id
                && c.ClassificationCode == normalizedName, ct);

        if (duplicateExists)
            return Result<LegacySegmentMovementClassificationResultDto>.Failure(
                $"Ya existe una clasificación de movimiento con el nombre '{normalizedName}'.");

        SegmentMovementClassification entity;
        bool isUpdate = request.Id > 0;
        if (isUpdate)
        {
            var existing = await _dbContext.SegmentMovementClassifications
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, ct);

            if (existing == null)
                return Result<LegacySegmentMovementClassificationResultDto>.Failure(
                    "Ocurrió un error al intentar guardar la clasificación");

            existing.ClassificationCode = normalizedName;
            existing.Description = normalizedName;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new SegmentMovementClassification
            {
                CompanyId = companyId,
                ClassificationCode = normalizedName,
                Description = normalizedName,
                MovementType = HighwayMovementType.CARGADO,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.SegmentMovementClassifications.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var message = isUpdate ? "Registro actualizado exitosamente" : "Registro guardado exitosamente";
        return Result<LegacySegmentMovementClassificationResultDto>.Success(
            new LegacySegmentMovementClassificationResultDto(entity.Id, entity.CompanyId, entity.ClassificationCode, 200, message));
    }

    public async Task<Result<string>> DeleteLegacyMovementClassificationAsync(
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Seleccione un registro para eliminar");

        var companyId = CurrentCompanyId;
        var existing = await _dbContext.SegmentMovementClassifications
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Ocurrió un error al intentar eliminar la clasificación");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.UpdatedAtUtc = DateTime.UtcNow;
        existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado exitosamente");
    }
}
