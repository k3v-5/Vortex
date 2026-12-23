using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<PagedResult<SupplierFiscalRiskAuditDto>>> ListSupplierFiscalRiskAuditsLegacyAsync(
        int companyId,
        SupplierFiscalRiskFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SupplierFiscalRiskAuditRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.Rfc))
            {
                var rfc = filter.Rfc.Trim().ToUpperInvariant();
                query = query.Where(r => r.Rfc.Contains(rfc));
            }

            if (!string.IsNullOrWhiteSpace(filter.SatBlacklistStatus))
            {
                query = query.Where(r => r.SatBlacklistStatus == filter.SatBlacklistStatus.Trim());
            }

            if (!string.IsNullOrWhiteSpace(filter.RiskLevel))
            {
                query = query.Where(r => r.RiskLevel == filter.RiskLevel.Trim());
            }

            if (filter.RequiresLegalReview.HasValue)
            {
                query = query.Where(r => r.RequiresLegalReview == filter.RequiresLegalReview.Value);
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(r => r.AuditDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(r => r.AuditDate <= filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var page = filter.Page > 0 ? filter.Page : 1;
            var pageSize = filter.PageSize > 0 ? filter.PageSize : 25;

            var items = await query
                .OrderByDescending(r => r.AuditDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new SupplierFiscalRiskAuditDto(
                    r.Id,
                    r.CompanyId,
                    r.VendorId,
                    r.Rfc,
                    r.CompanyName,
                    r.SatBlacklistStatus,
                    r.PublicationDate,
                    r.DofPublicationDate,
                    r.RiskLevel,
                    r.TotalInvoicedAmount,
                    r.TotalInvoicesCount,
                    r.AuditDate,
                    r.AuditorNotes,
                    r.RequiresLegalReview,
                    r.Status
                ))
                .ToListAsync(ct);

            return Result<PagedResult<SupplierFiscalRiskAuditDto>>.Success(
                new PagedResult<SupplierFiscalRiskAuditDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing supplier fiscal risk audits for CompanyId {CompanyId}", companyId);
            return Result<PagedResult<SupplierFiscalRiskAuditDto>>.Failure("Error al consultar auditorías fiscales de proveedores SAT Art. 69-B.");
        }
    }

    public async Task<Result<SupplierFiscalRiskAuditDto>> UpdateSupplierFiscalRiskStatusLegacyAsync(
        long id,
        int companyId,
        UpdateSupplierRiskStatusRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var record = await _dbContext.SupplierFiscalRiskAuditRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<SupplierFiscalRiskAuditDto>.Failure("No se encontró el registro de auditoría de riesgo fiscal del proveedor.");
            }

            var blacklistStatus = request.SatBlacklistStatus.Trim().ToUpperInvariant();
            var riskLevel = request.RiskLevel.Trim().ToUpperInvariant();
            var requiresLegalReview = request.RequiresLegalReview;
            var status = request.Status.Trim().ToUpperInvariant();

            if (blacklistStatus == "DEFINITIVO")
            {
                riskLevel = "CRITICO";
                requiresLegalReview = true;
                status = "BLOQUEADO";
            }
            else if (blacklistStatus == "PRESUNTO")
            {
                riskLevel = "ALTO";
                requiresLegalReview = true;
                status = "EN_REVISION";
            }
            else if (blacklistStatus == "DESVIRTUADO" || blacklistStatus == "SENTENCIA_FAVORABLE")
            {
                riskLevel = "BAJO";
                requiresLegalReview = false;
                status = "AUDITADO";
            }

            record.SatBlacklistStatus = blacklistStatus;
            record.RiskLevel = riskLevel;
            record.AuditorNotes = request.AuditorNotes?.Trim() ?? string.Empty;
            record.RequiresLegalReview = requiresLegalReview;
            record.Status = status;
            record.UpdatedBy = username;
            record.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplierFiscalRiskAuditDto(
                record.Id,
                record.CompanyId,
                record.VendorId,
                record.Rfc,
                record.CompanyName,
                record.SatBlacklistStatus,
                record.PublicationDate,
                record.DofPublicationDate,
                record.RiskLevel,
                record.TotalInvoicedAmount,
                record.TotalInvoicesCount,
                record.AuditDate,
                record.AuditorNotes,
                record.RequiresLegalReview,
                record.Status
            );

            return Result<SupplierFiscalRiskAuditDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating supplier fiscal risk status for Id {Id}, CompanyId {CompanyId}", id, companyId);
            return Result<SupplierFiscalRiskAuditDto>.Failure("Error al actualizar estatus fiscal del proveedor.");
        }
    }

    public async Task<Result<IReadOnlyList<SupplierFiscalRiskAuditDto>>> BatchScanSupplierFiscalRiskLegacyAsync(
        int companyId,
        BatchSupplierRiskScanRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            if (request.VendorIds == null || request.VendorIds.Length == 0)
            {
                return Result<IReadOnlyList<SupplierFiscalRiskAuditDto>>.Failure("No se proporcionaron identificadores de proveedores.");
            }

            var records = await _dbContext.SupplierFiscalRiskAuditRecords
                .Where(r => r.CompanyId == companyId && request.VendorIds.Contains(r.VendorId) && !r.IsDeleted)
                .ToListAsync(ct);

            var resultList = new List<SupplierFiscalRiskAuditDto>();

            foreach (var record in records)
            {
                record.AuditDate = DateTime.UtcNow;
                record.AuditorNotes = $"Escaneo masivo ejecutado: {request.ScanReason}".Trim();
                record.UpdatedBy = username;
                record.UpdatedAtUtc = DateTime.UtcNow;

                resultList.Add(new SupplierFiscalRiskAuditDto(
                    record.Id,
                    record.CompanyId,
                    record.VendorId,
                    record.Rfc,
                    record.CompanyName,
                    record.SatBlacklistStatus,
                    record.PublicationDate,
                    record.DofPublicationDate,
                    record.RiskLevel,
                    record.TotalInvoicedAmount,
                    record.TotalInvoicesCount,
                    record.AuditDate,
                    record.AuditorNotes,
                    record.RequiresLegalReview,
                    record.Status
                ));
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<IReadOnlyList<SupplierFiscalRiskAuditDto>>.Success(resultList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in batch supplier risk scan for CompanyId {CompanyId}", companyId);
            return Result<IReadOnlyList<SupplierFiscalRiskAuditDto>>.Failure("Error al ejecutar escaneo masivo de riesgo fiscal.");
        }
    }
}
