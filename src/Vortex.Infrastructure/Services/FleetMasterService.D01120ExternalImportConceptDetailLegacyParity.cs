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

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<ExternalImportConceptOptionDto>>> ListExternalImportConceptsCatalogLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExternalImportConceptOptionDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _context.BillingConceptCatalogItems
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.ConceptName)
            .Select(c => new ExternalImportConceptOptionDto(c.Id, $"{c.ConceptCode} - {c.ConceptName}"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ExternalImportConceptOptionDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<ExternalImportInvoiceConceptDetailDto>>> ListExternalImportInvoiceDetailsLegacyAsync(
        int companyId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExternalImportInvoiceConceptDetailDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.ExternalImportInvoiceConceptDetailRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (startDate.HasValue)
            query = query.Where(x => x.EmissionDateUtc >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.EmissionDateUtc <= endDate.Value);

        var items = await query
            .OrderByDescending(x => x.EmissionDateUtc)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<ExternalImportInvoiceConceptDetailDto>>.Success(
            items.Select(MapExternalImportDetailDto).ToList());
    }

    public async Task<Result<string>> BulkUpdateExternalImportInvoiceConceptsLegacyAsync(
        int companyId,
        BulkUpdateExternalImportConceptRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (request.ConceptId <= 0)
            return Result<string>.Failure("Debe seleccionar un concepto.", "CONCEPT_REQUIRED");

        var selectedIds = request.DetailIds?
            .Where(id => id > 0)
            .Distinct()
            .ToList() ?? new List<int>();

        if (selectedIds.Count == 0)
            return Result<string>.Failure("No fue seleccionado ningún registro!.", "NO_SELECTION");

        var details = await _context.ExternalImportInvoiceConceptDetailRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted &&
                        (selectedIds.Contains(x.Id) || selectedIds.Contains(x.DetailId)))
            .ToListAsync(ct);

        if (details.Count == 0)
            return Result<string>.Failure("No se encontraron detalles para actualizar.", "NOT_FOUND");

        var concept = await _context.BillingConceptCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.ConceptId && c.CompanyId == companyId && !c.IsDeleted, ct);

        string conceptDesc = concept != null
            ? $"{concept.ConceptCode} - {concept.ConceptName}"
            : $"Concepto #{request.ConceptId}";

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        DateTime now = DateTime.UtcNow;

        foreach (var row in details)
        {
            row.ConceptId = request.ConceptId;
            row.ConceptDescription = conceptDesc;
            row.UpdatedAtUtc = now;
            row.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se actualizaron los conceptos.");
    }

    private static ExternalImportInvoiceConceptDetailDto MapExternalImportDetailDto(ExternalImportInvoiceConceptDetailRecord x) => new(
        x.Id,
        x.CompanyId,
        x.DetailId,
        x.InvoiceId,
        x.InvoiceFolio,
        x.InvoiceUuid,
        x.SupplierOrClientName,
        x.EmissionDateUtc,
        x.ConceptId,
        x.ConceptDescription,
        x.Subtotal,
        x.TaxAmount,
        x.TotalAmount,
        x.Status);
}
