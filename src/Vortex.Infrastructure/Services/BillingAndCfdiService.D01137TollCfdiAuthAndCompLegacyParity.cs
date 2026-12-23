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

public partial class BillingAndCfdiService
{
    // =========================================================================
    // L707: brwCasetasCFDIAutorizar.aspx (TollCfdiAuthorizationRecords)
    // =========================================================================

    public async Task<Result<List<TollCfdiAuthorizationItemLegacyDto>>> GetTollCfdiAuthorizationsAsync(
        int companyId,
        string? tripLogFolio = null,
        string? authorizationStatus = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TollCfdiAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(tripLogFolio))
            {
                var term = tripLogFolio.Trim().ToUpperInvariant();
                query = query.Where(x => x.TripLogFolio.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(authorizationStatus))
            {
                var term = authorizationStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.AuthorizationStatus.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.AuthorizationDateUtc)
                .Select(x => new TollCfdiAuthorizationItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.ReconciliationId,
                    x.TripLogFolio,
                    x.TicketFolio,
                    x.DriverName,
                    x.AuthorizedAmount,
                    x.AuthorizationStatus,
                    x.AuthorizedBy,
                    x.AuthorizationDateUtc,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<TollCfdiAuthorizationItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<TollCfdiAuthorizationItemLegacyDto>>.Failure($"Error al consultar autorizaciones CFDI de casetas: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<int>> AuthorizeTollCfdiReconciliationBatchAsync(
        AuthorizeTollCfdiReconciliationBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new AuthorizeTollCfdiReconciliationBatchLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<int>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            string newStatus = request.AuthorizeAction == 1 ? "AUTORIZADO" : "RECHAZADO";
            var now = DateTime.UtcNow;
            int count = 0;

            var recs = await _dbContext.TollConcessionCfdiReconciliationRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.ReconciliationIds.Contains(x.Id))
                .ToListAsync(ct);

            foreach (var r in recs)
            {
                r.ReconciliationStatus = newStatus;
                r.UpdatedAtUtc = now;
                r.UpdatedBy = request.User.Trim();

                var authRecord = new TollCfdiAuthorizationRecord
                {
                    CompanyId = request.CompanyId,
                    ReconciliationId = r.Id,
                    TripLogFolio = r.TripLogId.ToString(),
                    TicketFolio = r.Folio,
                    DriverName = "OPERADOR",
                    AuthorizedAmount = r.CfdiAmount,
                    AuthorizationStatus = newStatus,
                    AuthorizedBy = request.User.Trim(),
                    AuthorizationDateUtc = now,
                    CreatedAtUtc = now,
                    CreatedBy = request.User.Trim()
                };
                _dbContext.TollCfdiAuthorizationRecords.Add(authRecord);
                count++;
            }

            if (count > 0)
            {
                await _dbContext.SaveChangesAsync(ct);
            }

            return Result<int>.Success(count);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Error al autorizar lote de conciliaciones CFDI: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L708: brwCasetasCFDIComp.aspx (TollConcessionCfdiComplementRecords)
    // =========================================================================

    public async Task<Result<List<TollConcessionCfdiComplementItemLegacyDto>>> GetTollConcessionCfdiComplementsAsync(
        int companyId,
        int? reconciliationId = null,
        string? validationStatus = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TollConcessionCfdiComplementRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (reconciliationId.HasValue && reconciliationId.Value > 0)
            {
                query = query.Where(x => x.ReconciliationId == reconciliationId.Value);
            }

            if (!string.IsNullOrWhiteSpace(validationStatus))
            {
                var term = validationStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.ValidationStatus.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new TollConcessionCfdiComplementItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.ReconciliationId,
                    x.TripLogFolio,
                    x.TicketFolio,
                    x.FiscalUuid,
                    x.PdfStoragePath,
                    x.XmlStoragePath,
                    x.HasPdfAttachment,
                    x.HasXmlAttachment,
                    x.ValidationStatus,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<TollConcessionCfdiComplementItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<TollConcessionCfdiComplementItemLegacyDto>>.Failure($"Error al consultar expedientes complementarios CFDI: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<TollConcessionCfdiComplementItemLegacyDto>> UploadTollCfdiEvidenceAsync(
        UploadTollCfdiEvidenceLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new UploadTollCfdiEvidenceLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<TollConcessionCfdiComplementItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            bool hasPdf = !string.IsNullOrWhiteSpace(request.PdfStoragePath);
            bool hasXml = !string.IsNullOrWhiteSpace(request.XmlStoragePath);

            var entity = new TollConcessionCfdiComplementRecord
            {
                CompanyId = request.CompanyId,
                ReconciliationId = request.ReconciliationId,
                TripLogFolio = request.TripLogFolio.Trim(),
                TicketFolio = request.TicketFolio.Trim(),
                FiscalUuid = request.FiscalUuid.Trim(),
                PdfStoragePath = request.PdfStoragePath?.Trim(),
                XmlStoragePath = request.XmlStoragePath?.Trim(),
                HasPdfAttachment = hasPdf,
                HasXmlAttachment = hasXml,
                ValidationStatus = hasPdf && hasXml ? "VALIDADO" : "PENDIENTE_DOC",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _dbContext.TollConcessionCfdiComplementRecords.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new TollConcessionCfdiComplementItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.ReconciliationId,
                entity.TripLogFolio,
                entity.TicketFolio,
                entity.FiscalUuid,
                entity.PdfStoragePath,
                entity.XmlStoragePath,
                entity.HasPdfAttachment,
                entity.HasXmlAttachment,
                entity.ValidationStatus,
                entity.Notes,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<TollConcessionCfdiComplementItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<TollConcessionCfdiComplementItemLegacyDto>.Failure($"Error al registrar expediente digital CFDI: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
