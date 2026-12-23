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
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<List<DirectWarehouseReceiptDto>>> GetDirectWarehouseReceiptsAsync(int companyId, DateTime? fromDate = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.DirectWarehouseReceipts
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (fromDate.HasValue)
            {
                query = query.Where(d => d.ReceiptDate >= fromDate.Value);
            }

            var receipts = await query
                .OrderByDescending(d => d.ReceiptDate)
                .Select(d => new DirectWarehouseReceiptDto(
                    d.Id,
                    d.CompanyId,
                    d.ReceiptFolio,
                    d.SupplierId,
                    d.SupplierName,
                    d.WarehouseId,
                    d.WarehouseName,
                    d.ReceiptDate,
                    d.ReferenceDocumentNumber,
                    d.TotalAmount,
                    d.ReasonForDirectEntry,
                    d.VehicleUnitId,
                    d.VehicleEconomicNumber,
                    d.ReceivedByWorkerName,
                    d.Status,
                    d.Notes))
                .ToListAsync(ct);

            return Result<List<DirectWarehouseReceiptDto>>.Success(receipts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar recepciones directas de almacén para empresa {CompanyId}", companyId);
            return Result<List<DirectWarehouseReceiptDto>>.Failure($"Error al consultar entradas directas: {ex.Message}");
        }
    }

    public async Task<Result<DirectWarehouseReceiptDto>> CreateDirectWarehouseReceiptAsync(CreateDirectWarehouseReceiptRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISupplierProcurementPolicy>(companyId);
            if (!policy.ValidateDirectWarehouseReceipt(request.TotalAmount, request.ReasonForDirectEntry, out var policyError))
            {
                return Result<DirectWarehouseReceiptDto>.Failure(policyError);
            }

            var receipt = new DirectWarehouseReceipt
            {
                CompanyId = companyId,
                ReceiptFolio = request.ReceiptFolio,
                SupplierId = request.SupplierId,
                SupplierName = request.SupplierName,
                WarehouseId = request.WarehouseId,
                WarehouseName = request.WarehouseName,
                ReceiptDate = DateTime.UtcNow,
                ReferenceDocumentNumber = request.ReferenceDocumentNumber,
                TotalAmount = request.TotalAmount,
                ReasonForDirectEntry = request.ReasonForDirectEntry,
                VehicleUnitId = request.VehicleUnitId,
                VehicleEconomicNumber = request.VehicleEconomicNumber,
                ReceivedByWorkerName = request.ReceivedByWorkerName,
                Status = "RECIBIDO",
                Notes = request.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.DirectWarehouseReceipts.Add(receipt);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new DirectWarehouseReceiptDto(
                receipt.Id,
                receipt.CompanyId,
                receipt.ReceiptFolio,
                receipt.SupplierId,
                receipt.SupplierName,
                receipt.WarehouseId,
                receipt.WarehouseName,
                receipt.ReceiptDate,
                receipt.ReferenceDocumentNumber,
                receipt.TotalAmount,
                receipt.ReasonForDirectEntry,
                receipt.VehicleUnitId,
                receipt.VehicleEconomicNumber,
                receipt.ReceivedByWorkerName,
                receipt.Status,
                receipt.Notes
            );

            return Result<DirectWarehouseReceiptDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar entrada directa de almacén {ReceiptFolio}", request.ReceiptFolio);
            return Result<DirectWarehouseReceiptDto>.Failure($"Error al registrar entrada directa: {ex.Message}");
        }
    }
}
