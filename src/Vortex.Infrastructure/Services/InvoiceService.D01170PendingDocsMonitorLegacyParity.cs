using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<List<PendingDeliverySupportDocMonitorLegacyDto>>> QueryPendingDeliverySupportDocsLegacyAsync(
        int companyId,
        string? baseName = null,
        string? bitacoraFolio = null,
        string? unitCode = null,
        string? operatorName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool? onlyMissing = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PendingDeliverySupportDocMonitorLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMonitoreoDoctosPendientes.aspx.cs defaults departure window to Today..Today.
        var winStart = (startDateUtc ?? DateTime.UtcNow).Date;
        var winEnd = (endDateUtc ?? DateTime.UtcNow).Date;
        if (winStart > winEnd)
            return Result<List<PendingDeliverySupportDocMonitorLegacyDto>>.Failure("La fecha inicial de salida no puede superar la final.", "INVALID_DATE_RANGE");

        var query = _context.PendingDeliverySupportDocMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.DepartureDateUtc.Date >= winStart && x.DepartureDateUtc.Date <= winEnd);

        if (!string.IsNullOrWhiteSpace(baseName))
            query = query.Where(x => x.BaseName.Contains(baseName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(bitacoraFolio))
            query = query.Where(x => x.BitacoraFolio.Contains(bitacoraFolio.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(unitCode))
            query = query.Where(x => x.UnitEconomicNumber.Contains(unitCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (onlyMissing == true)
            query = query.Where(x => x.HasMissingDocuments);

        var items = await query.OrderByDescending(x => x.HasMissingDocuments).ThenByDescending(x => x.DepartureDateUtc).ToListAsync(ct);
        return Result<List<PendingDeliverySupportDocMonitorLegacyDto>>.Success(items.Select(MapPendingDocDto).ToList());
    }

    public async Task<Result<PendingDeliverySupportDocMonitorLegacyDto>> SavePendingDeliverySupportDocLegacyAsync(
        SavePendingDeliverySupportDocLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePendingDeliverySupportDocLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PendingDeliverySupportDocMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.BitacoraFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var depDate = (request.DepartureDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _context.PendingDeliverySupportDocMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.SupportDocumentId == request.SupportDocumentId && x.BitacoraFolio == folio, ct);

        if (entity == null)
        {
            entity = new PendingDeliverySupportDocMonitorRecord
            {
                CompanyId = request.CompanyId,
                SupportDocumentId = request.SupportDocumentId,
                BaseName = request.BaseName.Trim(),
                BitacoraFolio = folio,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                OperatorName = request.OperatorName.Trim(),
                DocumentTypeName = request.DocumentTypeName.Trim(),
                DepartureDateUtc = depDate,
                HasMissingDocuments = request.HasMissingDocuments || request.PendingDocumentCount > 0,
                PendingDocumentCount = request.PendingDocumentCount,
                Observations = request.Observations.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.PendingDeliverySupportDocMonitorRecords.Add(entity);
        }
        else
        {
            entity.BaseName = request.BaseName.Trim();
            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.OperatorName = request.OperatorName.Trim();
            entity.DocumentTypeName = request.DocumentTypeName.Trim();
            entity.DepartureDateUtc = depDate;
            entity.HasMissingDocuments = request.HasMissingDocuments || request.PendingDocumentCount > 0;
            entity.PendingDocumentCount = request.PendingDocumentCount;
            entity.Observations = request.Observations.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<PendingDeliverySupportDocMonitorLegacyDto>.Success(MapPendingDocDto(entity));
    }

    public async Task<Result<PendingDeliverySupportDocMonitorLegacyDto>> AuthorizePendingDeliverySupportDocLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PendingDeliverySupportDocMonitorLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.PendingDeliverySupportDocMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PendingDeliverySupportDocMonitorLegacyDto>.Failure("No se encontró el documento pendiente de entrega.", "NOT_FOUND");
        if (entity.IsAuthorized)
            return Result<PendingDeliverySupportDocMonitorLegacyDto>.Failure("El documento ya fue autorizado previamente.", "ALREADY_AUTHORIZED");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.IsAuthorized = true;
        entity.HasMissingDocuments = false;
        entity.PendingDocumentCount = 0;
        entity.AuthorizedBy = actor;
        entity.AuthorizedAtUtc = now;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<PendingDeliverySupportDocMonitorLegacyDto>.Success(MapPendingDocDto(entity));
    }

    public async Task<Result<bool>> DeletePendingDeliverySupportDocLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<bool>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.PendingDeliverySupportDocMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<bool>.Failure("No se encontró el documento de soporte para eliminar.", "NOT_FOUND");
        if (entity.IsAuthorized)
            return Result<bool>.Failure("No se puede eliminar un documento ya autorizado.", "CANNOT_DELETE_AUTHORIZED_DOC");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static PendingDeliverySupportDocMonitorLegacyDto MapPendingDocDto(PendingDeliverySupportDocMonitorRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.SupportDocumentId,
            e.BaseName,
            e.BitacoraFolio,
            e.UnitEconomicNumber,
            e.OperatorName,
            e.DocumentTypeName,
            e.DepartureDateUtc,
            e.HasMissingDocuments,
            e.PendingDocumentCount,
            e.IsAuthorized,
            e.AuthorizedBy,
            e.AuthorizedAtUtc,
            e.Observations);
}
