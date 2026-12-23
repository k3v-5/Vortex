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

public partial class TireManagementService
{
    public async Task<Result<TireInspectionLogDto>> CreateInspectionAsync(RecordTireInspectionRequest request, CancellationToken cancellationToken = default)
    {
        var tire = await _context.VehicleTireAssets
            .FirstOrDefaultAsync(t => t.Id == request.TireAssetId && t.CompanyId == CurrentCompanyId && !t.IsDeleted, cancellationToken);

        if (tire == null)
            return Result<TireInspectionLogDto>.Failure($"Neumático con ID {request.TireAssetId} no encontrado.");

        decimal avgDepth = Math.Round((request.OuterTreadDepthMm + request.CenterTreadDepthMm + request.InnerTreadDepthMm) / 3m, 2);

        string lamp = "VERDE";
        string action = "CONTINUAR_OPERACION";

        if (avgDepth <= CurrentPolicy.MinimumTreadDepthMmForRetirement)
        {
            lamp = "ROJO";
            action = "RETIRAR_PARA_RENOVADO";
        }
        else if (avgDepth <= CurrentPolicy.WarningTreadDepthMmForRotation)
        {
            lamp = "AMARILLO";
            action = "ROTAR_PREVENTIVO";
        }

        if (!string.IsNullOrWhiteSpace(request.DetectedDamageType) && request.DetectedDamageType != "NINGUNO")
        {
            if (request.DetectedDamageType.Contains("CORTE") || request.DetectedDamageType.Contains("SEPARACION"))
            {
                lamp = "ROJO";
                action = "RETIRO_INMEDIATO";
            }
        }

        var log = new TireInspectionLog
        {
            CompanyId = CurrentCompanyId,
            TireAssetId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = request.UnitId ?? tire.CurrentUnitId,
            UnitEconomicNumber = request.UnitEconomicNumber ?? tire.CurrentUnitEconomicNumber,
            PositionCode = request.PositionCode ?? tire.CurrentPositionCode,
            InspectionDateUtc = DateTime.UtcNow,
            OdometerAtInspectionKm = request.OdometerAtInspectionKm,
            InspectorName = request.InspectorName.Trim(),
            InspectionYardLocation = request.InspectionYardLocation.Trim(),
            OuterTreadDepthMm = request.OuterTreadDepthMm,
            CenterTreadDepthMm = request.CenterTreadDepthMm,
            InnerTreadDepthMm = request.InnerTreadDepthMm,
            AverageTreadDepthMm = avgDepth,
            MeasuredPressurePsi = request.MeasuredPressurePsi,
            RecommendedPressurePsi = CurrentPolicy.TargetNominalPressurePsi,
            WearPattern = request.WearPattern.Trim(),
            DetectedDamageType = request.DetectedDamageType?.Trim(),
            ActionRecommended = action,
            WearSeverityLamp = lamp,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.InspectorName.Trim()
        };

        tire.CurrentTreadDepthMm = avgDepth;
        tire.LastKnownPressurePsi = request.MeasuredPressurePsi;
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = request.InspectorName.Trim();

        _context.TireInspectionLogs.Add(log);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TireInspectionLogDto>.Success(MapToDto(log));
    }

    public async Task<Result<IReadOnlyList<TireInspectionLogDto>>> GetInspectionsAsync(int? tireId = null, int? unitId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TireInspectionLogs
            .AsNoTracking()
            .Where(i => i.CompanyId == CurrentCompanyId && !i.IsDeleted);

        if (tireId.HasValue)
        {
            query = query.Where(i => i.TireAssetId == tireId.Value);
        }

        if (unitId.HasValue)
        {
            query = query.Where(i => i.UnitId == unitId.Value);
        }

        var list = await query
            .OrderByDescending(i => i.InspectionDateUtc)
            .Select(i => MapToDto(i))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TireInspectionLogDto>>.Success(list);
    }

