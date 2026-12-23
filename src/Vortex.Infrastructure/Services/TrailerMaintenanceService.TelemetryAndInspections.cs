using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class TrailerMaintenanceService
{
	public async Task<List<ReeferTelemetryLogDto>> GetReeferTelemetryLogsAsync(int equipmentId, int limit = 50, CancellationToken ct = default(CancellationToken))
	{
		return await (from l in (from l in _dbContext.ReeferTelemetryLogs.AsNoTracking()
				where l.EquipmentId == equipmentId
				orderby l.ReadingTimestampUtc descending
				select l).Take(limit)
			select MapLogDto(l)).ToListAsync(ct);
	}

	public async Task<ReeferTelemetryLogDto> RecordTelemetryAsync(RecordReeferTelemetryRequest request, CancellationToken ct = default(CancellationToken))
	{
		TowingEquipment equipment = (await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == request.EquipmentId, ct)) ?? throw new KeyNotFoundException($"Equipo refrigerado {request.EquipmentId} no encontrado.");
		ITrailerMaintenancePolicy policy = CurrentPolicy;
		bool isValid = policy.ValidateTemperatureReading(request.CurrentTemperatureCelsius, request.SetPointTemperatureCelsius, out string message);
		ReeferTelemetryLog log = new ReeferTelemetryLog
		{
			CompanyId = CurrentCompanyId,
			EquipmentId = equipment.Id,
			EquipmentCode = equipment.EquipmentCode,
			ReadingTimestampUtc = DateTime.UtcNow,
			CurrentTemperatureCelsius = request.CurrentTemperatureCelsius,
			SetPointTemperatureCelsius = request.SetPointTemperatureCelsius,
			SupplyAirTemperatureCelsius = request.SupplyAirTemperatureCelsius,
			ReturnAirTemperatureCelsius = request.ReturnAirTemperatureCelsius,
			AmbientTemperatureCelsius = request.AmbientTemperatureCelsius,
			OperatingMode = request.OperatingMode,
			EngineHoursTotal = request.EngineHoursTotal,
			FuelLevelPercent = request.FuelLevelPercent,
			AlarmCode = request.AlarmCode,
			IsTemperatureDeviationExceeded = !isValid,
			GpsLatitude = request.GpsLatitude,
			GpsLongitude = request.GpsLongitude,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = "TELEMETRY_RECEIVER"
		};
		equipment.ReeferEngineHours = request.EngineHoursTotal;
		equipment.TargetSetPointTemperatureCelsius = request.SetPointTemperatureCelsius;
		_dbContext.ReeferTelemetryLogs.Add(log);
		await _dbContext.SaveChangesAsync(ct);
		_logger.LogInformation("Registrada telemetría de frío para {Equipment}. Temp: {Temp}°C, SetPoint: {SetPoint}°C. Válida: {Valid}. Mensaje: {Msg}", equipment.EquipmentCode, request.CurrentTemperatureCelsius, request.SetPointTemperatureCelsius, isValid, message);
		return MapLogDto(log);
	}

	public async Task<List<EquipmentInspectionRecordDto>> GetInspectionsAsync(int equipmentId, CancellationToken ct = default(CancellationToken))
	{
		return await (from i in _dbContext.EquipmentInspectionRecords.AsNoTracking()
			where i.EquipmentId == equipmentId
			orderby i.InspectionDateUtc descending
			select MapInspectionDto(i)).ToListAsync(ct);
	}

	public async Task<EquipmentInspectionRecordDto> CreateInspectionAsync(CreateEquipmentInspectionRequest request, CancellationToken ct = default(CancellationToken))
	{
		TowingEquipment equipment = (await _dbContext.TowingEquipments.FirstOrDefaultAsync((TowingEquipment e) => e.Id == request.EquipmentId, ct)) ?? throw new KeyNotFoundException($"Equipo {request.EquipmentId} no encontrado.");
		ITrailerMaintenancePolicy policy = CurrentPolicy;
		string yearMonth = DateTime.UtcNow.ToString("yyyyMM");
		int count = await _dbContext.EquipmentInspectionRecords.CountAsync((EquipmentInspectionRecord i) => i.InspectionFolio.StartsWith($"INSP-REM-{yearMonth}"), ct);
		string folio = $"INSP-REM-{yearMonth}-{count + 1:D4}";
		bool ctpatOk = request.Ctpat17PointSecurityPassed;
		if (policy.MandatoryCtpat17PointInspection && !ctpatOk)
		{
			throw new InvalidOperationException("La política Seguridad estricta de la empresa exige que la inspección de 17 puntos esté 100% aprobada.");
		}
		bool canDispatch = request.TiresConditionOk && request.BrakesConditionOk && request.LightsElectricalOk && request.FloorAndRoofIntegrityOk && request.DoorsAndHingesOk && request.FifthWheelAndKingpinOk && request.MinTreadDepthMeasuredMm >= policy.MinimumTireTreadDepthMm && (!policy.MandatoryCtpat17PointInspection | ctpatOk);
		EquipmentInspectionRecord inspection = new EquipmentInspectionRecord
		{
			CompanyId = CurrentCompanyId,
			EquipmentId = equipment.Id,
			EquipmentCode = equipment.EquipmentCode,
			InspectionFolio = folio,
			InspectionType = request.InspectionType,
			InspectionDateUtc = DateTime.UtcNow,
			InspectorName = request.InspectorName.Trim(),
			YardLocation = request.YardLocation.Trim(),
			TiresConditionOk = request.TiresConditionOk,
			MinTreadDepthMeasuredMm = request.MinTreadDepthMeasuredMm,
			BrakesConditionOk = request.BrakesConditionOk,
			LightsElectricalOk = request.LightsElectricalOk,
			FloorAndRoofIntegrityOk = request.FloorAndRoofIntegrityOk,
			DoorsAndHingesOk = request.DoorsAndHingesOk,
			ReeferOperationOk = request.ReeferOperationOk,
			FifthWheelAndKingpinOk = request.FifthWheelAndKingpinOk,
			Ctpat17PointSecurityPassed = ctpatOk,
			DefectsIdentifiedCount = request.DefectsIdentifiedCount,
			CanDispatch = canDispatch,
			Remarks = request.Remarks.Trim(),
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.InspectorName.Trim()
		};
		inspection.DigitalSignatureSha256 = policy.GenerateInspectionDigitalSeal(equipment, inspection);
		equipment.LastInspectionDateUtc = inspection.InspectionDateUtc;
		equipment.IsAvailableForDispatch = canDispatch;
		if (!canDispatch)
		{
			equipment.Status = TowingEquipmentStatus.OutOfServiceDamage;
		}
		_dbContext.EquipmentInspectionRecords.Add(inspection);
		await _dbContext.SaveChangesAsync(ct);
		_logger.LogInformation("Inspección {Folio} registrada para {Equipment}. CanDispatch: {CanDispatch}. Sello: {Seal}", inspection.InspectionFolio, equipment.EquipmentCode, canDispatch, inspection.DigitalSignatureSha256);
		return MapInspectionDto(inspection);
	}

	private static ReeferTelemetryLogDto MapLogDto(ReeferTelemetryLog l)
	{
		return new ReeferTelemetryLogDto(l.Id, l.CompanyId, l.EquipmentId, l.EquipmentCode, l.ReadingTimestampUtc, l.CurrentTemperatureCelsius, l.SetPointTemperatureCelsius, l.SupplyAirTemperatureCelsius, l.ReturnAirTemperatureCelsius, l.AmbientTemperatureCelsius, l.OperatingMode, l.EngineHoursTotal, l.FuelLevelPercent, l.AlarmCode, l.IsTemperatureDeviationExceeded, l.GpsLatitude, l.GpsLongitude, l.CreatedAtUtc);
	}

	private static EquipmentInspectionRecordDto MapInspectionDto(EquipmentInspectionRecord i)
	{
		return new EquipmentInspectionRecordDto(i.Id, i.CompanyId, i.EquipmentId, i.EquipmentCode, i.InspectionFolio, i.InspectionType, i.InspectionDateUtc, i.InspectorName, i.YardLocation, i.TiresConditionOk, i.MinTreadDepthMeasuredMm, i.BrakesConditionOk, i.LightsElectricalOk, i.FloorAndRoofIntegrityOk, i.DoorsAndHingesOk, i.ReeferOperationOk, i.FifthWheelAndKingpinOk, i.Ctpat17PointSecurityPassed, i.DefectsIdentifiedCount, i.CanDispatch, i.Remarks, i.DigitalSignatureSha256, i.CreatedAtUtc);
	}
}
