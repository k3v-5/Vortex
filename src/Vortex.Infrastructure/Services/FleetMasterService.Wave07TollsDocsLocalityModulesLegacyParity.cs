using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<TollDisputeClaimRowWave07Dto>>> GetTollDisputesWave07Async(
        int companyId, string? status = null, CancellationToken ct = default)
    {
        var query = _context.TollDisputeClaims.AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(c => c.ClaimStatus.ToUpper() == status.Trim().ToUpper());

        var rows = await query.OrderByDescending(c => c.Id).Take(300)
            .Select(c => new TollDisputeClaimRowWave07Dto(
                c.Id, c.ClaimFolio, c.TagNumber, c.DisputeReason, c.ClaimAmount, c.ClaimStatus))
            .ToListAsync(ct);
        return Result<IReadOnlyList<TollDisputeClaimRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> UpsertOrCancelTollDisputeWave07Async(
        int companyId, UpsertTollDisputeWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;

        if (request.CancelDispute && request.ClaimId.HasValue)
        {
            var claim = await _context.TollDisputeClaims
                .FirstOrDefaultAsync(c => c.Id == request.ClaimId.Value && c.CompanyId == companyId && !c.IsDeleted, ct);
            if (claim is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Aclaración de caseta no encontrada.");
            claim.ClaimStatus = "CANCELADA";
            claim.UpdatedAtUtc = now;
            claim.UpdatedBy = actor;
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, claim.Id, "Aclaración de caseta cancelada."));
        }

        var entity = new TollDisputeClaim
        {
            CompanyId = companyId,
            ClaimFolio = $"ACL-{now:yyyyMMddHHmmssfff}",
            TagNumber = request.TagNumber.Trim(),
            DisputeReason = request.DisputeReason.Trim(),
            ClaimAmount = request.ClaimAmount,
            ClaimStatus = "ABIERTA",
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.TollDisputeClaims.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, entity.Id, "Aclaración de caseta registrada."));
    }

    public async Task<Result<IReadOnlyList<UnitDocAttachmentRowWave07Dto>>> GetUnitDocumentAttachmentsWave07Async(
        int companyId, int unitId, string? category = null, CancellationToken ct = default)
    {
        var query = _context.UnitDocumentAttachments.AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.UnitId == unitId && !d.IsDeleted);
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(d => d.DocumentCategory.ToUpper() == category.Trim().ToUpper());

        var rows = await query.OrderByDescending(d => d.Id).Take(300)
            .Select(d => new UnitDocAttachmentRowWave07Dto(d.Id, d.UnitId, d.DocumentCategory, d.FileName, d.FileUrl, d.IsActive))
            .ToListAsync(ct);
        return Result<IReadOnlyList<UnitDocAttachmentRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> AttachOrDeleteUnitDocumentWave07Async(
        int companyId, AttachOrDeleteUnitDocWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;

        if (request.Delete && request.AttachmentId.HasValue)
        {
            var existing = await _context.UnitDocumentAttachments
                .FirstOrDefaultAsync(d => d.Id == request.AttachmentId.Value && d.CompanyId == companyId && !d.IsDeleted, ct);
            if (existing is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Documento de unidad no encontrado.");
            existing.IsDeleted = true;
            existing.IsActive = false;
            existing.DeletedAtUtc = now;
            existing.DeletedBy = actor;
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, existing.Id, "Documento eliminado correctamente."));
        }

        if (string.IsNullOrWhiteSpace(request.FileName))
            return Result<LegacyPickActionResultWave07Dto>.Failure("No se pudo cargar el archivo.");

        var rec = new UnitDocumentAttachmentRecord
        {
            CompanyId = companyId,
            UnitId = request.UnitId,
            DocumentCategory = string.IsNullOrWhiteSpace(request.DocumentCategory) ? "UNIDAD" : request.DocumentCategory.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName),
            FileUrl = request.FileUrl?.Trim(),
            IsActive = true,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.UnitDocumentAttachments.Add(rec);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, rec.Id, "Archivo Cargado Correctamente"));
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> AddLocalityPostalCodeWave07Async(
        int companyId, AddLocalityPostalCodeWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var cp = (request.PostalCode ?? string.Empty).Trim();
        if (cp.Length < 4)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Código postal inválido.");

        var exists = await _context.LocalityPostalCodeItemRecords.AsNoTracking()
            .AnyAsync(p => p.CompanyId == companyId && p.LocalityId == request.LocalityId && p.PostalCode == cp && !p.IsDeleted, ct);
        if (exists)
            return Result<LegacyPickActionResultWave07Dto>.Failure($"El código postal {cp} ya se encuentra relacionado a la localidad.");

        var item = new LocalityPostalCodeItemRecord
        {
            CompanyId = companyId,
            LocalityId = request.LocalityId,
            PostalCode = cp,
            MunicipalityId = request.MunicipalityId,
            MunicipalityName = request.MunicipalityName?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };
        _context.LocalityPostalCodeItemRecords.Add(item);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, item.Id, "Código postal agregado correctamente."));
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> ToggleMenuReportModuleAccessWave07Async(
        int companyId, ToggleMenuOrReportAccessWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var kind = (request.TargetKind ?? "REPORT").Trim().ToUpperInvariant();

        if (kind == "MODULE")
        {
            var node = await _context.MenuNavigationNodes
                .FirstOrDefaultAsync(m => m.Id == request.TargetId && !m.IsDeleted, ct);
            if (node is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Módulo de navegación no encontrado.");
            node.IsActive = request.IsActive;
            node.UpdatedAtUtc = now;
            node.UpdatedBy = actor;
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, node.Id, "Módulo actualizado correctamente."));
        }

        var rep = await _context.GenericReportDefinitions
            .FirstOrDefaultAsync(r => r.Id == request.TargetId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (rep is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Reporte genérico no encontrado.");
        rep.Status = request.IsActive ? "ACTIVO" : "INACTIVO";
        rep.UpdatedAtUtc = now;
        rep.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, rep.Id, "Reporte actualizado correctamente."));
    }
}
