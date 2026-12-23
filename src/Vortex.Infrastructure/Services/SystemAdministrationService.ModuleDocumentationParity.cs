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

public partial class SystemAdministrationService
{
    public async Task<Result<TechnicalModuleDocumentationDto>> SaveModuleDocumentationLegacyAsync(SaveTechnicalModuleDocLegacyRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Referencia) || request.Orden <= 0)
        {
            return Result<TechnicalModuleDocumentationDto>.Failure("¡Error al agregar la sección!. Revise que este capturado un modulo y un número de orden");
        }

        TechnicalModuleDocumentation? doc;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            doc = await _dbContext.TechnicalModuleDocumentations
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, cancellationToken);

            if (doc == null)
            {
                return Result<TechnicalModuleDocumentationDto>.Failure($"Sección de documentación con ID {request.Id.Value} no encontrada.");
            }

            doc.ModuleCode = request.Referencia.Trim();
            doc.DocumentTitle = request.Tipo.Trim();
            doc.DocumentSummary = request.NombreArchivo?.Trim() ?? string.Empty;
            doc.TechnicalArchitectureNotes = request.ContenidoTexto ?? string.Empty;
            doc.PrimaryStoredProceduresList = request.TokenFile?.Trim() ?? string.Empty;
            doc.VersionNumber = request.Orden.ToString();
            doc.AuthorEngineer = request.User?.Trim() ?? "SYSTEM";
            doc.LastUpdatedDateUtc = DateTime.UtcNow;
            doc.UpdatedAtUtc = DateTime.UtcNow;
            doc.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            doc = new TechnicalModuleDocumentation
            {
                CompanyId = request.CompanyId,
                ModuleCode = request.Referencia.Trim(),
                DocumentTitle = request.Tipo.Trim(),
                DocumentSummary = request.NombreArchivo?.Trim() ?? string.Empty,
                TechnicalArchitectureNotes = request.ContenidoTexto ?? string.Empty,
                PrimaryStoredProceduresList = request.TokenFile?.Trim() ?? string.Empty,
                VersionNumber = request.Orden.ToString(),
                AuthorEngineer = request.User?.Trim() ?? "SYSTEM",
                LastUpdatedDateUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _dbContext.TechnicalModuleDocumentations.Add(doc);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        int.TryParse(doc.VersionNumber, out var ordenNum);
        var dto = new TechnicalModuleDocumentationDto(
            doc.Id,
            doc.CompanyId,
            doc.ModuleCode,
            doc.DocumentTitle,
            doc.DocumentSummary,
            string.Empty,
            doc.TechnicalArchitectureNotes,
            ordenNum > 0 ? ordenNum : 1,
            doc.PrimaryStoredProceduresList,
            doc.CreatedAtUtc,
            doc.CreatedBy
        );

        return Result<TechnicalModuleDocumentationDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteModuleDocumentationLegacyAsync(int companyId, int docId, string user, CancellationToken cancellationToken = default)
    {
        var doc = await _dbContext.TechnicalModuleDocumentations
            .FirstOrDefaultAsync(d => d.Id == docId && d.CompanyId == companyId, cancellationToken);

        if (doc == null)
        {
            return Result<string>.Failure($"Sección de documentación {docId} no encontrada.");
        }

        doc.IsDeleted = true;
        doc.DeletedAtUtc = DateTime.UtcNow;
        doc.DeletedBy = user;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(" ¡Sección Eliminada!.");
    }

    public async Task<Result<IReadOnlyList<TechnicalModuleDocumentationDto>>> GetModuleDocumentationsLegacyAsync(int companyId, string? referencia, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.TechnicalModuleDocumentations
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(referencia))
        {
            var refTrim = referencia.Trim();
            query = query.Where(d => d.ModuleCode == refTrim);
        }

        var list = await query
            .OrderBy(d => d.Id)
            .ToListAsync(cancellationToken);

        var dtos = list.Select(d =>
        {
            int.TryParse(d.VersionNumber, out var ord);
            return new TechnicalModuleDocumentationDto(
                d.Id,
                d.CompanyId,
                d.ModuleCode,
                d.DocumentTitle,
                d.DocumentSummary,
                string.Empty,
                d.TechnicalArchitectureNotes,
                ord > 0 ? ord : 1,
                d.PrimaryStoredProceduresList,
                d.CreatedAtUtc,
                d.CreatedBy
            );
        }).ToList();

        return Result<IReadOnlyList<TechnicalModuleDocumentationDto>>.Success(dtos);
    }
}
