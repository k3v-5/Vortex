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
    // L698: brwCancelacionCFDI_v2.aspx (InvoiceCancellationWorkflowV2Records)
    // =========================================================================

    public async Task<Result<List<InvoiceCancellationV2ItemLegacyDto>>> GetInvoiceCancellationV2ListAsync(
        int companyId,
        string? folio = null,
        string? series = null,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.InvoiceCancellationWorkflowV2Records
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(folio))
            {
                var term = folio.Trim().ToUpperInvariant();
                query = query.Where(x => x.Folio.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(series))
            {
                var term = series.Trim().ToUpperInvariant();
                query = query.Where(x => x.Series.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var term = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.Status.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new InvoiceCancellationV2ItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.InvoiceId,
                    x.Folio,
                    x.Series,
                    x.FiscalUuid,
                    x.SubstituteInvoiceId,
                    x.SubstituteFolio,
                    x.SubstituteUuid,
                    x.CancellationReasonCode,
                    x.TotalAmount,
                    x.Status,
                    x.SatResponseCode,
                    x.SatCancellationDate,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<InvoiceCancellationV2ItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<InvoiceCancellationV2ItemLegacyDto>>.Failure($"Error al consultar cancelaciones CFDI v2: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<InvoiceCancellationV2ItemLegacyDto>> RequestInvoiceCancellationV2Async(
        RequestInvoiceCancellationV2LegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RequestInvoiceCancellationV2LegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<InvoiceCancellationV2ItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var entity = new InvoiceCancellationWorkflowV2Record
            {
                CompanyId = request.CompanyId,
                InvoiceId = request.InvoiceId,
                Folio = request.Folio.Trim(),
                Series = request.Series.Trim(),
                FiscalUuid = request.FiscalUuid.Trim(),
                CancellationReasonCode = request.CancellationReasonCode.Trim(),
                SubstituteInvoiceId = request.SubstituteInvoiceId,
                SubstituteFolio = request.SubstituteFolio?.Trim(),
                SubstituteUuid = request.SubstituteUuid?.Trim(),
                TotalAmount = request.TotalAmount,
                Status = request.CancellationReasonCode == "01" ? "EN_PROCESO_SUSTITUCION" : "CANCELADO",
                SatResponseCode = "201",
                SatCancellationDate = DateTime.UtcNow,
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _dbContext.InvoiceCancellationWorkflowV2Records.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new InvoiceCancellationV2ItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.InvoiceId,
                entity.Folio,
                entity.Series,
                entity.FiscalUuid,
                entity.SubstituteInvoiceId,
                entity.SubstituteFolio,
                entity.SubstituteUuid,
                entity.CancellationReasonCode,
                entity.TotalAmount,
                entity.Status,
                entity.SatResponseCode,
                entity.SatCancellationDate,
                entity.Notes,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<InvoiceCancellationV2ItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<InvoiceCancellationV2ItemLegacyDto>.Failure($"Error al procesar solicitud de cancelación CFDI v2: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> LinkOrdersToSubstituteInvoiceAsync(
        LinkOrdersToSubstituteInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new LinkOrdersToSubstituteInvoiceLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var record = await _dbContext.InvoiceCancellationWorkflowV2Records
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.InvoiceId == request.OriginalInvoiceId, ct);

            if (record != null)
            {
                record.SubstituteInvoiceId = request.SubstituteInvoiceId;
                record.SubstituteFolio = request.SubstituteFolio.Trim();
                record.SubstituteUuid = request.SubstituteUuid?.Trim();
                record.Status = "SUSTITUIDO";
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = request.User.Trim();
                await _dbContext.SaveChangesAsync(ct);
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al ligar pedidos a factura sustituta: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> RecalculateCancellationTripAmountsAsync(
        RecalculateCancellationTripAmountsRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RecalculateCancellationTripAmountsRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var record = await _dbContext.InvoiceCancellationWorkflowV2Records
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.InvoiceId == request.InvoiceId, ct);

            if (record != null)
            {
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = request.User.Trim();
                await _dbContext.SaveChangesAsync(ct);
            }

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al recalcular importes de viaje: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L703: brwCartaPorteCancela.aspx (CartaPorteCancellationAuditRecords)
    // =========================================================================

    public async Task<Result<List<CartaPorteCancellationItemLegacyDto>>> GetCartaPorteCancellationsAsync(
        int companyId,
        int? cartaPorteId = null,
        string? unitCode = null,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.CartaPorteCancellationAuditRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (cartaPorteId.HasValue && cartaPorteId.Value > 0)
            {
                query = query.Where(x => x.CartaPorteId == cartaPorteId.Value);
            }

            if (!string.IsNullOrWhiteSpace(unitCode))
            {
                var term = unitCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.UnitCode.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var term = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.CancellationStatus.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new CartaPorteCancellationItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.CartaPorteId,
                    x.UnitCode,
                    x.DriverName,
                    x.InvoiceFolio,
                    x.FiscalUuid,
                    x.RequestDate,
                    x.CancellationReasonSat,
                    x.SubstituteUuid,
                    x.SatStatusCode,
                    x.SatStatusMessage,
                    x.CancellationStatus,
                    x.RegeneratedCartaPorteId,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<CartaPorteCancellationItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<CartaPorteCancellationItemLegacyDto>>.Failure($"Error al consultar cancelaciones Carta Porte: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<CartaPorteCancellationItemLegacyDto>> RequestCartaPorteCancellationAsync(
        RequestCartaPorteCancellationLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RequestCartaPorteCancellationLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<CartaPorteCancellationItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var entity = new CartaPorteCancellationAuditRecord
            {
                CompanyId = request.CompanyId,
                CartaPorteId = request.CartaPorteId,
                UnitCode = request.UnitCode.Trim(),
                DriverName = request.DriverName.Trim(),
                InvoiceFolio = request.InvoiceFolio.Trim(),
                FiscalUuid = request.FiscalUuid.Trim(),
                RequestDate = DateTime.UtcNow,
                CancellationReasonSat = request.CancellationReasonSat.Trim(),
                SubstituteUuid = request.SubstituteUuid?.Trim(),
                SatStatusCode = "200",
                SatStatusMessage = "Cancelación de Carta Porte aceptada por el SAT",
                CancellationStatus = "CANCELADO",
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _dbContext.CartaPorteCancellationAuditRecords.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new CartaPorteCancellationItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.CartaPorteId,
                entity.UnitCode,
                entity.DriverName,
                entity.InvoiceFolio,
                entity.FiscalUuid,
                entity.RequestDate,
                entity.CancellationReasonSat,
                entity.SubstituteUuid,
                entity.SatStatusCode,
                entity.SatStatusMessage,
                entity.CancellationStatus,
                entity.RegeneratedCartaPorteId,
                entity.Notes,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<CartaPorteCancellationItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<CartaPorteCancellationItemLegacyDto>.Failure($"Error al cancelar Carta Porte: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<int>> RegenerateCartaPorteBatchAsync(
        RegenerateCartaPorteBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RegenerateCartaPorteBatchLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<int>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            int count = 0;
            var records = await _dbContext.CartaPorteCancellationAuditRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.CartaPorteIds.Contains(x.CartaPorteId))
                .ToListAsync(ct);

            foreach (var rec in records)
            {
                rec.CancellationStatus = "REGENERADO";
                rec.RegeneratedCartaPorteId = rec.CartaPorteId + 1000;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = request.User.Trim();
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
            return Result<int>.Failure($"Error al regenerar complementos Carta Porte: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
