using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedInventoryService
{
    public async Task<PagedResult<WarehouseStockTransferDto>> GetStockTransfersAsync(
        int companyId, int page, int pageSize, string? status = null, CancellationToken ct = default)
    {

        var query = _dbContext.WarehouseStockTransfers
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.TransferStatus == status);

        int total = await query.CountAsync(ct);
        var transfers = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var transferIds = transfers.Select(t => t.Id).ToList();
        var allItems = await _dbContext.WarehouseStockTransferItems
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && transferIds.Contains(i.WarehouseStockTransferId))
            .ToListAsync(ct);

        var resultList = transfers.Select(t => new WarehouseStockTransferDto(
            t.Id,
            t.CompanyId,
            t.TransferFolio,
            t.OriginWarehouseId,
            t.OriginWarehouseName,
            t.DestinationWarehouseId,
            t.DestinationWarehouseName,
            t.ShippingTrackingNumber,
            t.CarrierName,
            t.SecuritySealNumber,
            t.TransferStatus,
            t.ShippedAtUtc,
            t.ReceivedAtUtc,
            t.SentByUserName,
            t.ReceivedByUserName,
            t.TotalItemsCount,
            t.TotalEstimatedCost,
            t.TransferReasonNotes,
            t.CreatedAtUtc,
            allItems.Where(i => i.WarehouseStockTransferId == t.Id).Select(i => new WarehouseStockTransferItemDto(
                i.Id,
                i.ProductId,
                i.ProductCode,
                i.ProductName,
                i.QuantityShipped,
                i.QuantityReceived,
                i.VarianceShrinkage,
                i.UnitOfMeasure,
                i.UnitCost,
                i.ItemStatus
            )).ToList()
        )).ToList();

        return PagedResult<WarehouseStockTransferDto>.Create(resultList, page, pageSize, total);
    }

    public async Task<Result<WarehouseStockTransferDto>> GetStockTransferByIdAsync(int companyId, int transferId, CancellationToken ct = default)
    {

        var t = await _dbContext.WarehouseStockTransfers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == transferId, ct);

        if (t == null)
            return Result<WarehouseStockTransferDto>.Failure("No se encontró el traspaso de almacén solicitado.");

        var items = await _dbContext.WarehouseStockTransferItems
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && i.WarehouseStockTransferId == transferId)
            .Select(i => new WarehouseStockTransferItemDto(
                i.Id,
                i.ProductId,
                i.ProductCode,
                i.ProductName,
                i.QuantityShipped,
                i.QuantityReceived,
                i.VarianceShrinkage,
                i.UnitOfMeasure,
                i.UnitCost,
                i.ItemStatus
            ))
            .ToListAsync(ct);

        return Result<WarehouseStockTransferDto>.Success(new WarehouseStockTransferDto(
            t.Id,
            t.CompanyId,
            t.TransferFolio,
            t.OriginWarehouseId,
            t.OriginWarehouseName,
            t.DestinationWarehouseId,
            t.DestinationWarehouseName,
            t.ShippingTrackingNumber,
            t.CarrierName,
            t.SecuritySealNumber,
            t.TransferStatus,
            t.ShippedAtUtc,
            t.ReceivedAtUtc,
            t.SentByUserName,
            t.ReceivedByUserName,
            t.TotalItemsCount,
            t.TotalEstimatedCost,
            t.TransferReasonNotes,
            t.CreatedAtUtc,
            items
        ));
    }

    public async Task<Result<WarehouseStockTransferDto>> CreateStockTransferAsync(int companyId, CreateStockTransferRequest request, CancellationToken ct = default)
    {

        decimal totalItemsCount = request.Items.Sum(i => i.QuantityShipped);
        decimal totalEstimatedCost = request.Items.Sum(i => i.QuantityShipped * i.UnitCost);

        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedInventoryPolicy>(companyId);

        string seal = request.SecuritySealNumber ?? string.Empty;
        if (policy.RequiresDualAuthorizationForTransfers(totalEstimatedCost) && string.IsNullOrWhiteSpace(seal))
        {
            seal = $"SEAL-AUTO-{RandomNumberGenerator.GetInt32(100000, 999999)}";
        }

        var folio = $"TRP-{DateTime.UtcNow:yyyyMMdd}-{RandomNumberGenerator.GetInt32(1000, 9999)}";

        var transfer = new WarehouseStockTransfer
        {
            CompanyId = companyId,
            TransferFolio = folio,
            OriginWarehouseId = request.OriginWarehouseId,
            OriginWarehouseName = request.OriginWarehouseName,
            DestinationWarehouseId = request.DestinationWarehouseId,
            DestinationWarehouseName = request.DestinationWarehouseName,
            ShippingTrackingNumber = request.ShippingTrackingNumber ?? $"GUIA-{folio}",
            CarrierName = request.CarrierName,
            SecuritySealNumber = seal,
            TransferStatus = "IN_TRANSIT",
            ShippedAtUtc = DateTime.UtcNow,
            SentByUserName = request.SentByUserName,
            TotalItemsCount = totalItemsCount,
            TotalEstimatedCost = totalEstimatedCost,
            TransferReasonNotes = request.TransferReasonNotes ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.SentByUserName
        };

        _dbContext.WarehouseStockTransfers.Add(transfer);
        await _dbContext.SaveChangesAsync(ct);

        foreach (var item in request.Items)
        {
            _dbContext.WarehouseStockTransferItems.Add(new WarehouseStockTransferItem
            {
                CompanyId = companyId,
                WarehouseStockTransferId = transfer.Id,
                ProductId = item.ProductId,
                ProductCode = item.ProductCode,
                ProductName = item.ProductName,
                QuantityShipped = item.QuantityShipped,
                QuantityReceived = 0m,
                VarianceShrinkage = 0m,
                UnitOfMeasure = item.UnitOfMeasure,
                UnitCost = item.UnitCost,
                ItemStatus = "SHIPPED",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.SentByUserName
            });
        }

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Creado traspaso {Folio} de {Origin} a {Dest} por ${Cost:N2} MXN", folio, request.OriginWarehouseName, request.DestinationWarehouseName, totalEstimatedCost);

        return await GetStockTransferByIdAsync(companyId, transfer.Id, ct);
    }

    public async Task<Result<WarehouseStockTransferDto>> ReceiveStockTransferAsync(int companyId, ReceiveStockTransferRequest request, CancellationToken ct = default)
    {

        var transfer = await _dbContext.WarehouseStockTransfers.FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == request.TransferId, ct);
        if (transfer == null)
            return Result<WarehouseStockTransferDto>.Failure("El traspaso especificado no existe.");

        if (transfer.TransferStatus != "IN_TRANSIT")
            return Result<WarehouseStockTransferDto>.Failure($"El traspaso no se encuentra en estatus 'IN_TRANSIT' (estatus actual: {transfer.TransferStatus}).");

        var items = await _dbContext.WarehouseStockTransferItems
            .Where(i => i.CompanyId == companyId && i.WarehouseStockTransferId == request.TransferId)
            .ToListAsync(ct);

        bool hasDifferences = false;
        foreach (var recItem in request.ReceivedItems)
        {
            var line = items.FirstOrDefault(i => i.ProductId == recItem.ProductId);
            if (line != null)
            {
                line.QuantityReceived = recItem.QuantityReceived;
                line.VarianceShrinkage = line.QuantityShipped - recItem.QuantityReceived;
                if (line.VarianceShrinkage != 0m)
                {
                    hasDifferences = true;
                    line.ItemStatus = "RECEIVED_PARTIAL";
                }
                else
                {
                    line.ItemStatus = "RECEIVED_FULL";
                }
                line.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        transfer.TransferStatus = hasDifferences ? "PARTIAL" : "RECEIVED";
        transfer.ReceivedAtUtc = DateTime.UtcNow;
        transfer.ReceivedByUserName = request.ReceivedByUserName;
        transfer.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Recibido traspaso {Folio} por {User}. Estatus: {Status}", transfer.TransferFolio, request.ReceivedByUserName, transfer.TransferStatus);

        return await GetStockTransferByIdAsync(companyId, transfer.Id, ct);
    }

    public async Task<PagedResult<UreaTransferDispersionDto>> GetUreaDispersionsAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {

        var query = _dbContext.UreaTransferDispersions
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId);

        int total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(u => u.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UreaTransferDispersionDto(
                u.Id,
                u.CompanyId,
                u.DispersionFolio,
                u.OriginWarehouseId,
                u.OriginWarehouseName,
                u.DestinationWarehouseId,
                u.DestinationWarehouseName,
                u.LitersDispatched,
                u.LiquidDensityGramsCm3,
                u.ManufacturerBatchNumber,
                u.TankIdentifier,
                u.TargetVehicleEconomicNumber,
                u.VehicleOdometerReading,
                u.UnitPricePerLiter,
                u.TotalCostAmount,
                u.Status,
                u.OperatorOrReceiverName,
                u.DispenserPumpReading,
                u.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<UreaTransferDispersionDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<UreaTransferDispersionDto>> DispatchUreaAsync(int companyId, DispatchUreaRequest request, CancellationToken ct = default)
    {

        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedInventoryPolicy>(companyId);

        if (!policy.ValidateUreaDensity(request.LiquidDensityGramsCm3))
        {
            return Result<UreaTransferDispersionDto>.Failure(
                $"La densidad registrada ({request.LiquidDensityGramsCm3:F4} g/cm³) no cumple la norma ISO 22241 (concentración 32.5% requerida para SCR Euro 5/6) bajo la política tenant.");
        }

        decimal totalAmount = request.LitersDispatched * request.UnitPricePerLiter;
        var folio = $"UREA-{DateTime.UtcNow:yyyyMMdd}-{RandomNumberGenerator.GetInt32(1000, 9999)}";

        var dispersion = new UreaTransferDispersion
        {
            CompanyId = companyId,
            DispersionFolio = folio,
            OriginWarehouseId = request.OriginWarehouseId,
            OriginWarehouseName = request.OriginWarehouseName,
            DestinationWarehouseId = request.DestinationWarehouseId,
            DestinationWarehouseName = request.DestinationWarehouseName,
            LitersDispatched = request.LitersDispatched,
            LiquidDensityGramsCm3 = request.LiquidDensityGramsCm3,
            ManufacturerBatchNumber = request.ManufacturerBatchNumber,
            TankIdentifier = request.TankIdentifier,
            TargetVehicleEconomicNumber = request.TargetVehicleEconomicNumber,
            VehicleOdometerReading = request.VehicleOdometerReading,
            UnitPricePerLiter = request.UnitPricePerLiter,
            TotalCostAmount = totalAmount,
            Status = "DISPATCHED",
            OperatorOrReceiverName = request.OperatorOrReceiverName,
            DispenserPumpReading = request.DispenserPumpReading,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DISPENSER"
        };

        _dbContext.UreaTransferDispersions.Add(dispersion);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Despacho de Urea {Folio}: {Liters} L a ${Total} MXN para unidad {Unit}", folio, request.LitersDispatched, totalAmount, request.TargetVehicleEconomicNumber);

        return Result<UreaTransferDispersionDto>.Success(new UreaTransferDispersionDto(
            dispersion.Id,
            dispersion.CompanyId,
            dispersion.DispersionFolio,
            dispersion.OriginWarehouseId,
            dispersion.OriginWarehouseName,
            dispersion.DestinationWarehouseId,
            dispersion.DestinationWarehouseName,
            dispersion.LitersDispatched,
            dispersion.LiquidDensityGramsCm3,
            dispersion.ManufacturerBatchNumber,
            dispersion.TankIdentifier,
            dispersion.TargetVehicleEconomicNumber,
            dispersion.VehicleOdometerReading,
            dispersion.UnitPricePerLiter,
            dispersion.TotalCostAmount,
            dispersion.Status,
            dispersion.OperatorOrReceiverName,
            dispersion.DispenserPumpReading,
            dispersion.CreatedAtUtc
        ));
    }
}
