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

public partial class PartnerSettlementService
{
    public async Task<Result<IReadOnlyList<PartnerSettlementOperatingBaseOptionDto>>> GetPartnerSettlementOperatingBasesLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PartnerSettlementOperatingBaseOptionDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var bases = await _dbContext.OperatingBases
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status == "ACTIVO")
            .OrderBy(b => b.Order)
            .ThenBy(b => b.Name)
            .Select(b => new PartnerSettlementOperatingBaseOptionDto(b.Id, b.Code, b.Name))
            .ToListAsync(ct);

        var result = new List<PartnerSettlementOperatingBaseOptionDto>(bases.Count + 1)
        {
            new(0, "TODOS", "TODOS")
        };
        result.AddRange(bases);

        return Result<IReadOnlyList<PartnerSettlementOperatingBaseOptionDto>>.Success(result);
    }

    public async Task<Result<IReadOnlyList<PartnerSettlementAuthorizationRowLegacyDto>>> SearchPartnerSettlementsForAuthorizationLegacyAsync(
        PartnerSettlementAuthorizationSearchFilterDto filter, CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<PartnerSettlementAuthorizationRowLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        DateTime fromUtc = filter.FromDateUtc?.ToUniversalTime() ?? DateTime.UtcNow.Date;
        DateTime toUtc = filter.ToDateUtc?.ToUniversalTime() ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);

        var query = _dbContext.PartnerSettlementAuthorizationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == filter.CompanyId && !r.IsDeleted && r.SettlementDateUtc >= fromUtc && r.SettlementDateUtc <= toUtc);

        if (filter.SettlementId.HasValue && filter.SettlementId.Value > 0)
            query = query.Where(r => r.Id == filter.SettlementId.Value);

        if (filter.PartnerId.HasValue && filter.PartnerId.Value > 0)
            query = query.Where(r => r.PartnerId == filter.PartnerId.Value);

        if (!string.IsNullOrWhiteSpace(filter.PartnerName))
        {
            string partner = filter.PartnerName.Trim();
            query = query.Where(r => r.PartnerName.Contains(partner));
        }

        if (!string.IsNullOrWhiteSpace(filter.BaseName) &&
            !string.Equals(filter.BaseName.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string baseName = filter.BaseName.Trim();
            query = query.Where(r => r.BaseName.Contains(baseName));
        }

        if (!string.IsNullOrWhiteSpace(filter.CreatedByUser))
        {
            string createdBy = filter.CreatedByUser.Trim();
            query = query.Where(r => r.CreatedBy.Contains(createdBy));
        }

        if (!string.IsNullOrWhiteSpace(filter.StatusFilter) &&
            !string.Equals(filter.StatusFilter.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string st = filter.StatusFilter.Trim().ToUpperInvariant();
            query = query.Where(r => r.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(filter.TripBitacoras))
        {
            string bits = filter.TripBitacoras.Trim();
            query = query.Where(r => r.TripBitacoras.Contains(bits));
        }

        var rows = await query
            .OrderByDescending(r => r.Id)
            .Select(r => new PartnerSettlementAuthorizationRowLegacyDto(
                r.Id,
                r.BaseName,
                r.PartnerId,
                r.PartnerName,
                r.SettlementDateUtc,
                r.Status,
                r.PartnerBalance,
                r.Concept,
                r.TripBitacoras,
                r.CreatedBy,
                r.CreatedAtUtc,
                !string.Equals(r.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase),
                string.Equals(r.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase),
                $"PDFViewer.ashx?PdfSharp=1&R=LiquidacionOperadorSocio&P={r.Id}&V=0"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PartnerSettlementAuthorizationRowLegacyDto>>.Success(rows);
    }

    public async Task<Result<PartnerSettlementAuthorizationRowLegacyDto>> SavePartnerSettlementAuthorizationRecordLegacyAsync(
        SavePartnerSettlementAuthorizationRecordLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new SavePartnerSettlementAuthorizationRecordLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PartnerSettlementAuthorizationRowLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = new PartnerSettlementAuthorizationRecord
        {
            CompanyId = request.CompanyId,
            BaseId = request.BaseId,
            BaseName = request.BaseName.Trim(),
            PartnerId = request.PartnerId,
            PartnerName = request.PartnerName.Trim(),
            SettlementDateUtc = request.SettlementDateUtc.ToUniversalTime(),
            Status = "PENDIENTE",
            PartnerBalance = request.PartnerBalance,
            Concept = request.Concept.Trim(),
            TripBitacoras = request.TripBitacoras.Trim(),
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.PartnerSettlementAuthorizationRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PartnerSettlementAuthorizationRowLegacyDto>.Success(new PartnerSettlementAuthorizationRowLegacyDto(
            entity.Id,
            entity.BaseName,
            entity.PartnerId,
            entity.PartnerName,
            entity.SettlementDateUtc,
            entity.Status,
            entity.PartnerBalance,
            entity.Concept,
            entity.TripBitacoras,
            entity.CreatedBy,
            entity.CreatedAtUtc,
            CanSelect: true,
            CanDeauthorize: false,
            ReceiptViewerUrl: $"PDFViewer.ashx?PdfSharp=1&R=LiquidacionOperadorSocio&P={entity.Id}&V=0"));
    }

    public async Task<Result<PartnerSettlementBatchAuthorizationResultDto>> AuthorizePartnerSettlementsBatchLegacyAsync(
        AuthorizePartnerSettlementsBatchLegacyRequest request, CancellationToken ct = default)
    {
        if (request.SettlementIds == null || request.SettlementIds.Count == 0)
            return Result<PartnerSettlementBatchAuthorizationResultDto>.Failure("Debe seleccionar al menos 1 registro.", "VALIDATION_ERROR");

        var validation = await new AuthorizePartnerSettlementsBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PartnerSettlementBatchAuthorizationResultDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();
        var ids = request.SettlementIds.Distinct().ToList();

        var records = await _dbContext.PartnerSettlementAuthorizationRecords
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id))
            .ToListAsync(ct);

        int authorizedCount = 0;
        foreach (var record in records)
        {
            if (string.Equals(record.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
                continue;

            record.Status = "AUTORIZADO";
            record.AuthorizedBy = actor;
            record.AuthorizedAtUtc = now;
            record.UpdatedBy = actor;
            record.UpdatedAtUtc = now;

            _dbContext.PartnerSettlementAuditLogs.Add(new PartnerSettlementAuditLog
            {
                CompanyId = request.CompanyId,
                SpecializedPartnerSettlementId = record.Id,
                Folio = record.Id.ToString(),
                ActionType = "AUTORIZAR_LIQUIDACION_SOCIO",
                PerformedBy = actor,
                EventTimestampUtc = now,
                Comments = record.Concept,
                CreatedBy = actor,
                CreatedAtUtc = now
            });

            authorizedCount++;
        }

        if (authorizedCount == 0)
            return Result<PartnerSettlementBatchAuthorizationResultDto>.Failure("No se pudo autorizar las liquidaciones seleccionadas.", "BUSINESS_RULE");

        await _dbContext.SaveChangesAsync(ct);
        return Result<PartnerSettlementBatchAuthorizationResultDto>.Success(
            new PartnerSettlementBatchAuthorizationResultDto(authorizedCount, "Liquidaciones autorizadas correctamente."));
    }

    public async Task<Result<string>> DeauthorizePartnerSettlementByIdLegacyAsync(
        DeauthorizePartnerSettlementByIdLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new DeauthorizePartnerSettlementByIdLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<string>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _dbContext.PartnerSettlementAuthorizationRecords
            .FirstOrDefaultAsync(r => r.Id == request.SettlementId && r.CompanyId == request.CompanyId && !r.IsDeleted, ct);

        if (record == null)
            return Result<string>.Failure("Liquidación no encontrada.", "NOT_FOUND");

        if (!string.Equals(record.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<string>.Failure("Solo se pueden desautorizar liquidaciones en estatus AUTORIZADO.", "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();

        record.Status = "PENDIENTE";
        record.DeauthorizedBy = actor;
        record.DeauthorizedAtUtc = now;
        record.UpdatedBy = actor;
        record.UpdatedAtUtc = now;

        _dbContext.PartnerSettlementAuditLogs.Add(new PartnerSettlementAuditLog
        {
            CompanyId = request.CompanyId,
            SpecializedPartnerSettlementId = record.Id,
            Folio = record.Id.ToString(),
            ActionType = "DESAUTORIZAR_LIQUIDACION_SOCIO",
            PerformedBy = actor,
            EventTimestampUtc = now,
            Comments = "Desautorización de liquidación de socio",
            CreatedBy = actor,
            CreatedAtUtc = now
        });

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Liquidación desautorizada correctamente.");
    }
}
