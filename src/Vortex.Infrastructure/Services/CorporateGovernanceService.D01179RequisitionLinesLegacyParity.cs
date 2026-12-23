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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<RequisitionLineReportRowLegacyDto>>> QueryRequisitionLineReportLegacyAsync(
        int companyId,
        int? requisitionNumber = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? requesterName = null,
        string? destinationName = null,
        string? productCode = null,
        string? productName = null,
        int? statusCode = null,
        int? warehouseId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<RequisitionLineReportRowLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.RequisitionLineReportLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (requisitionNumber.HasValue && requisitionNumber.Value > 0)
            query = query.Where(r => r.RequisitionNumber == requisitionNumber.Value);

        if (startDateUtc.HasValue)
        {
            var s = startDateUtc.Value.Date;
            query = query.Where(r => r.RequisitionDateUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var eExclusive = endDateUtc.Value.Date.AddDays(1);
            query = query.Where(r => r.RequisitionDateUtc < eExclusive);
        }

        if (!string.IsNullOrWhiteSpace(requesterName))
        {
            var req = requesterName.Trim().ToUpperInvariant();
            query = query.Where(r => r.RequesterName != null && r.RequesterName.ToUpper().Contains(req));
        }

        if (!string.IsNullOrWhiteSpace(destinationName))
        {
            var dst = destinationName.Trim().ToUpperInvariant();
            query = query.Where(r => r.DestinationName != null && r.DestinationName.ToUpper().Contains(dst));
        }

        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var c = productCode.Trim().ToUpperInvariant();
            query = query.Where(r => r.ProductCode != null && r.ProductCode.ToUpper().Contains(c));
        }

        if (!string.IsNullOrWhiteSpace(productName))
        {
            var p = productName.Trim().ToUpperInvariant();
            query = query.Where(r => r.ProductName != null && r.ProductName.ToUpper().Contains(p));
        }

        if (statusCode.HasValue && statusCode.Value > 0)
            query = query.Where(r => r.StatusCode == statusCode.Value);

        if (warehouseId.HasValue && warehouseId.Value > 0)
            query = query.Where(r => r.WarehouseId == warehouseId.Value);

        var rows = await query
            .OrderByDescending(r => r.RequisitionDateUtc)
            .ThenByDescending(r => r.RequisitionNumber)
            .ToListAsync(ct);

        return Result<List<RequisitionLineReportRowLegacyDto>>.Success(
            rows.Select(MapRequisitionLineToDto).ToList());
    }

    public async Task<Result<List<RequisitionLineReportRowLegacyDto>>> ExportRequisitionLineReportLegacyAsync(
        int companyId,
        int? requisitionNumber = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? requesterName = null,
        string? destinationName = null,
        string? productCode = null,
        string? productName = null,
        int? statusCode = null,
        int? warehouseId = null,
        CancellationToken ct = default)
    {
        var list = await QueryRequisitionLineReportLegacyAsync(
            companyId, requisitionNumber, startDateUtc, endDateUtc, requesterName, destinationName, productCode, productName, statusCode, warehouseId, ct);
        if (!list.IsSuccess)
            return list;

        if (list.Value!.Count == 0)
            return Result<List<RequisitionLineReportRowLegacyDto>>.Failure("No hay registros ha Exportar", "NO_ROWS_TO_EXPORT");

        return list;
    }

    public async Task<Result<RequisitionLineReportRowLegacyDto>> SaveRequisitionLineReportLegacyAsync(
        SaveRequisitionLineReportLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveRequisitionLineReportLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<RequisitionLineReportRowLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var statusDesc = request.StatusCode switch
        {
            1 => "Pendiente de Surtir",
            2 => "Surtida",
            3 => "Parcialmente Surtida",
            _ => "Pendiente de Surtir"
        };

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new RequisitionLineReportLegacyRecord
        {
            CompanyId = request.CompanyId,
            RequisitionNumber = request.RequisitionNumber,
            RequisitionDateUtc = request.RequisitionDateUtc.Date,
            RequesterName = (request.RequesterName ?? string.Empty).Trim(),
            DestinationName = (request.DestinationName ?? string.Empty).Trim(),
            ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
            ProductName = request.ProductName.Trim(),
            StatusCode = request.StatusCode is >= 1 and <= 3 ? request.StatusCode : 1,
            StatusDescription = statusDesc,
            WarehouseId = request.WarehouseId,
            WarehouseName = (request.WarehouseName ?? string.Empty).Trim(),
            UnitOfMeasure = string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PZA" : request.UnitOfMeasure.Trim().ToUpperInvariant(),
            UnitPrice = request.UnitPrice,
            RequestedQuantity = request.RequestedQuantity,
            SuppliedQuantity = request.SuppliedQuantity,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _dbContext.RequisitionLineReportLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<RequisitionLineReportRowLegacyDto>.Success(MapRequisitionLineToDto(entity));
    }

    private static RequisitionLineReportRowLegacyDto MapRequisitionLineToDto(RequisitionLineReportLegacyRecord r) => new(
        r.Id, r.CompanyId, r.RequisitionNumber, r.RequisitionDateUtc, r.RequesterName, r.DestinationName,
        r.ProductCode, r.ProductName, r.StatusCode, r.StatusDescription, r.WarehouseId, r.WarehouseName,
        r.UnitOfMeasure, r.UnitPrice, r.RequestedQuantity, r.SuppliedQuantity);
}
