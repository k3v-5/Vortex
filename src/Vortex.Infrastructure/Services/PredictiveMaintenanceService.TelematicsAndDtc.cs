using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class PredictiveMaintenanceService
    {
        public async Task<Result<IReadOnlyList<DiagnosticTroubleCodeDto>>> GetDiagnosticTroubleCodesAsync(string? systemCategory = null, CancellationToken cancellationToken = default)
        {
            var query = _context.DiagnosticTroubleCodes.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(systemCategory))
            {
                query = query.Where(d => d.SystemCategory == systemCategory);
            }

            var dtcs = await query
                .OrderBy(d => d.SpnCode)
                .ThenBy(d => d.FmiCode)
                .Select(d => new DiagnosticTroubleCodeDto(
                    d.Id,
                    d.CompanyId,
                    d.SpnCode,
                    d.FmiCode,
                    d.DtcFormattedCode,
                    d.SystemCategory,
                    d.Description,
                    d.DashLamp,
                    d.RecommendedAction,
                    d.DerateRisk,
                    d.MaxOperatingHoursBeforeLockout,
                    d.Status))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<DiagnosticTroubleCodeDto>>.Success(dtcs);
        }

        public async Task<Result<DiagnosticTroubleCodeDto>> CreateDiagnosticTroubleCodeAsync(CreateDiagnosticTroubleCodeRequest request, CancellationToken cancellationToken = default)
        {
            var validation = await _dtcValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<DiagnosticTroubleCodeDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            string formatted = $"SPN {request.SpnCode} FMI {request.FmiCode}";

            var dtc = new DiagnosticTroubleCode
            {
                CompanyId = CurrentCompanyId,
                SpnCode = request.SpnCode,
                FmiCode = request.FmiCode,
                DtcFormattedCode = formatted,
                SystemCategory = request.SystemCategory.Trim().ToUpperInvariant(),
                Description = request.Description.Trim(),
                DashLamp = request.DashLamp.Trim().ToUpperInvariant(),
                RecommendedAction = request.RecommendedAction?.Trim() ?? string.Empty,
                DerateRisk = request.DerateRisk,
                MaxOperatingHoursBeforeLockout = request.MaxOperatingHoursBeforeLockout,
                Status = "ACTIVO",
                CreatedBy = "TELEMATICS_ENGINE"
            };

            _context.DiagnosticTroubleCodes.Add(dtc);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<DiagnosticTroubleCodeDto>.Success(new DiagnosticTroubleCodeDto(
                dtc.Id,
                dtc.CompanyId,
                dtc.SpnCode,
                dtc.FmiCode,
                dtc.DtcFormattedCode,
                dtc.SystemCategory,
                dtc.Description,
                dtc.DashLamp,
                dtc.RecommendedAction,
                dtc.DerateRisk,
                dtc.MaxOperatingHoursBeforeLockout,
                dtc.Status));
        }

        public async Task<Result<EcmTelematicsIngestionDto>> CreateEcmTelematicsAsync(RecordEcmTelematicsRequest request, CancellationToken cancellationToken = default)
        {
            var validation = await _ecmValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<EcmTelematicsIngestionDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var defEvaluation = Policy.EvaluateDefUreaLevel(request.DefLevelPercentage);

            string status = "NORMAL";
            if (request.ActiveDtcCount > 0 || defEvaluation.IsLowDefAlert)
            {
                status = "ALERTA_DISPARADA";
            }

            var ingestion = new EcmTelematicsIngestion
            {
                CompanyId = CurrentCompanyId,
                UnitId = request.UnitId,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                IngestionTimestampUtc = DateTime.UtcNow,
                OdometerKm = request.OdometerKm,
                EngineHours = request.EngineHours,
                FuelConsumedTotalLiters = request.FuelConsumedTotalLiters,
                InstantFuelEconomyKmPerLiter = request.InstantFuelEconomyKmPerLiter,
                DefLevelPercentage = request.DefLevelPercentage,
                DefConsumedTotalLiters = request.DefConsumedTotalLiters,
                EngineCoolantTempCelsius = request.EngineCoolantTempCelsius,
                EngineOilPressurePsi = request.EngineOilPressurePsi,
                ActiveDtcCount = request.ActiveDtcCount,
                TelematicsProvider = request.TelematicsProvider.Trim().ToUpperInvariant(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                IsIgnitionOn = request.IsIgnitionOn,
                Status = status,
                CreatedBy = "J1939_GATEWAY"
            };

            _context.EcmTelematicsIngestions.Add(ingestion);

            if (defEvaluation.BlockForDefDerate)
            {
                var existingActive = await _context.WorkshopMaintenanceIncidents
                    .FirstOrDefaultAsync(i => i.UnitId == request.UnitId && (i.Status == "ABIERTO" || i.Status == "EN_TALLER") && i.SystemCategory == "EMISIONES_AFTERTREATMENT", cancellationToken);

                if (existingActive == null)
                {
                    var incident = new WorkshopMaintenanceIncident
                    {
                        CompanyId = CurrentCompanyId,
                        IncidentFolio = $"INC-DEF-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                        UnitId = request.UnitId,
                        UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                        IncidentDateUtc = DateTime.UtcNow,
                        SpnFmiCode = "SPN 5246 FMI 0",
                        SystemCategory = "EMISIONES_AFTERTREATMENT",
                        SeverityLevel = "CRITICA",
                        DashLamp = "RED_STOP_LAMP",
                        IncidentDescription = $"Nivel crítico de DEF/Urea ({request.DefLevelPercentage:F1}%). Riesgo inminente de reducción severa de potencia (Engine Derate).",
                        Latitude = request.Latitude,
                        Longitude = request.Longitude,
                        BlockDispatch = true,
                        BlockOrderCreation = true,
                        Status = "ABIERTO",
                        CreatedBy = "DEF_MONITOR_ENGINE"
                    };
                    _context.WorkshopMaintenanceIncidents.Add(incident);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            var dto = new EcmTelematicsIngestionDto(
                ingestion.Id,
                ingestion.CompanyId,
                ingestion.UnitId,
                ingestion.UnitEconomicNumber,
                ingestion.IngestionTimestampUtc,
                ingestion.OdometerKm,
                ingestion.EngineHours,
                ingestion.FuelConsumedTotalLiters,
                ingestion.InstantFuelEconomyKmPerLiter,
                ingestion.DefLevelPercentage,
                ingestion.DefConsumedTotalLiters,
                ingestion.EngineCoolantTempCelsius,
                ingestion.EngineOilPressurePsi,
                ingestion.ActiveDtcCount,
                ingestion.TelematicsProvider,
                ingestion.Latitude,
                ingestion.Longitude,
                ingestion.IsIgnitionOn,
                ingestion.Status);

            return Result<EcmTelematicsIngestionDto>.Success(dto);
        }

        public async Task<Result<IReadOnlyList<EcmTelematicsIngestionDto>>> GetLatestEcmTelematicsAsync(int? unitId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.EcmTelematicsIngestions.AsNoTracking();

            if (unitId.HasValue && unitId.Value > 0)
            {
                query = query.Where(e => e.UnitId == unitId.Value);
            }

            var list = await query
                .OrderByDescending(e => e.IngestionTimestampUtc)
                .Take(50)
                .Select(e => new EcmTelematicsIngestionDto(
                    e.Id,
                    e.CompanyId,
                    e.UnitId,
                    e.UnitEconomicNumber,
                    e.IngestionTimestampUtc,
                    e.OdometerKm,
                    e.EngineHours,
                    e.FuelConsumedTotalLiters,
                    e.InstantFuelEconomyKmPerLiter,
                    e.DefLevelPercentage,
                    e.DefConsumedTotalLiters,
                    e.EngineCoolantTempCelsius,
                    e.EngineOilPressurePsi,
                    e.ActiveDtcCount,
                    e.TelematicsProvider,
                    e.Latitude,
                    e.Longitude,
                    e.IsIgnitionOn,
                    e.Status))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<EcmTelematicsIngestionDto>>.Success(list);
        }
    }
}
