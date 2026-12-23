using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripInTransitAuditService
{
    public async Task<Result<TripEmptyConceptLegacyDto>> GetEmptyConceptByIdLegacyAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var item = await _dbContext.TripEmptyConcepts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item == null)
            return Result<TripEmptyConceptLegacyDto>.Failure("Concepto de viaje en vacío no encontrado.");

        return Result<TripEmptyConceptLegacyDto>.Success(new TripEmptyConceptLegacyDto(
            item.Id,
            item.CompanyId,
            item.Description,
            string.Empty));
    }

    public async Task<Result<TripEmptyConceptLegacyDto>> SaveEmptyConceptLegacyAsync(
        SaveTripEmptyConceptLegacyRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Concepto))
            return Result<TripEmptyConceptLegacyDto>.Failure("Error al guardar registro. Concepto requerido");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        TripEmptyConcept entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.TripEmptyConcepts
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<TripEmptyConceptLegacyDto>.Failure("Error al guardar registro. No encontrado");

            existing.Description = request.Concepto.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var count = await _dbContext.TripEmptyConcepts.CountAsync(x => x.CompanyId == companyId, ct) + 1;
            entity = new TripEmptyConcept
            {
                CompanyId = companyId,
                ConceptCode = $"VAC-{count:D4}",
                Description = request.Concepto.Trim(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.TripEmptyConcepts.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripEmptyConceptLegacyDto>.Success(new TripEmptyConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Description,
            $"Registro {entity.Id} guardado correctamente."));
    }

    public async Task<Result<string>> DeleteEmptyConceptLegacyAsync(
        int id,
        int companyId,
        string? currentUser,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Error al eliminar concepto. ID inválido");

        var existing = await _dbContext.TripEmptyConcepts
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Error al eliminar concepto. No encontrado");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(currentUser) ? "SYSTEM" : currentUser.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Registro {id} eliminado correctamente.");
    }
}