    public async Task<Result<TireRetreadOrderDto>> CreateRetreadOrderAsync(CreateTireRetreadOrderRequest request, CancellationToken cancellationToken = default)
    {
        var tire = await _context.VehicleTireAssets
            .FirstOrDefaultAsync(t => t.Id == request.TireAssetId && t.CompanyId == CurrentCompanyId && !t.IsDeleted, cancellationToken);

        if (tire == null)
            return Result<TireRetreadOrderDto>.Failure($"Neumático con ID {request.TireAssetId} no encontrado.");

        if (tire.Status == "MONTADA_UNIDAD")
            return Result<TireRetreadOrderDto>.Failure($"El neumático {tire.TireCode} aún está montado en la unidad {tire.CurrentUnitEconomicNumber}. Debe desmontarse antes de enviarse a renovado.");

        var count = await _context.TireRetreadOrders
            .CountAsync(o => o.CompanyId == CurrentCompanyId, cancellationToken);

        string folio = $"REN-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

        var order = new TireRetreadOrder
        {
            CompanyId = CurrentCompanyId,
            RetreadFolio = folio,
            TireAssetId = tire.Id,
            TireCode = tire.TireCode,
            DotSerialNumber = tire.DotSerialNumber,
            PreRetreadCycleCount = tire.RetreadCycleCount,
            RetreadSupplierId = request.RetreadSupplierId,
            RetreadSupplierName = request.RetreadSupplierName.Trim(),
            TreadPatternName = request.TreadPatternName.Trim(),
            TargetTreadDepthMm = request.TargetTreadDepthMm,
            ShippedDateUtc = DateTime.UtcNow,
            RetreadCost = request.RetreadCost,
            WarrantyNotes = request.WarrantyNotes,
            Status = "EN_PROCESO_PLANTA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "RetreadManager"
        };

        tire.Status = "EN_RENOVADO";
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "RetreadManager";

        _context.TireRetreadOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TireRetreadOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<TireRetreadOrderDto>> ReceiveRetreadOrderAsync(int retreadOrderId, ReceiveRetreadOrderRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _context.TireRetreadOrders
            .FirstOrDefaultAsync(o => o.Id == retreadOrderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, cancellationToken);

        if (order == null)
            return Result<TireRetreadOrderDto>.Failure($"Orden de renovado con ID {retreadOrderId} no encontrada.");

        if (order.Status != "EN_PROCESO_PLANTA")
            return Result<TireRetreadOrderDto>.Failure($"La orden {order.RetreadFolio} ya fue recibida o procesada previamente.");

        var tire = await _context.VehicleTireAssets
            .FirstOrDefaultAsync(t => t.Id == order.TireAssetId && t.CompanyId == CurrentCompanyId && !t.IsDeleted, cancellationToken);

        if (tire == null)
            return Result<TireRetreadOrderDto>.Failure("No se encontró el neumático vinculado a la orden.");

        order.ReceivedDateUtc = DateTime.UtcNow;
        order.SupplierCertificateFolio = request.SupplierCertificateFolio?.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;

        if (request.IsCasqueApproved)
        {
            order.Status = "RECIBIDO_APROBADO";
            tire.Status = "STOCK_ALMACEN";
            tire.RetreadCycleCount += 1;
            tire.CurrentTreadDepthMm = request.ActualTreadDepthMm;
            tire.PurchaseCost += order.RetreadCost;
            if (tire.AccumulatedKm > 0)
            {
                tire.CostPerKm = Math.Round(tire.PurchaseCost / tire.AccumulatedKm, 4);
            }
        }
        else
        {
            order.Status = "CASCO_RECHAZADO_ESTRUCTURAL";
            order.RejectionReason = request.RejectionReason ?? "Casco con daño interno no reparable según dictamen de planta.";
            order.ScrappedCasqueCreditAmount = request.ScrappedCasqueCreditAmount;
            tire.Status = "DESECHO_RECHAZADO";
        }

        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "RetreadInspector";

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TireRetreadOrderDto>.Success(MapToDto(order));
    }

    public async Task<Result<IReadOnlyList<TireRetreadOrderDto>>> GetRetreadOrdersAsync(string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TireRetreadOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == CurrentCompanyId && !o.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status == status);
        }

