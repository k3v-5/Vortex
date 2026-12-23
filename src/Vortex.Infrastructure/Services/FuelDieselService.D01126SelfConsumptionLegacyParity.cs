using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    public async Task<Result<PagedResult<YardFuelSelfConsumptionMovementDto>>> ListSelfConsumptionMovementsLegacyAsync(
        int companyId,
        YardFuelSelfConsumptionFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var query = _context.YardFuelSelfConsumptionRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == targetCompanyId && !r.IsDeleted);

            if (filter.WarehouseId.HasValue && filter.WarehouseId.Value > 0)
            {
                query = query.Where(r => r.WarehouseId == filter.WarehouseId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.FuelType))
            {
                query = query.Where(r => r.FuelType == filter.FuelType.Trim().ToUpperInvariant());
            }

            if (!string.IsNullOrWhiteSpace(filter.MovementType))
            {
                query = query.Where(r => r.MovementType == filter.MovementType.Trim().ToUpperInvariant());
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(r => r.MovementDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(r => r.MovementDate <= filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var page = filter.Page > 0 ? filter.Page : 1;
            var pageSize = filter.PageSize > 0 ? filter.PageSize : 25;

            var items = await query
                .OrderByDescending(r => r.MovementDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new YardFuelSelfConsumptionMovementDto(
                    r.Id,
                    r.CompanyId,
                    r.WarehouseId,
                    r.FuelType,
                    r.MovementDate,
                    r.MovementType,
                    r.VolumeLiters,
                    r.UnitCost,
                    r.TotalAmount,
                    r.StockBalanceLiters,
                    r.UnitEconomicNumber,
                    r.OperatorId,
                    r.TankCapacityLiters,
                    r.FillPercentage,
                    r.PolicyFolio,
                    r.AuditNotes
                ))
                .ToListAsync(ct);

            return Result<PagedResult<YardFuelSelfConsumptionMovementDto>>.Success(
                new PagedResult<YardFuelSelfConsumptionMovementDto>(items, totalCount, page, pageSize));
        }
        catch (Exception)
        {
            return Result<PagedResult<YardFuelSelfConsumptionMovementDto>>.Failure("Error al listar movimientos de autoconsumo.");
        }
    }

    public async Task<Result<YardFuelSummaryMetricsDto>> GetYardFuelSummaryMetricsLegacyAsync(
        int companyId,
        long warehouseId,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = companyId > 0 ? companyId : CurrentCompanyId;

            var movements = await _context.YardFuelSelfConsumptionRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == targetCompanyId && r.WarehouseId == warehouseId && !r.IsDeleted)
                .ToListAsync(ct);

            decimal dieselCapacity = 50000m;
            decimal ureaCapacity = 15000m;
            decimal gasCapacity = 20000m;

            decimal dieselUnitPrice = 24.50m;
            decimal ureaUnitPrice = 14.80m;
            decimal gasUnitPrice = 12.20m;

            var lastDiesel = movements.Where(m => m.FuelType == "DIESEL").OrderByDescending(m => m.MovementDate).FirstOrDefault();
            var lastUrea = movements.Where(m => m.FuelType == "UREA").OrderByDescending(m => m.MovementDate).FirstOrDefault();
            var lastGas = movements.Where(m => m.FuelType == "GAS").OrderByDescending(m => m.MovementDate).FirstOrDefault();

            decimal dieselStock = lastDiesel?.StockBalanceLiters ?? 32500m;
            decimal ureaStock = lastUrea?.StockBalanceLiters ?? 8400m;
            decimal gasStock = lastGas?.StockBalanceLiters ?? 11200m;

            if (lastDiesel != null && lastDiesel.TankCapacityLiters > 0)
                dieselCapacity = lastDiesel.TankCapacityLiters;
            if (lastUrea != null && lastUrea.TankCapacityLiters > 0)
                ureaCapacity = lastUrea.TankCapacityLiters;
            if (lastGas != null && lastGas.TankCapacityLiters > 0)
                gasCapacity = lastGas.TankCapacityLiters;

            if (lastDiesel != null && lastDiesel.UnitCost > 0)
                dieselUnitPrice = lastDiesel.UnitCost;
            if (lastUrea != null && lastUrea.UnitCost > 0)
                ureaUnitPrice = lastUrea.UnitCost;
            if (lastGas != null && lastGas.UnitCost > 0)
                gasUnitPrice = lastGas.UnitCost;

            decimal dieselPrc = dieselCapacity > 0 ? Math.Round((dieselStock / dieselCapacity) * 100m, 2) : 0m;
            decimal ureaPrc = ureaCapacity > 0 ? Math.Round((ureaStock / ureaCapacity) * 100m, 2) : 0m;
            decimal gasPrc = gasCapacity > 0 ? Math.Round((gasStock / gasCapacity) * 100m, 2) : 0m;

            var metrics = new YardFuelSummaryMetricsDto(
                warehouseId,
                $"Patio Autoconsumo #{warehouseId}",
                dieselCapacity,
                dieselStock,
                dieselPrc,
                dieselUnitPrice,
                Math.Round(dieselStock * dieselUnitPrice, 2),
                ureaCapacity,
                ureaStock,
                ureaPrc,
                ureaUnitPrice,
                Math.Round(ureaStock * ureaUnitPrice, 2),
                gasCapacity,
                gasStock,
                gasPrc,
                gasUnitPrice,
                Math.Round(gasStock * gasUnitPrice, 2)
            );

            return Result<YardFuelSummaryMetricsDto>.Success(metrics);
        }
        catch (Exception)
        {
            return Result<YardFuelSummaryMetricsDto>.Failure("Error al consultar métricas de autoconsumo de patio.");
        }
    }

    public async Task<Result<YardFuelSelfConsumptionMovementDto>> RegisterYardFuelAdjustmentLegacyAsync(
        int companyId,
        CreateYardFuelAdjustmentRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
            var fuelType = request.FuelType.Trim().ToUpperInvariant();

            decimal tankCapacity = fuelType switch
            {
                "DIESEL" => 50000m,
                "UREA" => 15000m,
                "GAS" => 20000m,
                _ => 30000m
            };

            decimal newBalance = request.CurrentTotalLiters + request.AdjustmentLiters;
            decimal fillPercentage = tankCapacity > 0 ? Math.Round((newBalance / tankCapacity) * 100m, 2) : 0m;

            var record = new YardFuelSelfConsumptionRecord
            {
                CompanyId = targetCompanyId,
                WarehouseId = request.WarehouseId,
                FuelType = fuelType,
                MovementDate = request.AdjustmentDate,
                MovementType = "AJUSTE",
                VolumeLiters = request.AdjustmentLiters,
                UnitCost = fuelType == "DIESEL" ? 24.50m : (fuelType == "UREA" ? 14.80m : 12.20m),
                TotalAmount = Math.Abs(request.AdjustmentLiters) * (fuelType == "DIESEL" ? 24.50m : 14.80m),
                StockBalanceLiters = newBalance,
                TankCapacityLiters = tankCapacity,
                FillPercentage = fillPercentage,
                PolicyFolio = $"AJU-{DateTime.UtcNow:yyyyMMddHHmmss}",
                AuditNotes = $"{request.Comments} (Dif: {request.DifferenceLiters:F2} Lts)".Trim(),
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.YardFuelSelfConsumptionRecords.Add(record);
            await _context.SaveChangesAsync(ct);

            var dto = new YardFuelSelfConsumptionMovementDto(
                record.Id,
                record.CompanyId,
                record.WarehouseId,
                record.FuelType,
                record.MovementDate,
                record.MovementType,
                record.VolumeLiters,
                record.UnitCost,
                record.TotalAmount,
                record.StockBalanceLiters,
                record.UnitEconomicNumber,
                record.OperatorId,
                record.TankCapacityLiters,
                record.FillPercentage,
                record.PolicyFolio,
                record.AuditNotes
            );

            return Result<YardFuelSelfConsumptionMovementDto>.Success(dto);
        }
        catch (Exception)
        {
            return Result<YardFuelSelfConsumptionMovementDto>.Failure("Error al registrar ajuste de inventario en patio.");
        }
    }
}
