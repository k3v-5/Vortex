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
    public async Task<Result<List<CtpatSecurityInspectionLegacyDto>>> QueryCtpatSecurityInspectionsLegacyAsync(
        int companyId,
        string? status = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CtpatSecurityInspectionLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.CtpatSecurityInspectionRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.Folio.Contains(term) ||
                x.TractorCode.Contains(term) ||
                x.TrailerOrContainerCode.Contains(term) ||
                x.SealNumberIso17712.Contains(term) ||
                x.DriverName.Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.InspectionDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<CtpatSecurityInspectionLegacyDto>>.Success(rows.Select(MapCtpatDto).ToList());
    }

    public async Task<Result<CtpatSecurityInspectionLegacyDto>> UpsertCtpatSecurityInspectionLegacyAsync(
        UpsertCtpatSecurityInspectionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCtpatSecurityInspectionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CtpatSecurityInspectionLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        CtpatSecurityInspectionRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.CtpatSecurityInspectionRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<CtpatSecurityInspectionLegacyDto>.Failure($"Inspección de seguridad #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new CtpatSecurityInspectionRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.CtpatSecurityInspectionRecords.Add(entity);
        }

        var alertDispatched = request.HiddenCompartmentsDetected || !request.SecuritySealIntact || !request.VvttMethodVerified || request.PointsCompliant < 17;

        entity.Folio = request.Folio.Trim();
        entity.InspectionDateUtc = request.InspectionDateUtc;
        entity.TractorCode = request.TractorCode.Trim().ToUpperInvariant();
        entity.TrailerOrContainerCode = request.TrailerOrContainerCode.Trim().ToUpperInvariant();
        entity.ContainerType = string.IsNullOrWhiteSpace(request.ContainerType) ? "CAJA_53" : request.ContainerType.Trim().ToUpperInvariant();
        entity.SealNumberIso17712 = request.SealNumberIso17712.Trim();
        entity.SecuritySealIntact = request.SecuritySealIntact;
        entity.VvttMethodVerified = request.VvttMethodVerified;
        entity.HiddenCompartmentsDetected = request.HiddenCompartmentsDetected;
        entity.PointsCompliant = request.PointsCompliant;
        entity.DriverName = request.DriverName.Trim();
        entity.InspectorName = request.InspectorName.Trim();
        entity.SecurityAlertDispatched = alertDispatched;
        entity.Status = alertDispatched ? "RECHAZADA_ALERTA" : "APROBADA_SEGURIDAD";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<CtpatSecurityInspectionLegacyDto>.Success(MapCtpatDto(entity));
    }

    private static CtpatSecurityInspectionLegacyDto MapCtpatDto(CtpatSecurityInspectionRecord x) => new(
        x.Id, x.CompanyId, x.Folio, x.InspectionDateUtc, x.TractorCode, x.TrailerOrContainerCode,
        x.ContainerType, x.SealNumberIso17712, x.SecuritySealIntact, x.VvttMethodVerified,
        x.HiddenCompartmentsDetected, x.PointsCompliant, x.DriverName, x.InspectorName,
        x.Status, x.SecurityAlertDispatched);
}