        var list = await query
            .OrderByDescending(o => o.ShippedDateUtc)
            .Select(o => MapToDto(o))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TireRetreadOrderDto>>.Success(list);
    }

    public async Task<Result<TireTpmsSensorTelemetryDto>> IngestTpmsTelemetryAsync(IngestTpmsTelemetryRequest request, CancellationToken cancellationToken = default)
    {
        var evaluation = CurrentPolicy.EvaluateTpmsTelemetry(request.CurrentPressurePsi, request.CurrentTemperatureCelsius, request.IsRapidLeakDetected);

        var telemetry = new TireTpmsSensorTelemetry
        {
            CompanyId = CurrentCompanyId,
            SensorMacAddress = request.SensorMacAddress.Trim(),
            UnitId = request.UnitId,
            UnitEconomicNumber = request.UnitEconomicNumber.Trim(),
            TireAssetId = request.TireAssetId,
            PositionCode = request.PositionCode.Trim(),
            CurrentPressurePsi = request.CurrentPressurePsi,
            CurrentTemperatureCelsius = request.CurrentTemperatureCelsius,
            BatteryPercentage = request.BatteryPercentage,
            IsRapidLeakDetected = request.IsRapidLeakDetected,
            TelemetryTimestampUtc = DateTime.UtcNow,
            AlertStatus = evaluation.AlertStatus,
            RequiresDispatchLockout = evaluation.RequiresLockout,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TpmsGateway"
        };

        if (request.TireAssetId.HasValue)
        {
            var tire = await _context.VehicleTireAssets
                .FirstOrDefaultAsync(t => t.Id == request.TireAssetId.Value && t.CompanyId == CurrentCompanyId && !t.IsDeleted, cancellationToken);

            if (tire != null)
            {
                telemetry.TireCode = tire.TireCode;
                tire.AttachedTpmsSensorMac = request.SensorMacAddress.Trim();
                tire.LastKnownPressurePsi = request.CurrentPressurePsi;
                tire.LastKnownTemperatureCelsius = request.CurrentTemperatureCelsius;
                tire.LastTelemetryTimestampUtc = DateTime.UtcNow;
                tire.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        _context.TireTpmsSensors.Add(telemetry);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TireTpmsSensorTelemetryDto>.Success(MapToDto(telemetry));
    }

    public async Task<Result<IReadOnlyList<TireTpmsSensorTelemetryDto>>> GetLatestTpmsReadingsAsync(int? unitId = null, bool onlyAlerts = false, CancellationToken cancellationToken = default)
    {
        var query = _context.TireTpmsSensors
            .AsNoTracking()
            .Where(s => s.CompanyId == CurrentCompanyId && !s.IsDeleted);

        if (unitId.HasValue)
        {
            query = query.Where(s => s.UnitId == unitId.Value);
        }

        if (onlyAlerts)
        {
            query = query.Where(s => s.AlertStatus != "NORMAL");
        }

        var list = await query
            .OrderByDescending(s => s.TelemetryTimestampUtc)
            .Take(100)
            .Select(s => MapToDto(s))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TireTpmsSensorTelemetryDto>>.Success(list);
    }

    private static TireInspectionLogDto MapToDto(TireInspectionLog i) => new(
        i.Id,
        i.CompanyId,
        i.TireAssetId,
        i.TireCode,
        i.UnitId,
        i.UnitEconomicNumber,
        i.PositionCode,
        i.InspectionDateUtc,
        i.OdometerAtInspectionKm,
        i.InspectorName,
        i.InspectionYardLocation,
        i.OuterTreadDepthMm,
        i.CenterTreadDepthMm,
        i.InnerTreadDepthMm,
        i.AverageTreadDepthMm,
        i.MeasuredPressurePsi,
        i.RecommendedPressurePsi,
        i.WearPattern,
        i.DetectedDamageType,
        i.ActionRecommended,
        i.WearSeverityLamp,
        i.Notes
    );

    private static TireRetreadOrderDto MapToDto(TireRetreadOrder o) => new(
        o.Id,
        o.CompanyId,
        o.RetreadFolio,
        o.TireAssetId,
        o.TireCode,
        o.DotSerialNumber,
        o.PreRetreadCycleCount,
        o.RetreadSupplierId,
        o.RetreadSupplierName,
        o.TreadPatternName,
        o.TargetTreadDepthMm,
        o.ShippedDateUtc,
        o.ReceivedDateUtc,
        o.RetreadCost,
        o.SupplierCertificateFolio,
        o.WarrantyNotes,
        o.Status,
        o.RejectionReason,
        o.ScrappedCasqueCreditAmount
    );

    private static TireTpmsSensorTelemetryDto MapToDto(TireTpmsSensorTelemetry s) => new(
        s.Id,
        s.CompanyId,
        s.SensorMacAddress,
        s.UnitId,
        s.UnitEconomicNumber,
        s.TireAssetId,
        s.TireCode,
        s.PositionCode,
        s.CurrentPressurePsi,
        s.CurrentTemperatureCelsius,
        s.BatteryPercentage,
        s.IsRapidLeakDetected,
        s.TelemetryTimestampUtc,
        s.AlertStatus,
        s.RequiresDispatchLockout
    );
}
