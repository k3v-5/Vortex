using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ErpAccountingService
{
    public async Task<Result<LegacySapConceptResultDto>> SaveLegacySapConceptAsync(
        SaveLegacySapConceptRequest request,
        int companyId)
    {
        if (string.IsNullOrWhiteSpace(request.AccountType))
            return Result<LegacySapConceptResultDto>.Failure("El tipo de concepto es obligatorio");

        if (string.IsNullOrWhiteSpace(request.ConceptCode))
            return Result<LegacySapConceptResultDto>.Failure("El codigo es obligatorio");

        if (string.IsNullOrWhiteSpace(request.ConceptName))
            return Result<LegacySapConceptResultDto>.Failure("El campo descripcion es obligatorio");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        SapAccountConcept concept;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.SapAccountConcepts
                .FirstOrDefaultAsync(c => c.Id == request.Id.Value && c.CompanyId == companyId && !c.IsDeleted);

            if (existing == null)
                return Result<LegacySapConceptResultDto>.Failure("Error al guardar");

            concept = existing;

            if (await IsSapConceptInUseAsync(concept, companyId))
                return Result<LegacySapConceptResultDto>.Failure("El Concepto SAP ya ha sido utilizado. No es posible modificar");

            concept.UpdatedAtUtc = DateTime.UtcNow;
            concept.UpdatedBy = performer;
        }
        else
        {
            concept = new SapAccountConcept
            {
                CompanyId = companyId,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.SapAccountConcepts.Add(concept);
        }

        concept.AccountType = request.AccountType.Trim();
        concept.ConceptCode = request.ConceptCode.Trim();
        concept.ConceptName = request.ConceptName.Trim();
        concept.SapAccountCode = request.SapAccountCode?.Trim() ?? request.ConceptCode.Trim();
        concept.CostCenterSapCode = request.CostCenterSapCode?.Trim() ?? string.Empty;
        concept.TaxIndicatorSap = request.TaxIndicatorSap?.Trim() ?? string.Empty;
        concept.Description = string.IsNullOrWhiteSpace(request.Description) ? request.ConceptName.Trim() : request.Description.Trim();

        await _context.SaveChangesAsync();

        return Result<LegacySapConceptResultDto>.Success(new LegacySapConceptResultDto(
            concept.Id,
            concept.ConceptCode,
            concept.ConceptName,
            concept.AccountType,
            "Guardado con exito"));
    }

    public async Task<Result<string>> DeleteLegacySapConceptAsync(int id, int companyId, string user)
    {
        var concept = await _context.SapAccountConcepts
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted);

        if (concept == null)
            return Result<string>.Failure("No fue posible eliminar el registro. Favor de contactar a soporte.");

        if (await IsSapConceptInUseAsync(concept, companyId))
            return Result<string>.Failure("El Concepto SAP ya ha sido utilizado. No es posible eliminar.");

        concept.IsDeleted = true;
        concept.IsActive = false;
        concept.DeletedAtUtc = DateTime.UtcNow;
        concept.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _context.SaveChangesAsync();
        return Result<string>.Success("Se eliminó el Concepto correctamente.");
    }

    private async Task<bool> IsSapConceptInUseAsync(SapAccountConcept concept, int companyId)
    {
        return await _context.InProcessAccountingVouchers.AnyAsync(v =>
            v.CompanyId == companyId &&
            !v.IsDeleted &&
            (v.ConceptDescription.Contains(concept.ConceptCode) || v.ConceptDescription.Contains(concept.ConceptName)));
    }
}
