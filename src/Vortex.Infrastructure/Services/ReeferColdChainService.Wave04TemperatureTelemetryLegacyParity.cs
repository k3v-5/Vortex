using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ReeferColdChainService
{
    public async Task<Result<ReeferTempTelemetryBrowserWave04ResponseDto>> GetTemperatureTelemetryBrowserWave04Async(
        int companyId, string? reeferEquipmentCode = null, DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken ct = default)
    {
        var query = _dbContext.ReeferTemperatureTelemetries.AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(reeferEquipmentCode))
        {
            var code = reeferEquipmentCode.Trim().ToLower();
            query = query.Where(t => t.ReeferEquipmentCode.ToLower().Contains(code));
        }
        if (fromUtc.HasValue)
            query = query.Where(t => t.TelemetryTimestampUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(t => t.TelemetryTimestampUtc <= toUtc.Value);

        var list = await query.OrderByDescending(t => t.TelemetryTimestampUtc).Take(300).ToListAsync(ct);
        var rows = list.Select(t => new ReeferTempTelemetryRowWave04Dto(
            t.Id, t.ColdChainTripOrderId, t.ReeferUnitAssetId, t.ReeferEquipmentCode,
            t.TelemetryTimestampUtc, t.SetPointCelsius, t.ReturnAirTempCelsius,
            t.DischargeAirTempCelsius, t.AmbientTempCelsius, t.OperatingMode,
            t.FuelLevelPercent, t.BatteryVoltage,
            Math.Abs(t.ReturnAirTempCelsius - t.SetPointCelsius) > 3.0m))
            .ToList();

        return Result<ReeferTempTelemetryBrowserWave04ResponseDto>.Success(
            new ReeferTempTelemetryBrowserWave04ResponseDto(rows.Count, rows.Count(r => r.IsOutOfRange), rows));
    }
}
