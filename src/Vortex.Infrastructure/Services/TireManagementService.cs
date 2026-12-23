using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class TireManagementService : ITireManagementService
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public TireManagementService(
        VortexDbContext context,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
    private ITireManagementPolicy CurrentPolicy => _policyProvider.GetPolicy<ITireManagementPolicy>(CurrentCompanyId);

    public async Task<Result<TireManagementSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var tires = await _context.VehicleTireAssets
            .AsNoTracking()
            .Where(t => t.CompanyId == CurrentCompanyId && !t.IsDeleted)
            .ToListAsync(cancellationToken);

        var tpmsReadings = await _context.TireTpmsSensors
            .AsNoTracking()
            .Where(s => s.CompanyId == CurrentCompanyId && !s.IsDeleted)
            .ToListAsync(cancellationToken);

        int totalTires = tires.Count;
        int mounted = tires.Count(t => t.Status == "MONTADA_UNIDAD");
        int stock = tires.Count(t => t.Status == "STOCK_ALMACEN");
        int inRetread = tires.Count(t => t.Status == "EN_RENOVADO");
        int criticalWear = tires.Count(t => t.CurrentTreadDepthMm <= CurrentPolicy.MinimumTreadDepthMmForRetirement);
        int warningWear = tires.Count(t => t.CurrentTreadDepthMm > CurrentPolicy.MinimumTreadDepthMmForRetirement && t.CurrentTreadDepthMm <= CurrentPolicy.WarningTreadDepthMmForRotation);

        int activeTpmsAlerts = tpmsReadings.Count(s => s.AlertStatus != "NORMAL");
        int unitsLocked = tpmsReadings.Where(s => s.RequiresDispatchLockout).Select(s => s.UnitId).Distinct().Count();

        decimal avgTreadDepth = totalTires > 0 ? Math.Round(tires.Average(t => t.CurrentTreadDepthMm), 2) : 0m;
        decimal avgCpk = totalTires > 0 ? Math.Round(tires.Where(t => t.CostPerKm > 0).DefaultIfEmpty().Average(t => t?.CostPerKm ?? 0m), 4) : 0m;

        var summary = new TireManagementSummaryDto(
            totalTires,
            mounted,
            stock,
            inRetread,
            criticalWear,
            warningWear,
            activeTpmsAlerts,
            unitsLocked,
            avgTreadDepth,
            avgCpk
        );

        return Result<TireManagementSummaryDto>.Success(summary);
    }

    public async Task<Result<IReadOnlyList<TireAssetDto>>> GetTiresAsync(string? status = null, string? axleType = null, CancellationToken cancellationToken = default)
    {
        var query = _context.VehicleTireAssets
            .AsNoTracking()
            .Where(t => t.CompanyId == CurrentCompanyId && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(axleType))
        {
            query = query.Where(t => t.RecommendedAxleType == axleType);
        }

        var list = await query
            .OrderBy(t => t.TireCode)
            .Select(t => MapToDto(t))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TireAssetDto>>.Success(list);
    }

    public async Task<Result<TireAssetDto>> GetTireByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var tire = await _context.VehicleTireAssets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == CurrentCompanyId && !t.IsDeleted, cancellationToken);

        if (tire == null)
            return Result<TireAssetDto>.Failure($"Neumático con ID {id} no encontrado.");

        return Result<TireAssetDto>.Success(MapToDto(tire));
    }

    public async Task<Result<TireAssetDto>> CreateTireAsync(CreateTireAssetRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _context.VehicleTireAssets
            .AnyAsync(t => t.CompanyId == CurrentCompanyId && t.TireCode == request.TireCode && !t.IsDeleted, cancellationToken);

        if (exists)
            return Result<TireAssetDto>.Failure($"Ya existe un neumático con el código {request.TireCode}.");

        var tire = new VehicleTireAsset
        {
            CompanyId = CurrentCompanyId,
            TireCode = request.TireCode.Trim(),
            DotSerialNumber = request.DotSerialNumber.Trim(),
            Brand = request.Brand.Trim(),
            Model = request.Model.Trim(),
            SizeSpecification = request.SizeSpecification.Trim(),
            RecommendedAxleType = request.RecommendedAxleType.Trim(),
            PurchaseCost = request.PurchaseCost,
            PurchaseDateUtc = request.PurchaseDateUtc ?? DateTime.UtcNow,
            PurchaseInvoiceFolio = request.PurchaseInvoiceFolio,
            SupplierName = request.SupplierName,
            OriginalTreadDepthMm = request.OriginalTreadDepthMm,
            CurrentTreadDepthMm = request.OriginalTreadDepthMm,
            RetreadCycleCount = 0,
            AccumulatedKm = 0,
            CostPerKm = 0.0m,
            Status = "STOCK_ALMACEN",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TireAdmin"
        };

        _context.VehicleTireAssets.Add(tire);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TireAssetDto>.Success(MapToDto(tire));
    }

    private static TireAssetDto MapToDto(VehicleTireAsset t) => new(
        t.Id,
        t.CompanyId,
        t.TireCode,
        t.DotSerialNumber,
        t.Brand,
        t.Model,
        t.SizeSpecification,
        t.RecommendedAxleType,
        t.PurchaseCost,
        t.PurchaseDateUtc,
        t.PurchaseInvoiceFolio,
        t.SupplierName,
        t.OriginalTreadDepthMm,
        t.CurrentTreadDepthMm,
        t.RetreadCycleCount,
        t.AccumulatedKm,
        t.CostPerKm,
        t.Status,
        t.CurrentUnitId,
        t.CurrentUnitEconomicNumber,
        t.CurrentPositionCode,
        t.CurrentAxleNumber,
        t.MountDateUtc,
        t.MountOdometerKm,
        t.AttachedTpmsSensorMac,
        t.LastKnownPressurePsi,
        t.LastKnownTemperatureCelsius,
        t.LastTelemetryTimestampUtc
    );
}
