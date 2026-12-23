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

public partial class FleetMasterService
{
    public async Task<Result<List<DispatchDocumentVisibilityConfigLegacyDto>>> ListDispatchDocumentConfigsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<DispatchDocumentVisibilityConfigLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _context.DispatchDocumentVisibilityConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.DocumentName)
            .ToListAsync(ct);

        return Result<List<DispatchDocumentVisibilityConfigLegacyDto>>.Success(rows.Select(MapDispatchDocDto).ToList());
    }

    public async Task<Result<DispatchDocumentVisibilityConfigLegacyDto>> UpsertDispatchDocumentConfigLegacyAsync(
        UpsertDispatchDocumentConfigLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertDispatchDocumentConfigLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DispatchDocumentVisibilityConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var code = request.DocumentCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.DispatchDocumentVisibilityConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.DocumentCode == code, ct);

        if (entity == null)
        {
            entity = new DispatchDocumentVisibilityConfigRecord
            {
                CompanyId = request.CompanyId,
                DocumentCode = code,
                DocumentName = request.DocumentName.Trim(),
                ShowDocument = request.ShowDocument,
                DisplayOrder = request.DisplayOrder,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.DispatchDocumentVisibilityConfigRecords.Add(entity);
        }
        else
        {
            entity.DocumentName = request.DocumentName.Trim();
            entity.ShowDocument = request.ShowDocument;
            entity.DisplayOrder = request.DisplayOrder;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<DispatchDocumentVisibilityConfigLegacyDto>.Success(MapDispatchDocDto(entity));
    }

    public async Task<Result<DispatchDocumentVisibilityConfigLegacyDto>> ToggleDispatchDocumentVisibilityLegacyAsync(
        ToggleDispatchDocumentVisibilityLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ToggleDispatchDocumentVisibilityLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DispatchDocumentVisibilityConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.DispatchDocumentVisibilityConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ConfigId, ct);
        if (entity == null)
            return Result<DispatchDocumentVisibilityConfigLegacyDto>.Failure("Ocurrió un error al intentar guardar.", "NOT_FOUND");

        entity.ShowDocument = request.ShowDocument;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<DispatchDocumentVisibilityConfigLegacyDto>.Success(MapDispatchDocDto(entity));
    }

    private static DispatchDocumentVisibilityConfigLegacyDto MapDispatchDocDto(DispatchDocumentVisibilityConfigRecord x) => new(
        x.Id, x.CompanyId, x.DocumentCode, x.DocumentName, x.ShowDocument, x.DisplayOrder);
}
