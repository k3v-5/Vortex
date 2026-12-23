using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para <c>abcSeccionesChkListDocumentacionReqPersonal.aspx.cs</c>
/// (<c>stp_SeccionesDocumento_RequisicionPersonal_Select</c>, <c>_Insert</c>, <c>_Delete</c>).
/// </summary>
public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<RequisitionChecklistSectionLegacyDto>>> ListChecklistSectionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<RequisitionChecklistSectionLegacyDto>>.Failure("Empresa requerida.");

        var rows = await _dbContext.RequisitionChecklistSections
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.Status != "ELIMINADO")
            .OrderBy(s => s.Order)
            .ThenBy(s => s.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<RequisitionChecklistSectionLegacyDto>>.Success(
            rows.Select(MapChecklistSectionDto).ToList());
    }

    public async Task<Result<RequisitionChecklistSectionLegacyDto>> GetChecklistSectionByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RequisitionChecklistSectionLegacyDto>.Failure("Empresa requerida.");

        var section = await _dbContext.RequisitionChecklistSections
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId && !s.IsDeleted && s.Status != "ELIMINADO", ct);

        return section is null
            ? Result<RequisitionChecklistSectionLegacyDto>.Failure($"Seccion #{id} no encontrada.")
            : Result<RequisitionChecklistSectionLegacyDto>.Success(MapChecklistSectionDto(section));
    }

    public async Task<Result<(string Message, RequisitionChecklistSectionLegacyDto Data)>> SaveChecklistSectionLegacyAsync(
        int companyId,
        SaveRequisitionChecklistSectionLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<(string, RequisitionChecklistSectionLegacyDto)>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Concept))
            return Result<(string, RequisitionChecklistSectionLegacyDto)>.Failure("¡Error al agregar la Sección!");

        var normalizedConcept = request.Concept.Trim().ToUpperInvariant();
        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var category = string.IsNullOrWhiteSpace(request.TargetWorkerCategory)
            ? "TODOS"
            : request.TargetWorkerCategory.Trim().ToUpperInvariant();

        RequisitionChecklistSection? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.RequisitionChecklistSections
                .FirstOrDefaultAsync(s => s.Id == request.Id && s.CompanyId == companyId && !s.IsDeleted, ct);
            if (entity is null)
                return Result<(string, RequisitionChecklistSectionLegacyDto)>.Failure($"Seccion #{request.Id} no encontrada.");

            entity.SectionName = normalizedConcept;
            if (!string.IsNullOrWhiteSpace(request.SectionCode))
                entity.SectionCode = request.SectionCode.Trim().ToUpperInvariant();
            if (request.Order.HasValue && request.Order.Value > 0)
                entity.Order = request.Order.Value;
            entity.TargetWorkerCategory = category;
            entity.IsMandatory = request.IsMandatory;
            entity.Status = "ACTIVO";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = normalizedUser;
        }
        else
        {
            var nextOrder = request.Order is > 0
                ? request.Order.Value
                : await _dbContext.RequisitionChecklistSections
                    .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                    .Select(s => (int?)s.Order)
                    .MaxAsync(ct) is int maxOrder ? maxOrder + 1 : 1;

            var code = string.IsNullOrWhiteSpace(request.SectionCode)
                ? $"SEC-{nextOrder:D3}"
                : request.SectionCode.Trim().ToUpperInvariant();

            entity = new RequisitionChecklistSection
            {
                CompanyId = companyId,
                SectionCode = code,
                SectionName = normalizedConcept,
                Order = nextOrder,
                TargetWorkerCategory = category,
                IsMandatory = request.IsMandatory,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            _dbContext.RequisitionChecklistSections.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var message = $"¡Se agrego correctamente el elemento {entity.Id} a Secciones!";
        return Result<(string, RequisitionChecklistSectionLegacyDto)>.Success((message, MapChecklistSectionDto(entity)));
    }

    public async Task<Result<string>> DeleteChecklistSectionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.RequisitionChecklistSections
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId && !s.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure($"Seccion #{id} no encontrada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = normalizedUser;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = normalizedUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"¡Se Eliminó la sección! {id}");
    }

    private static RequisitionChecklistSectionLegacyDto MapChecklistSectionDto(RequisitionChecklistSection s) => new(
        s.Id,
        s.CompanyId,
        s.SectionCode,
        s.SectionName,
        s.Order,
        s.TargetWorkerCategory,
        s.IsMandatory,
        s.Status,
        s.CreatedAtUtc,
        s.CreatedBy);
}
