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

public partial class TripSettlementService
{
    public async Task<Result<IReadOnlyList<LasherSettlementConceptLegacyDto>>> ListLasherConceptsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LasherSettlementConceptLegacyDto>>.Failure("Empresa requerida.");

        var concepts = await _dbContext.CargoLasherConceptCatalogs
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.ConceptName)
            .ThenBy(c => c.Id)
            .ToListAsync(cancellationToken);

        var conceptIds = concepts.Select(c => c.Id).ToList();
        var extMap = await _dbContext.CargoLasherConceptLegacyExtensions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && conceptIds.Contains(x.CargoLasherConceptCatalogId))
            .ToDictionaryAsync(x => x.CargoLasherConceptCatalogId, cancellationToken);

        var items = concepts.Select(c =>
        {
            extMap.TryGetValue(c.Id, out var ext);
            return MapLasherConceptLegacyDto(c, ext);
        }).ToList();

        return Result<IReadOnlyList<LasherSettlementConceptLegacyDto>>.Success(items);
    }

    public async Task<Result<LasherSettlementConceptLegacyDto>> GetLasherConceptByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<LasherSettlementConceptLegacyDto>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<LasherSettlementConceptLegacyDto>.Failure("Identificador de concepto inválido.");

        var concept = await _dbContext.CargoLasherConceptCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id && !c.IsDeleted, cancellationToken);

        if (concept is null)
            return Result<LasherSettlementConceptLegacyDto>.Failure("Concepto de amarradores no encontrado.");

        var ext = await _dbContext.CargoLasherConceptLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.CargoLasherConceptCatalogId == concept.Id && !x.IsDeleted, cancellationToken);

        return Result<LasherSettlementConceptLegacyDto>.Success(MapLasherConceptLegacyDto(concept, ext));
    }

    public async Task<Result<LasherSettlementConceptLegacyDto>> SaveLasherConceptLegacyAsync(
        int companyId,
        SaveLasherSettlementConceptLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<LasherSettlementConceptLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<LasherSettlementConceptLegacyDto>.Failure("El concepto de amarradores es obligatorio.");

        if (request.IsPerception && request.IsDeduction)
            return Result<LasherSettlementConceptLegacyDto>.Failure("Un concepto no puede ser Percepción y Deducción simultáneamente.");

        if (!request.IsPerception && !request.IsDeduction)
            return Result<LasherSettlementConceptLegacyDto>.Failure("Debe seleccionar si el concepto es Percepción o Deducción.");

        var cfdiCode = (request.CfdiReportCode ?? string.Empty).Trim().ToUpperInvariant();
        if (cfdiCode.Length > 3)
            return Result<LasherSettlementConceptLegacyDto>.Failure("La clave de reporte CFDI no puede exceder 3 caracteres.");

        var relatedCode = (request.RelatedAccountCode ?? string.Empty).Trim();
        if (relatedCode.Length > 50)
            return Result<LasherSettlementConceptLegacyDto>.Failure("La cuenta relacionada no puede exceder 50 caracteres.");

        var relatedName = (request.RelatedAccountName ?? string.Empty).Trim();
        if (relatedName.Length > 200) relatedName = relatedName[..200];

        var fullConcept = request.ConceptName.Trim();
        var conceptName = fullConcept.Length <= 150 ? fullConcept : fullConcept[..150];
        var description = fullConcept.Length <= 250 ? fullConcept : fullConcept[..250];
        var isExtraExpense = request.IsExternalExpense ?? true;
        int? relatedAccountId = request.RelatedAccountId
            ?? (int.TryParse(relatedCode, out var parsedId) && parsedId > 0 ? parsedId : null);

        var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User.Trim()
            : !string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM";

        CargoLasherConceptCatalog concept;
        CargoLasherConceptLegacyExtension? ext;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.CargoLasherConceptCatalogs
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.Id.Value && !c.IsDeleted, cancellationToken);

            if (existing is null)
                return Result<LasherSettlementConceptLegacyDto>.Failure("Concepto de amarradores no encontrado.");

            existing.ConceptName = conceptName;
            existing.Description = description;
            existing.IsPerception = request.IsPerception;
            existing.IsDeduction = request.IsDeduction;
            existing.IsExtraExpense = isExtraExpense;
            existing.CfdiReportCode = cfdiCode;
            existing.RelatedAccountId = relatedAccountId;
            existing.AppliesToSettlement = true;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            concept = existing;

            ext = await _dbContext.CargoLasherConceptLegacyExtensions
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.CargoLasherConceptCatalogId == existing.Id && !x.IsDeleted, cancellationToken);

            if (ext is null)
            {
                ext = new CargoLasherConceptLegacyExtension
                {
                    CompanyId = companyId,
                    CargoLasherConceptCatalogId = existing.Id,
                    RelatedAccountCode = relatedCode,
                    RelatedAccountName = relatedName,
                    IsExternalExpense = isExtraExpense,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                };
                _dbContext.CargoLasherConceptLegacyExtensions.Add(ext);
            }
            else
            {
                ext.RelatedAccountCode = relatedCode;
                ext.RelatedAccountName = relatedName;
                ext.IsExternalExpense = isExtraExpense;
                ext.UpdatedAtUtc = DateTime.UtcNow;
                ext.UpdatedBy = actor;
            }
        }
        else
        {
            var code = await GenerateUniqueLasherConceptCodeAsync(companyId, cancellationToken);
            concept = new CargoLasherConceptCatalog
            {
                CompanyId = companyId,
                ConceptCode = code,
                ConceptName = conceptName,
                Description = description,
                IsPerception = request.IsPerception,
                IsDeduction = request.IsDeduction,
                IsExtraExpense = isExtraExpense,
                CfdiReportCode = cfdiCode,
                RelatedAccountId = relatedAccountId,
                AppliesToSettlement = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.CargoLasherConceptCatalogs.Add(concept);

            ext = new CargoLasherConceptLegacyExtension
            {
                CompanyId = companyId,
                CargoLasherConceptCatalog = concept,
                RelatedAccountCode = relatedCode,
                RelatedAccountName = relatedName,
                IsExternalExpense = isExtraExpense,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.CargoLasherConceptLegacyExtensions.Add(ext);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LasherSettlementConceptLegacyDto>.Success(
            MapLasherConceptLegacyDto(concept, ext, $"El registro {concept.Id} fue actualizado!."));
    }

    public async Task<Result<string>> DeleteLasherConceptLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Concepto de amarradores no válido.");

        var concept = await _dbContext.CargoLasherConceptCatalogs
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id && !c.IsDeleted, cancellationToken);

        if (concept is null)
            return Result<string>.Failure("Concepto de amarradores no encontrado.");

        var actor = !string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM";
        concept.IsDeleted = true;
        concept.IsActive = false;
        concept.DeletedAtUtc = DateTime.UtcNow;
        concept.DeletedBy = actor;
        concept.UpdatedAtUtc = DateTime.UtcNow;
        concept.UpdatedBy = actor;

        var ext = await _dbContext.CargoLasherConceptLegacyExtensions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.CargoLasherConceptCatalogId == concept.Id && !x.IsDeleted, cancellationToken);

        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
            ext.UpdatedAtUtc = DateTime.UtcNow;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El registro fue Eliminado");
    }

    private async Task<string> GenerateUniqueLasherConceptCodeAsync(int companyId, CancellationToken cancellationToken)
    {
        var codes = await _dbContext.CargoLasherConceptCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId)
            .Select(c => c.ConceptCode)
            .ToListAsync(cancellationToken);

        var set = new HashSet<string>(codes, StringComparer.OrdinalIgnoreCase);
        var seq = set.Count + 1;
        while (set.Contains($"AMR-{seq:D4}"))
        {
            seq++;
        }

        return $"AMR-{seq:D4}";
    }

    private static LasherSettlementConceptLegacyDto MapLasherConceptLegacyDto(
        CargoLasherConceptCatalog concept,
        CargoLasherConceptLegacyExtension? ext,
        string? message = null) =>
        new(
            concept.Id,
            concept.CompanyId,
            concept.ConceptCode,
            string.IsNullOrWhiteSpace(concept.Description) ? concept.ConceptName : concept.Description,
            ext?.RelatedAccountCode ?? (concept.RelatedAccountId?.ToString() ?? string.Empty),
            ext?.RelatedAccountName ?? string.Empty,
            concept.CfdiReportCode,
            concept.IsPerception,
            concept.IsDeduction,
            ext?.IsExternalExpense ?? concept.IsExtraExpense,
            concept.IsActive,
            message);
}
