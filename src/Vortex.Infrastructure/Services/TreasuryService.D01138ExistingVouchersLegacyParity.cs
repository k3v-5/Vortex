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

public partial class TreasuryService
{
    // =========================================================================
    // L711: brwCatalogoPolizasExistentes.aspx (ExistingJournalVoucherCatalog + DetailCfdi)
    // =========================================================================

    public async Task<Result<List<ExistingJournalVoucherCatalogItemLegacyDto>>> GetExistingJournalVouchersAsync(
        int companyId,
        string? journalNumber = null,
        string? voucherType = null,
        string? periodLabel = null,
        string? sourceModule = null,
        string? conciliationStatus = null,
        string? clientName = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<ExistingJournalVoucherCatalogItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _context.ExistingJournalVoucherCatalogRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(journalNumber))
            {
                var term = journalNumber.Trim().ToUpperInvariant();
                query = query.Where(x => x.JournalNumber.ToUpper().Contains(term));
            }
            if (!string.IsNullOrWhiteSpace(voucherType))
            {
                var vt = voucherType.Trim().ToUpperInvariant();
                query = query.Where(x => x.VoucherType.ToUpper() == vt);
            }
            if (!string.IsNullOrWhiteSpace(periodLabel))
            {
                var pl = periodLabel.Trim();
                query = query.Where(x => x.PeriodLabel == pl);
            }
            if (!string.IsNullOrWhiteSpace(sourceModule))
            {
                var sm = sourceModule.Trim().ToUpperInvariant();
                query = query.Where(x => x.SourceModule.ToUpper() == sm);
            }
            if (!string.IsNullOrWhiteSpace(conciliationStatus))
            {
                var cs = conciliationStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.ConciliationStatus.ToUpper() == cs);
            }
            if (!string.IsNullOrWhiteSpace(clientName))
            {
                var cn = clientName.Trim().ToUpperInvariant();
                query = query.Where(x => x.ClientName.ToUpper().Contains(cn));
            }

            var entities = await query
                .OrderByDescending(x => x.VoucherDateUtc)
                .ThenByDescending(x => x.EntryNumber)
                .ToListAsync(ct);

            var list = entities.Select(MapVoucherHeaderDto).ToList();
            return Result<List<ExistingJournalVoucherCatalogItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<ExistingJournalVoucherCatalogItemLegacyDto>>.Failure(
                $"Error al consultar catálogo de pólizas existentes: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>> GetExistingJournalVoucherDetailsAsync(
        int companyId,
        int headerVoucherId,
        string? voucherType = null,
        string? periodLabel = null,
        string? detailStatus = null,
        int? entryNumber = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _context.ExistingJournalVoucherDetailCfdiRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.HeaderVoucherId == headerVoucherId);

            if (!string.IsNullOrWhiteSpace(detailStatus))
            {
                var ds = detailStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.DetailStatus.ToUpper() == ds);
            }

            var entities = await query
                .OrderBy(x => x.ConsecutiveLine)
                .ToListAsync(ct);

            var list = entities.Select(MapVoucherDetailDto).ToList();
            return Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>.Failure(
                $"Error al consultar partidas de póliza existente: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<ExistingJournalVoucherCatalogItemLegacyDto>> ConciliateExistingJournalVoucherAsync(
        ConciliateExistingJournalVoucherLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new ConciliateExistingJournalVoucherLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<ExistingJournalVoucherCatalogItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var header = await _context.ExistingJournalVoucherCatalogRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.HeaderVoucherId, ct);

            if (header == null)
                return Result<ExistingJournalVoucherCatalogItemLegacyDto>.Failure("Póliza existente no encontrada.", "NOT_FOUND");

            var now = DateTime.UtcNow;
            var actor = request.User.Trim();

            header.ConciliationStatus = request.ConciliateAction ? "Conciliada" : "Pendientes";
            header.ConciliatedBy = request.ConciliateAction ? actor : null;
            header.ConciliatedAtUtc = request.ConciliateAction ? now : null;
            header.UpdatedAtUtc = now;
            header.UpdatedBy = actor;

            await _context.SaveChangesAsync(ct);
            return Result<ExistingJournalVoucherCatalogItemLegacyDto>.Success(MapVoucherHeaderDto(header));
        }
        catch (Exception ex)
        {
            return Result<ExistingJournalVoucherCatalogItemLegacyDto>.Failure(
                $"Error al conciliar/desconciliar póliza: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>> ConciliateExistingVoucherDetailAsync(
        ConciliateExistingVoucherDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new ConciliateExistingVoucherDetailLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var detail = await _context.ExistingJournalVoucherDetailCfdiRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.DetailId, ct);

            if (detail == null)
                return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Failure("Partida de póliza no encontrada.", "NOT_FOUND");

            detail.HeaderVoucherId = request.HeaderVoucherId;
            detail.DetailStatus = "Conciliadas";
            detail.UpdatedAtUtc = DateTime.UtcNow;
            detail.UpdatedBy = request.User.Trim();

            await _context.SaveChangesAsync(ct);
            return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Success(MapVoucherDetailDto(detail));
        }
        catch (Exception ex)
        {
            return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Failure(
                $"Error al conciliar partida de póliza: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>> SearchExistingVoucherCfdiDocumentsAsync(
        int companyId,
        string? issuerRfc = null,
        DateTime? documentDate = null,
        string? businessName = null,
        decimal? totalAmount = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            // Paridad estricta con brwCatalogoPolizasExistentes.aspx.cs L97:
            // exige al menos un filtro (RFC, Fecha, RazonSocial o Importe).
            bool hasFilter = !string.IsNullOrWhiteSpace(issuerRfc)
                || documentDate.HasValue
                || !string.IsNullOrWhiteSpace(businessName)
                || totalAmount.HasValue;

            if (!hasFilter)
                return Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>.Success(new List<ExistingJournalVoucherDetailCfdiItemLegacyDto>());

            var query = _context.ExistingJournalVoucherDetailCfdiRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.FiscalUuid != null);

            if (!string.IsNullOrWhiteSpace(issuerRfc))
            {
                var rfc = issuerRfc.Trim().ToUpperInvariant();
                query = query.Where(x => x.IssuerRfc != null && x.IssuerRfc.ToUpper().Contains(rfc));
            }
            if (documentDate.HasValue)
            {
                var dayStart = documentDate.Value.Date;
                var dayEnd = dayStart.AddDays(1);
                query = query.Where(x => x.CreatedAtUtc >= dayStart && x.CreatedAtUtc < dayEnd);
            }
            if (!string.IsNullOrWhiteSpace(businessName))
            {
                var bn = businessName.Trim().ToUpperInvariant();
                query = query.Where(x => x.IssuerBusinessName != null && x.IssuerBusinessName.ToUpper().Contains(bn));
            }
            if (totalAmount.HasValue)
            {
                query = query.Where(x => x.DocumentTotalAmount == totalAmount.Value);
            }

            var entities = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToListAsync(ct);

            var list = entities.Select(MapVoucherDetailDto).ToList();
            return Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<ExistingJournalVoucherDetailCfdiItemLegacyDto>>.Failure(
                $"Error al buscar documentos digitales CFDI: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>> AttachCfdiToExistingVoucherDetailAsync(
        AttachCfdiToExistingVoucherDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new AttachCfdiToExistingVoucherDetailLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var detail = await _context.ExistingJournalVoucherDetailCfdiRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.DetailId, ct);

            if (detail == null)
                return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Failure("Partida de póliza no encontrada.", "NOT_FOUND");

            detail.LinkedVendorInvoiceId = request.VendorInvoiceId;
            detail.FiscalUuid = request.FiscalUuid.Trim().ToUpperInvariant();
            detail.IssuerRfc = request.IssuerRfc.Trim().ToUpperInvariant();
            detail.IssuerBusinessName = request.IssuerBusinessName.Trim();
            detail.VoucherDocumentType = string.IsNullOrWhiteSpace(request.VoucherDocumentType) ? "I" : request.VoucherDocumentType.Trim().ToUpperInvariant();
            detail.DocumentTotalAmount = request.DocumentTotalAmount;
            detail.UpdatedAtUtc = DateTime.UtcNow;
            detail.UpdatedBy = request.User.Trim();

            await _context.SaveChangesAsync(ct);
            return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Success(MapVoucherDetailDto(detail));
        }
        catch (Exception ex)
        {
            return Result<ExistingJournalVoucherDetailCfdiItemLegacyDto>.Failure(
                $"Error al adjuntar CFDI a partida de póliza: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> RemoveCfdiFromExistingVoucherDetailAsync(
        RemoveCfdiFromExistingVoucherDetailLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new RemoveCfdiFromExistingVoucherDetailLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var detail = await _context.ExistingJournalVoucherDetailCfdiRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.DetailId, ct);

            if (detail == null)
                return Result<bool>.Failure("Partida de póliza no encontrada.", "NOT_FOUND");

            detail.LinkedVendorInvoiceId = null;
            detail.FiscalUuid = null;
            detail.IssuerRfc = null;
            detail.IssuerBusinessName = null;
            detail.VoucherDocumentType = null;
            detail.DocumentTotalAmount = 0m;
            detail.UpdatedAtUtc = DateTime.UtcNow;
            detail.UpdatedBy = request.User.Trim();

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure(
                $"Error al desvincular CFDI de partida de póliza: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static ExistingJournalVoucherCatalogItemLegacyDto MapVoucherHeaderDto(ExistingJournalVoucherCatalogRecord x) => new(
        x.Id, x.CompanyId, x.JournalNumber, x.VoucherType, x.PeriodLabel, x.FiscalYear, x.PeriodNumber,
        x.EntryNumber, x.VoucherDateUtc, x.SourceModule, x.ClientName, x.ConciliationStatus,
        x.ConciliatedBy, x.ConciliatedAtUtc, x.CreatedAtUtc, x.CreatedBy);

    private static ExistingJournalVoucherDetailCfdiItemLegacyDto MapVoucherDetailDto(ExistingJournalVoucherDetailCfdiRecord x) => new(
        x.Id, x.CompanyId, x.HeaderVoucherId, x.ConsecutiveLine, x.AccountNumber, x.AccountDescription,
        x.DebitAmount, x.CreditAmount, x.DetailStatus, x.Reference, x.Description,
        x.LinkedVendorInvoiceId, x.FiscalUuid, x.IssuerRfc, x.IssuerBusinessName,
        x.VoucherDocumentType, x.DocumentTotalAmount, x.CreatedAtUtc, x.CreatedBy);
}
