using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.FixedAssets.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetsService
{
    public async Task<Result<AssetTelemetryPositionDto>> IngestTelemetryPositionAsync(
        IngestTelemetryPositionPayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _telemetryValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<AssetTelemetryPositionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();
            var policy = _policyProvider.GetPolicy<IFixedAssetsPolicy>(companyId);

            var asset = await _dbContext.CapitalizableAssets
                .FirstOrDefaultAsync(a => a.Id == payload.AssetId && a.CompanyId == companyId, cancellationToken);
            if (asset == null)
                return Result<AssetTelemetryPositionDto>.Failure("El activo telemático no existe.");

            if (payload.PanicButtonPressed && policy.AutoBlockOnPanicButton())
            {
                asset.Status = AssetOperationalStatus.EN_REVISION;
            }

            var position = new AssetTelemetryPosition
            {
                CompanyId = companyId,
                AssetId = payload.AssetId,
                EconomicNumber = asset.EconomicNumber,
                Latitude = payload.Latitude,
                Longitude = payload.Longitude,
                AltitudeMeters = payload.AltitudeMeters,
                SpeedKmh = payload.SpeedKmh,
                HeadingDegrees = payload.HeadingDegrees,
                BatteryLevelPercent = payload.BatteryLevelPercent,
                CumulativeOdometerKm = payload.CumulativeOdometerKm,
                TelematicsProvider = payload.TelematicsProvider.Trim().ToUpperInvariant(),
                LastStreetOrHighway = payload.LastStreetOrHighway.Trim(),
                MunicipalityOrZone = payload.MunicipalityOrZone.Trim(),
                StateOrProvince = payload.StateOrProvince.Trim(),
                PanicButtonPressed = payload.PanicButtonPressed,
                IgnitionOn = payload.IgnitionOn,
                PositionTimestampUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.AssetTelemetryPositions.Add(position);
            asset.CurrentLocationOrHub = $"{position.LastStreetOrHighway}, {position.MunicipalityOrZone}";
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new AssetTelemetryPositionDto(
                position.Id,
                position.CompanyId,
                position.AssetId,
                position.EconomicNumber,
                position.Latitude,
                position.Longitude,
                position.AltitudeMeters,
                position.SpeedKmh,
                position.HeadingDegrees,
                position.BatteryLevelPercent,
                position.CumulativeOdometerKm,
                position.TelematicsProvider,
                position.LastStreetOrHighway,
                position.MunicipalityOrZone,
                position.StateOrProvince,
                position.PanicButtonPressed,
                position.IgnitionOn,
                position.PositionTimestampUtc
            );

            return Result<AssetTelemetryPositionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar posición telemática de activo.");
            return Result<AssetTelemetryPositionDto>.Failure($"Error telemático: {ex.Message}");
        }
    }

    public async Task<List<AssetTelemetryPositionDto>> GetFleetPositionsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            return await _dbContext.AssetTelemetryPositions
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId)
                .OrderByDescending(p => p.PositionTimestampUtc)
                .Take(100)
                .Select(p => new AssetTelemetryPositionDto(
                    p.Id,
                    p.CompanyId,
                    p.AssetId,
                    p.EconomicNumber,
                    p.Latitude,
                    p.Longitude,
                    p.AltitudeMeters,
                    p.SpeedKmh,
                    p.HeadingDegrees,
                    p.BatteryLevelPercent,
                    p.CumulativeOdometerKm,
                    p.TelematicsProvider,
                    p.LastStreetOrHighway,
                    p.MunicipalityOrZone,
                    p.StateOrProvince,
                    p.PanicButtonPressed,
                    p.IgnitionOn,
                    p.PositionTimestampUtc
                ))
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener posiciones telemáticas.");
            return new List<AssetTelemetryPositionDto>();
        }
    }

    public async Task<Result<CapitalizableAssetDetailDto>> GetAssetDetailAsync(
        int assetId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            var asset = await _dbContext.CapitalizableAssets
                .FirstOrDefaultAsync(a => a.Id == assetId && a.CompanyId == companyId, cancellationToken);
            if (asset == null)
                return Result<CapitalizableAssetDetailDto>.Failure("El activo especificado no existe.");

            var category = await _dbContext.FixedAssetCategories
                .FirstOrDefaultAsync(c => c.Id == asset.CategoryId && c.CompanyId == companyId, cancellationToken);

            var lastPos = await _dbContext.AssetTelemetryPositions
                .Where(p => p.AssetId == assetId && p.CompanyId == companyId)
                .OrderByDescending(p => p.PositionTimestampUtc)
                .FirstOrDefaultAsync(cancellationToken);

            var depPeriods = await _dbContext.AssetDepreciationPeriods
                .Where(p => p.AssetId == assetId && p.CompanyId == companyId)
                .OrderByDescending(p => p.FiscalYear)
                .ThenByDescending(p => p.FiscalMonth)
                .Select(p => new AssetDepreciationPeriodDto(
                    p.Id,
                    p.CompanyId,
                    p.AssetId,
                    asset.EconomicNumber,
                    p.FiscalYear,
                    p.FiscalMonth,
                    p.OpeningBookValue,
                    p.PeriodDepreciationAmount,
                    p.AccumulatedDepreciationAmount,
                    p.EndingBookValue,
                    p.JournalEntryFolio,
                    p.IsProcessed
                ))
                .ToListAsync(cancellationToken);

            var invoices = await _dbContext.AssetBillingInvoices
                .Where(i => i.AssetId == assetId && i.CompanyId == companyId)
                .OrderByDescending(i => i.InvoiceDate)
                .Select(i => new AssetBillingInvoiceDto(
                    i.Id,
                    i.CompanyId,
                    i.AssetId,
                    asset.EconomicNumber,
                    i.InvoiceFolio,
                    i.FiscalUuid,
                    i.BeneficiaryId,
                    i.BeneficiaryName,
                    i.BeneficiaryTaxId,
                    i.InvoiceDate,
                    i.Currency,
                    i.ExchangeRate,
                    i.SubtotalAmount,
                    i.TaxesAmount,
                    i.TotalAmount,
                    i.ConceptDescription,
                    i.IsExportUsa,
                    i.AccountingEntryFolio,
                    i.IsCancelled
                ))
                .ToListAsync(cancellationToken);

            var assetDto = new CapitalizableAssetDto(
                asset.Id,
                asset.CompanyId,
                asset.CategoryId,
                category?.Name ?? "Sin categoría",
                asset.AssetCode,
                asset.EconomicNumber,
                asset.SerialVinNumber,
                asset.LicensePlates,
                asset.Brand,
                asset.Model,
                asset.ModelYear,
                asset.Capacity,
                asset.Description,
                asset.AcquisitionDate,
                asset.AcquisitionCost,
                asset.Currency,
                asset.ExchangeRate,
                asset.SalvageValue,
                asset.Status.ToString(),
                asset.CurrentLocationOrHub,
                asset.IsMotorized,
                asset.HasTelematicsGps,
                asset.CreatedAtUtc
            );

            FixedAssetCategoryDto? catDto = category == null ? null : new FixedAssetCategoryDto(
                category.Id,
                category.CompanyId,
                category.Code,
                category.Name,
                category.Description,
                category.AnnualDepreciationRatePercent,
                category.AccountingTemplateCode,
                category.IsActive
            );

            AssetTelemetryPositionDto? posDto = lastPos == null ? null : new AssetTelemetryPositionDto(
                lastPos.Id,
                lastPos.CompanyId,
                lastPos.AssetId,
                lastPos.EconomicNumber,
                lastPos.Latitude,
                lastPos.Longitude,
                lastPos.AltitudeMeters,
                lastPos.SpeedKmh,
                lastPos.HeadingDegrees,
                lastPos.BatteryLevelPercent,
                lastPos.CumulativeOdometerKm,
                lastPos.TelematicsProvider,
                lastPos.LastStreetOrHighway,
                lastPos.MunicipalityOrZone,
                lastPos.StateOrProvince,
                lastPos.PanicButtonPressed,
                lastPos.IgnitionOn,
                lastPos.PositionTimestampUtc
            );

            return Result<CapitalizableAssetDetailDto>.Success(new CapitalizableAssetDetailDto(
                assetDto,
                catDto,
                posDto,
                depPeriods,
                invoices
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle de activo.");
            return Result<CapitalizableAssetDetailDto>.Failure($"Error al obtener expediente: {ex.Message}");
        }
    }
}
