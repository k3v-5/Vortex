using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<List<SupplierInvoiceMatchRecordDto>>> GetSupplierInvoiceMatchesAsync(int companyId, string? paymentStatus = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SupplierInvoiceMatchRecords
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId && !i.IsDeleted);

            if (!string.IsNullOrWhiteSpace(paymentStatus))
            {
                query = query.Where(i => i.TreasuryPaymentStatus == paymentStatus);
            }

            var records = await query
                .OrderByDescending(i => i.EmissionDate)
                .Select(i => new SupplierInvoiceMatchRecordDto(
                    i.Id,
                    i.CompanyId,
                    i.FiscalUuid,
                    i.InvoiceSeriesFolio,
                    i.SupplierId,
                    i.SupplierRfc,
                    i.SupplierName,
                    i.PurchaseOrderId,
                    i.PurchaseOrderFolio,
                    i.EmissionDate,
                    i.Subtotal,
                    i.TaxAmount,
                    i.Total,
                    i.Currency,
                    i.TreasuryPaymentStatus,
                    i.ScheduledPaymentDate,
                    i.ProofAttachmentFileName,
                    i.Status))
                .ToListAsync(ct);

            return Result<List<SupplierInvoiceMatchRecordDto>>.Success(records);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar facturas de compras para empresa {CompanyId}", companyId);
            return Result<List<SupplierInvoiceMatchRecordDto>>.Failure($"Error al consultar facturas de proveedor: {ex.Message}");
        }
    }

    public async Task<Result<SupplierInvoiceMatchRecordDto>> MatchSupplierInvoiceAsync(MatchSupplierInvoiceRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var existing = await _dbContext.SupplierInvoiceMatchRecords
                .FirstOrDefaultAsync(i => i.FiscalUuid == request.FiscalUuid && i.CompanyId == companyId && !i.IsDeleted, ct);

            if (existing != null)
            {
                return Result<SupplierInvoiceMatchRecordDto>.Failure($"El UUID fiscal {request.FiscalUuid} ya fue registrado y conciliado previamente.");
            }

            var record = new SupplierInvoiceMatchRecord
            {
                CompanyId = companyId,
                FiscalUuid = request.FiscalUuid,
                InvoiceSeriesFolio = request.InvoiceSeriesFolio,
                SupplierId = request.SupplierId,
                SupplierRfc = request.SupplierRfc,
                SupplierName = request.SupplierName,
                PurchaseOrderId = request.PurchaseOrderId,
                PurchaseOrderFolio = request.PurchaseOrderFolio,
                EmissionDate = request.EmissionDate,
                Subtotal = request.Subtotal,
                TaxAmount = request.TaxAmount,
                Total = request.Total,
                Currency = request.Currency,
                TreasuryPaymentStatus = "PROGRAMADO",
                ScheduledPaymentDate = DateTime.UtcNow.AddDays(15),
                ProofAttachmentFileName = request.ProofAttachmentFileName,
                Status = "VALIDADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.SupplierInvoiceMatchRecords.Add(record);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplierInvoiceMatchRecordDto(
                record.Id,
                record.CompanyId,
                record.FiscalUuid,
                record.InvoiceSeriesFolio,
                record.SupplierId,
                record.SupplierRfc,
                record.SupplierName,
                record.PurchaseOrderId,
                record.PurchaseOrderFolio,
                record.EmissionDate,
                record.Subtotal,
                record.TaxAmount,
                record.Total,
                record.Currency,
                record.TreasuryPaymentStatus,
                record.ScheduledPaymentDate,
                record.ProofAttachmentFileName,
                record.Status
            );

            return Result<SupplierInvoiceMatchRecordDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conciliar factura fiscal de proveedor {UUID}", request.FiscalUuid);
            return Result<SupplierInvoiceMatchRecordDto>.Failure($"Error al registrar factura: {ex.Message}");
        }
    }

    public async Task<Result<SupplierInvoiceMatchRecordDto>> UpdateInvoicePaymentStatusAsync(UpdateInvoicePaymentStatusRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var record = await _dbContext.SupplierInvoiceMatchRecords
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceMatchId && i.CompanyId == companyId && !i.IsDeleted, ct)
                ?? throw new KeyNotFoundException($"No se encontró el registro de factura con ID {request.InvoiceMatchId}.");

            record.TreasuryPaymentStatus = request.TreasuryPaymentStatus;
            if (request.ScheduledPaymentDate.HasValue)
            {
                record.ScheduledPaymentDate = request.ScheduledPaymentDate.Value;
            }
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplierInvoiceMatchRecordDto(
                record.Id,
                record.CompanyId,
                record.FiscalUuid,
                record.InvoiceSeriesFolio,
                record.SupplierId,
                record.SupplierRfc,
                record.SupplierName,
                record.PurchaseOrderId,
                record.PurchaseOrderFolio,
                record.EmissionDate,
                record.Subtotal,
                record.TaxAmount,
                record.Total,
                record.Currency,
                record.TreasuryPaymentStatus,
                record.ScheduledPaymentDate,
                record.ProofAttachmentFileName,
                record.Status
            );

            return Result<SupplierInvoiceMatchRecordDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estado de pago de factura");
            return Result<SupplierInvoiceMatchRecordDto>.Failure($"Error al actualizar estatus de pago: {ex.Message}");
        }
    }
}
