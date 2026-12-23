using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetManagementService
{
    public async Task<Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>> GetDepreciationLedgerAsync(int companyId, int? year, int? month, int? assetId, CancellationToken ct = default)
    {
        var query = _context.FixedAssetDepreciationLedgerRecords.Where(d => d.CompanyId == companyId);

        if (year.HasValue)
            query = query.Where(d => d.FiscalYear == year.Value);
        if (month.HasValue)
            query = query.Where(d => d.FiscalPeriodMonth == month.Value);
        if (assetId.HasValue)
            query = query.Where(d => d.AssetId == assetId.Value);

        var list = await query
            .OrderByDescending(d => d.FiscalYear)
            .ThenByDescending(d => d.FiscalPeriodMonth)
            .ThenBy(d => d.AssetIdentifier)
            .Select(d => MapToDepreciationDto(d))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>> GenerateMonthlyDepreciationAsync(int companyId, GenerateMonthlyDepreciationRequest request, string user, CancellationToken ct = default)
    {
        var policy = GetPolicy(companyId);

        var currentYear = DateTime.UtcNow.Year;
        var currentMonth = DateTime.UtcNow.Month;

        if (!policy.AllowBackdatedDepreciation)
        {
            if (request.FiscalYear < currentYear || (request.FiscalYear == currentYear && request.FiscalPeriodMonth < currentMonth))
            {
                return Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>.Failure("La política estricta de la empresa no permite depreciaciones de meses retroactivos.");
            }
        }

        var assetsQuery = _context.MobileAssetTelemetryPositions
            .Where(a => a.CompanyId == companyId && a.OperationalStatus != "BAJA_ENAJENADO");

        if (request.AssetId.HasValue)
            assetsQuery = assetsQuery.Where(a => a.AssetId == request.AssetId.Value);

        var assets = await assetsQuery.ToListAsync(ct);
        if (!assets.Any())
            return Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>.Failure("No se encontraron activos activos para calcular depreciación.");

        var generatedList = new List<FixedAssetDepreciationLedgerRecord>();
        var basePolicyNum = 8900;

        foreach (var asset in assets)
        {
            var exists = await _context.FixedAssetDepreciationLedgerRecords.AnyAsync(d =>
                d.CompanyId == companyId &&
                d.FiscalYear == request.FiscalYear &&
                d.FiscalPeriodMonth == request.FiscalPeriodMonth &&
                d.AssetId == asset.AssetId &&
                d.PolicyStatus != "CANCELADA", ct);

            if (exists) continue;

            decimal moi = asset.AssetType == "TRACTO" ? 3200000m : 950000m;
            decimal monthlyRate = 2.0833m;
            decimal monthlyAmount = Math.Round(moi * (monthlyRate / 100m), 2);

            var previous = await _context.FixedAssetDepreciationLedgerRecords
                .Where(d => d.CompanyId == companyId && d.AssetId == asset.AssetId && d.PolicyStatus != "CANCELADA")
                .OrderByDescending(d => d.FiscalYear)
                .ThenByDescending(d => d.FiscalPeriodMonth)
                .FirstOrDefaultAsync(ct);

            decimal priorAccum = previous?.NewAccumulatedDepreciation ?? (monthlyAmount * 12);
            decimal newAccum = priorAccum + monthlyAmount;
            decimal newBookValue = Math.Max(0m, moi - newAccum);

            basePolicyNum++;
            var policyFolio = $"POL-DEP-{request.FiscalYear}-{request.FiscalPeriodMonth:D2}-{asset.EconomicNumber}";

            var record = new FixedAssetDepreciationLedgerRecord
            {
                CompanyId = companyId,
                FiscalYear = request.FiscalYear,
                FiscalPeriodMonth = request.FiscalPeriodMonth,
                AssetId = asset.AssetId,
                AssetIdentifier = asset.EconomicNumber,
                AssetDescription = $"{asset.Brand} {asset.Model} ({asset.ModelYear})",
                AcquisitionCostMoi = moi,
                PriorAccumulatedDepreciation = priorAccum,
                MonthlyDepreciationAmount = monthlyAmount,
                NewAccumulatedDepreciation = newAccum,
                CurrentBookValue = newBookValue,
                AppliedMonthlyPercentage = monthlyRate,
                AccountingPolicyId = basePolicyNum,
                AccountingPolicyFolio = policyFolio,
                PolicyStatus = "APLICADA",
                PeriodIsClosed = false,
                CanCancel = true,
                GeneratedBy = user,
                CreatedBy = user
            };

            generatedList.Add(record);
        }

        if (generatedList.Any())
        {
            _context.FixedAssetDepreciationLedgerRecords.AddRange(generatedList);
            await _context.SaveChangesAsync(ct);

            _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
            {
                CompanyId = companyId,
                ActionType = "GENERATE_DEPRECIATION_BATCH",
                Details = $"Generadas {generatedList.Count} pólizas de depreciación contable para el periodo {request.FiscalYear}-{request.FiscalPeriodMonth:D2}",
                PerformedBy = user,
                CryptographicSignature = ComputeHash($"DEP-{companyId}-{request.FiscalYear}-{request.FiscalPeriodMonth}-{user}")
            });
            await _context.SaveChangesAsync(ct);
        }

        var resultList = generatedList.Select(MapToDepreciationDto).ToList();
        return Result<IReadOnlyList<FixedAssetDepreciationLedgerDto>>.Success(resultList);
    }

    public async Task<Result<bool>> CancelDepreciationPolicyAsync(int companyId, CancelMonthlyDepreciationPolicyRequest request, string user, CancellationToken ct = default)
    {
        var record = await _context.FixedAssetDepreciationLedgerRecords
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == request.PolicyId, ct);

        if (record == null)
            return Result<bool>.Failure($"Registro de depreciación con ID {request.PolicyId} no encontrado.");

        if (record.PeriodIsClosed)
            return Result<bool>.Failure("El periodo contable se encuentra CERRADO. No es posible cancelar la póliza de depreciación.");

        if (record.PolicyStatus == "CANCELADA")
            return Result<bool>.Failure("La póliza de depreciación ya fue cancelada con anterioridad.");

        var policy = GetPolicy(companyId);
        if (policy.RequireHmacForDepreciationCancellation)
        {
            if (string.IsNullOrWhiteSpace(request.ApprovalToken) ||
                !policy.ValidateApprovalToken(companyId, record.AssetId, record.MonthlyDepreciationAmount, user, request.ApprovalToken))
            {
                return Result<bool>.Failure("La cancelación de depreciación requiere token de supervisor autorizado.");
            }
        }

        record.PolicyStatus = "CANCELADA";
        record.IsCanceled = true;
        record.CanceledAtUtc = DateTime.UtcNow;
        record.CanceledBy = user;
        record.CancellationReason = request.CancellationReason.Trim();
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
        {
            CompanyId = companyId,
            AssetId = record.AssetId,
            ActionType = "CANCEL_DEPRECIATION_POLICY",
            Details = $"Cancelación de póliza de depreciación {record.AccountingPolicyFolio}. Motivo: {request.CancellationReason}",
            PerformedBy = user,
            CryptographicSignature = ComputeHash($"CANCEL_DEP-{companyId}-{record.AccountingPolicyFolio}-{user}")
        });
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<MobileAssetTelemetryPositionDto>>> GetTelemetryPositionsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.MobileAssetTelemetryPositions
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.EconomicNumber)
            .Select(p => MapToTelemetryDto(p))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MobileAssetTelemetryPositionDto>>.Success(list);
    }

    public async Task<Result<MobileAssetTelemetryPositionDto>> UpdateTelemetryPositionAsync(int companyId, UpdateAssetTelemetryRequest request, string user, CancellationToken ct = default)
    {
        var position = await _context.MobileAssetTelemetryPositions
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.AssetId == request.AssetId, ct);

        if (position == null)
            return Result<MobileAssetTelemetryPositionDto>.Failure($"Posición telemática para activo ID {request.AssetId} no encontrada.");

        position.Latitude = request.Latitude;
        position.Longitude = request.Longitude;
        position.SpeedKmH = request.SpeedKmH;
        position.IgnitionStatus = request.IgnitionStatus;
        position.FuelLevelPercent = request.FuelLevelPercent;
        position.BatteryVoltage = request.BatteryVoltage;
        position.LocationDescription = request.LocationDescription.Trim();
        position.InGeofence = request.InGeofence;
        position.GeofenceName = request.GeofenceName?.Trim() ?? string.Empty;
        position.LastPingUtc = DateTime.UtcNow;
        position.UpdatedAtUtc = DateTime.UtcNow;
        position.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);
        return Result<MobileAssetTelemetryPositionDto>.Success(MapToTelemetryDto(position));
    }

    public async Task<Result<IReadOnlyList<AssetIdleUnitMonitoringDto>>> GetIdleUnitMonitoringListAsync(int companyId, CancellationToken ct = default)
    {
        var policy = GetPolicy(companyId);

        var list = await _context.AssetIdleUnitMonitoringRecords
            .Where(m => m.CompanyId == companyId)
            .OrderByDescending(m => m.IdleHours)
            .Select(m => new AssetIdleUnitMonitoringDto(
                m.Id,
                m.CompanyId,
                m.UnitOrAssetId,
                m.EconomicNumber,
                m.UnitStatus,
                m.YardId,
                m.YardName,
                m.IdleHours,
                m.IdleReason,
                m.Remarks,
                m.RequiresSupervisorAuthorization,
                m.IsAuthorizedToDispatch,
                m.AuthorizedBy,
                m.AuthorizedAtUtc
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AssetIdleUnitMonitoringDto>>.Success(list);
    }

    public async Task<Result<bool>> AuthorizeIdleUnitDispatchAsync(int companyId, AuthorizeIdleUnitDispatchDto request, string user, CancellationToken ct = default)
    {
        var record = await _context.AssetIdleUnitMonitoringRecords
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == request.RecordId, ct);

        if (record == null)
            return Result<bool>.Failure($"Registro de unidad detenida con ID {request.RecordId} no encontrado.");

        record.IsAuthorizedToDispatch = true;
        record.AuthorizedBy = request.AuthorizedBy.Trim();
        record.AuthorizedAtUtc = DateTime.UtcNow;
        record.Remarks = $"{record.Remarks} | Autorizado por {request.AuthorizedBy}: {request.Remarks}".Trim();
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        _context.FixedAssetManagementAuditLogs.Add(new FixedAssetManagementAuditLog
        {
            CompanyId = companyId,
            AssetId = record.UnitOrAssetId,
            ActionType = "IDLE_UNIT_AUTHORIZED",
            Details = $"Autorización de despacho para unidad {record.EconomicNumber} tras {record.IdleHours} horas detenida",
            PerformedBy = user,
            CryptographicSignature = ComputeHash($"AUTH_DISPATCH-{companyId}-{record.EconomicNumber}-{user}")
        });
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }

    private static FixedAssetDepreciationLedgerDto MapToDepreciationDto(FixedAssetDepreciationLedgerRecord d) => new(
        d.Id,
        d.CompanyId,
        d.FiscalYear,
        d.FiscalPeriodMonth,
        d.AssetId,
        d.AssetIdentifier,
        d.AssetDescription,
        d.AcquisitionCostMoi,
        d.PriorAccumulatedDepreciation,
        d.MonthlyDepreciationAmount,
        d.NewAccumulatedDepreciation,
        d.CurrentBookValue,
        d.AppliedMonthlyPercentage,
        d.AccountingPolicyId,
        d.AccountingPolicyFolio,
        d.PolicyStatus,
        d.PeriodIsClosed,
        d.CanCancel,
        d.GeneratedAtUtc,
        d.GeneratedBy,
        d.CanceledAtUtc,
        d.CanceledBy,
        d.CancellationReason
    );

    private static MobileAssetTelemetryPositionDto MapToTelemetryDto(MobileAssetTelemetryPosition p) => new(
        p.Id,
        p.CompanyId,
        p.AssetId,
        p.EconomicNumber,
        p.Brand,
        p.Model,
        p.ModelYear,
        p.Plates,
        p.SerialNumber,
        p.AssetType,
        p.ModemId,
        p.Latitude,
        p.Longitude,
        p.LocationDescription,
        p.SpeedKmH,
        p.SpeedLimitKmH,
        p.IgnitionStatus,
        p.FuelLevelPercent,
        p.BatteryVoltage,
        p.PanicButtonPressed,
        p.InGeofence,
        p.GeofenceName,
        p.OperationalStatus,
        p.LastPingUtc,
        p.HasActiveTrip,
        p.ActiveTripId,
        p.ActiveTripFolio
    );
}
