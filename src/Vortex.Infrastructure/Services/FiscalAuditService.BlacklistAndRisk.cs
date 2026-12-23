using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FiscalAuditService
{
    public async Task<Result<SatBlacklistRecordDto>> CreateBlacklistRecordAsync(RegisterBlacklistRecordCommand command, CancellationToken ct = default)
    {
        try
        {
            var rfcUpper = command.Rfc.ToUpperInvariant();
            var existing = await _dbContext.SatBlacklistRecords.FirstOrDefaultAsync(b => b.Rfc == rfcUpper, ct);

            if (existing != null)
            {
                existing.LegalName = command.LegalName;
                existing.ListType = command.ListType;
                existing.TaxpayerSituation = command.TaxpayerSituation;
                existing.OfficialNoticeNumberPresumed = command.OfficialNoticeNumberPresumed;
                existing.NoticeDatePresumedUtc = command.NoticeDatePresumedUtc;
                existing.OfficialNoticeNumberDefinitive = command.OfficialNoticeNumberDefinitive;
                existing.NoticeDateDefinitiveUtc = command.NoticeDateDefinitiveUtc;
                existing.DofPublicationDateUtc = command.DofPublicationDateUtc;
                existing.SatPortalPublicationDateUtc = command.SatPortalPublicationDateUtc;
                existing.DofPublicationUrl = command.DofPublicationUrl;
                existing.LegalClearanceFileNumber = command.LegalClearanceFileNumber;
                existing.IsActiveRisk = command.TaxpayerSituation == "PRESUNTO" || command.TaxpayerSituation == "DEFINITIVO";
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = command.CreatedBy;
            }
            else
            {
                existing = new SatBlacklistRecord
                {
                    Rfc = rfcUpper,
                    LegalName = command.LegalName,
                    ListType = command.ListType,
                    TaxpayerSituation = command.TaxpayerSituation,
                    OfficialNoticeNumberPresumed = command.OfficialNoticeNumberPresumed,
                    NoticeDatePresumedUtc = command.NoticeDatePresumedUtc,
                    OfficialNoticeNumberDefinitive = command.OfficialNoticeNumberDefinitive,
                    NoticeDateDefinitiveUtc = command.NoticeDateDefinitiveUtc,
                    DofPublicationDateUtc = command.DofPublicationDateUtc,
                    SatPortalPublicationDateUtc = command.SatPortalPublicationDateUtc,
                    DofPublicationUrl = command.DofPublicationUrl,
                    LegalClearanceFileNumber = command.LegalClearanceFileNumber,
                    IsActiveRisk = command.TaxpayerSituation == "PRESUNTO" || command.TaxpayerSituation == "DEFINITIVO",
                    CreatedBy = command.CreatedBy,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.SatBlacklistRecords.Add(existing);
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<SatBlacklistRecordDto>.Success(new SatBlacklistRecordDto(
                existing.Id,
                existing.Rfc,
                existing.LegalName,
                existing.ListType,
                existing.TaxpayerSituation,
                existing.OfficialNoticeNumberPresumed,
                existing.NoticeDatePresumedUtc,
                existing.OfficialNoticeNumberDefinitive,
                existing.NoticeDateDefinitiveUtc,
                existing.DofPublicationDateUtc,
                existing.SatPortalPublicationDateUtc,
                existing.DofPublicationUrl,
                existing.LegalClearanceFileNumber,
                existing.IsActiveRisk,
                existing.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar en lista negra SAT");
            return Result<SatBlacklistRecordDto>.Failure(ex.Message);
        }
    }

    public async Task<Result<List<SatBlacklistRecordDto>>> GetBlacklistRecordsAsync(string? rfc, string? listType, string? taxpayerSituation, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SatBlacklistRecords.AsQueryable();

            if (!string.IsNullOrWhiteSpace(rfc))
            {
                var rfcUpper = rfc.ToUpperInvariant();
                query = query.Where(b => b.Rfc.Contains(rfcUpper) || b.LegalName.Contains(rfcUpper));
            }

            if (!string.IsNullOrWhiteSpace(listType))
                query = query.Where(b => b.ListType == listType);

            if (!string.IsNullOrWhiteSpace(taxpayerSituation))
                query = query.Where(b => b.TaxpayerSituation == taxpayerSituation);

            var list = await query
                .OrderByDescending(b => b.DofPublicationDateUtc)
                .Select(b => new SatBlacklistRecordDto(
                    b.Id,
                    b.Rfc,
                    b.LegalName,
                    b.ListType,
                    b.TaxpayerSituation,
                    b.OfficialNoticeNumberPresumed,
                    b.NoticeDatePresumedUtc,
                    b.OfficialNoticeNumberDefinitive,
                    b.NoticeDateDefinitiveUtc,
                    b.DofPublicationDateUtc,
                    b.SatPortalPublicationDateUtc,
                    b.DofPublicationUrl,
                    b.LegalClearanceFileNumber,
                    b.IsActiveRisk,
                    b.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<SatBlacklistRecordDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar listas negras SAT");
            return Result<List<SatBlacklistRecordDto>>.Failure(ex.Message);
        }
    }

    public async Task<Result<SatBlacklistRecordDto?>> CheckBlacklistByRfcAsync(string rfc, CancellationToken ct = default)
    {
        try
        {
            var rfcUpper = rfc.Trim().ToUpperInvariant();
            var b = await _dbContext.SatBlacklistRecords
                .FirstOrDefaultAsync(x => x.Rfc == rfcUpper, ct);

            if (b == null)
                return Result<SatBlacklistRecordDto?>.Success(null);

            return Result<SatBlacklistRecordDto?>.Success(new SatBlacklistRecordDto(
                b.Id,
                b.Rfc,
                b.LegalName,
                b.ListType,
                b.TaxpayerSituation,
                b.OfficialNoticeNumberPresumed,
                b.NoticeDatePresumedUtc,
                b.OfficialNoticeNumberDefinitive,
                b.NoticeDateDefinitiveUtc,
                b.DofPublicationDateUtc,
                b.SatPortalPublicationDateUtc,
                b.DofPublicationUrl,
                b.LegalClearanceFileNumber,
                b.IsActiveRisk,
                b.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al verificar RFC en lista negra SAT");
            return Result<SatBlacklistRecordDto?>.Failure(ex.Message);
        }
    }

    public async Task<Result<FiscalRiskAssessmentDto>> AuditVendorRiskAsync(AuditVendorRequestDto request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IFiscalAuditPolicy>(request.CompanyId);
            var rfcUpper = request.Rfc.Trim().ToUpperInvariant();

            var blacklistMatch = await _dbContext.SatBlacklistRecords.FirstOrDefaultAsync(b => b.Rfc == rfcUpper, ct);

            var cancelledInSatRecords = await _dbContext.SatMetadataRecords
                .Where(m => m.CompanyId == request.CompanyId &&
                            m.IssuerRfc == rfcUpper &&
                            m.SatStatus == "CANCELADO")
                .ToListAsync(ct);

            var activeCancelledCount = 0;
            var exposureAmount = 0m;

            foreach (var satRec in cancelledInSatRecords)
            {
                var activeInErp = await _dbContext.VendorInvoices
                    .AnyAsync(v => v.CompanyId == request.CompanyId &&
                                   v.Uuid.ToLower() == satRec.Uuid.ToLower() &&
                                   v.Status != "CANCELADA" &&
                                   v.Status != "CANCELADO", ct);

                if (activeInErp)
                {
                    activeCancelledCount++;
                    exposureAmount += satRec.TotalAmount;
                }
            }

            var (isBlocked, riskLevel, reason) = policy.EvaluateVendorRisk(rfcUpper, blacklistMatch, activeCancelledCount, exposureAmount);

            var blacklistStatus = blacklistMatch == null ? "SIN_INCIDENCIA" : $"{blacklistMatch.ListType}_{blacklistMatch.TaxpayerSituation}";

            var auditLog = new FiscalRiskAuditLog
            {
                CompanyId = request.CompanyId,
                TaxId = rfcUpper,
                BusinessName = request.BusinessName,
                RiskScore = riskLevel,
                IsBlockedForOperations = isBlocked,
                BlockingReason = reason,
                TotalSatCancelledInvoicesActiveInErp = activeCancelledCount,
                FiscalExposureAmount = exposureAmount,
                BlacklistStatus = blacklistStatus,
                AuditDateUtc = DateTime.UtcNow,
                AuditorNotes = $"Auditoría ejecutada por {request.AuditorUser} bajo {policy.GetType().Name}.",
                CreatedBy = request.AuditorUser,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.FiscalRiskAuditLogs.Add(auditLog);
            await _dbContext.SaveChangesAsync(ct);

            return Result<FiscalRiskAssessmentDto>.Success(new FiscalRiskAssessmentDto(
                rfcUpper,
                request.BusinessName,
                riskLevel,
                isBlocked,
                reason,
                activeCancelledCount,
                exposureAmount,
                blacklistStatus,
                policy.GetType().Name,
                DateTime.UtcNow
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al auditar riesgo fiscal de proveedor");
            return Result<FiscalRiskAssessmentDto>.Failure(ex.Message);
        }
    }
}
