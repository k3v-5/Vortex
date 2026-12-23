using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services
{
    public partial class TrailerAirBrakeAndSuspensionService
    {
        public async Task<IReadOnlyList<AirBrakeInspectionDto>> GetBrakeInspectionsAsync(
            long companyId,
            string? trailerNumber = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.AirBrakeInspections
                .Where(i => i.CompanyId == companyId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trailerNumber))
                query = query.Where(i => i.TrailerNumber.Contains(trailerNumber));

            var list = await query.OrderByDescending(i => i.CreatedAtUtc).ToListAsync(ct);

            return list.Select(i => new AirBrakeInspectionDto(
                i.Id,
                i.CompanyId,
                i.Folio,
                i.TrailerBrakeOrderId,
                i.TrailerNumber,
                i.InspectionDate,
                i.InspectorName,
                i.BrakeChamberType,
                i.StrokeMeasurementMmAxle1,
                i.StrokeMeasurementMmAxle2,
                i.StrokeMeasurementMmAxle3,
                i.LiningThicknessMmAxle1,
                i.LiningThicknessMmAxle2,
                i.DrumDiameterMmAxle1,
                i.DrumDiameterMmAxle2,
                i.AirPressureLeakPsiPerMin,
                i.Nom068Compliant,
                i.Verdict,
                i.Recommendations
            )).ToList();
        }

        public async Task<AirBrakeInspectionDto?> GetBrakeInspectionByIdAsync(long id, CancellationToken ct = default)
        {
            var i = await _dbContext.AirBrakeInspections.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (i == null) return null;

            return new AirBrakeInspectionDto(
                i.Id,
                i.CompanyId,
                i.Folio,
                i.TrailerBrakeOrderId,
                i.TrailerNumber,
                i.InspectionDate,
                i.InspectorName,
                i.BrakeChamberType,
                i.StrokeMeasurementMmAxle1,
                i.StrokeMeasurementMmAxle2,
                i.StrokeMeasurementMmAxle3,
                i.LiningThicknessMmAxle1,
                i.LiningThicknessMmAxle2,
                i.DrumDiameterMmAxle1,
                i.DrumDiameterMmAxle2,
                i.AirPressureLeakPsiPerMin,
                i.Nom068Compliant,
                i.Verdict,
                i.Recommendations
            );
        }

        public async Task<AirBrakeInspectionDto> CreateBrakeInspectionAsync(
            CreateAirBrakeInspectionRequest request,
            CancellationToken ct = default)
        {
            var policy = ResolvePolicy(request.CompanyId);
            long count = await _dbContext.AirBrakeInspections.CountAsync(i => i.CompanyId == request.CompanyId, ct);
            string folio = $"BRK-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var inspection = new AirBrakeInspection
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                TrailerBrakeOrderId = request.TrailerBrakeOrderId,
                TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant(),
                InspectionDate = DateTime.UtcNow,
                InspectorName = request.InspectorName,
                BrakeChamberType = request.BrakeChamberType,
                StrokeMeasurementMmAxle1 = request.StrokeMeasurementMmAxle1,
                StrokeMeasurementMmAxle2 = request.StrokeMeasurementMmAxle2,
                StrokeMeasurementMmAxle3 = request.StrokeMeasurementMmAxle3,
                LiningThicknessMmAxle1 = request.LiningThicknessMmAxle1,
                LiningThicknessMmAxle2 = request.LiningThicknessMmAxle2,
                DrumDiameterMmAxle1 = request.DrumDiameterMmAxle1,
                DrumDiameterMmAxle2 = request.DrumDiameterMmAxle2,
                AirPressureLeakPsiPerMin = request.AirPressureLeakPsiPerMin,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.InspectorName
            };

            var eval = policy.EvaluateBrakeInspection(inspection);
            inspection.Nom068Compliant = eval.IsApproved;
            inspection.Verdict = eval.Verdict;
            inspection.Recommendations = request.Recommendations ?? eval.Recommendations;

            _dbContext.AirBrakeInspections.Add(inspection);
            await _dbContext.SaveChangesAsync(ct);

            string digest = policy.GenerateIntegrityDigest("AirBrakeInspection", inspection.Id, inspection.TrailerNumber, "INSPECCION_FRENOS", $"Veredicto: {inspection.Verdict}");
            _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
            {
                CompanyId = inspection.CompanyId,
                EntityName = "AirBrakeInspection",
                EntityId = inspection.Id,
                Action = "INSPECCION_FRENOS",
                TrailerNumber = inspection.TrailerNumber,
                PerformedBy = inspection.InspectorName,
                TimestampUtc = DateTime.UtcNow,
                Details = $"Inspección de frenos {inspection.Folio} - {inspection.Verdict} - Vástago: {inspection.StrokeMeasurementMmAxle1}mm/{inspection.StrokeMeasurementMmAxle2}mm",
                IntegrityDigest = digest
            });
            await _dbContext.SaveChangesAsync(ct);

            return (await GetBrakeInspectionByIdAsync(inspection.Id, ct))!;
        }

        public async Task<IReadOnlyList<SuspensionCalibrationDto>> GetSuspensionCalibrationsAsync(
            long companyId,
            string? trailerNumber = null,
            CancellationToken ct = default)
        {
            var query = _dbContext.SuspensionCalibrations
                .Where(s => s.CompanyId == companyId)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(trailerNumber))
                query = query.Where(s => s.TrailerNumber.Contains(trailerNumber));

            var list = await query.OrderByDescending(s => s.CreatedAtUtc).ToListAsync(ct);

            return list.Select(s => new SuspensionCalibrationDto(
                s.Id,
                s.CompanyId,
                s.Folio,
                s.TrailerBrakeOrderId,
                s.TrailerNumber,
                s.SuspensionType,
                s.RideHeightTargetMm,
                s.RideHeightActualMm,
                s.AirBagCondition,
                s.ShockAbsorberStatus,
                s.AxleAlignmentDeviationDegrees,
                s.CalibratedBy,
                s.CalibrationDate,
                s.Status
            )).ToList();
        }

        public async Task<SuspensionCalibrationDto?> GetSuspensionCalibrationByIdAsync(long id, CancellationToken ct = default)
        {
            var s = await _dbContext.SuspensionCalibrations.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (s == null) return null;

            return new SuspensionCalibrationDto(
                s.Id,
                s.CompanyId,
                s.Folio,
                s.TrailerBrakeOrderId,
                s.TrailerNumber,
                s.SuspensionType,
                s.RideHeightTargetMm,
                s.RideHeightActualMm,
                s.AirBagCondition,
                s.ShockAbsorberStatus,
                s.AxleAlignmentDeviationDegrees,
                s.CalibratedBy,
                s.CalibrationDate,
                s.Status
            );
        }

        public async Task<SuspensionCalibrationDto> CreateSuspensionCalibrationAsync(
            CreateSuspensionCalibrationRequest request,
            CancellationToken ct = default)
        {
            var policy = ResolvePolicy(request.CompanyId);
            long count = await _dbContext.SuspensionCalibrations.CountAsync(s => s.CompanyId == request.CompanyId, ct);
            string folio = $"SUSP-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var calibration = new SuspensionCalibration
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                TrailerBrakeOrderId = request.TrailerBrakeOrderId,
                TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant(),
                SuspensionType = request.SuspensionType,
                RideHeightTargetMm = request.RideHeightTargetMm,
                RideHeightActualMm = request.RideHeightActualMm,
                AirBagCondition = request.AirBagCondition,
                ShockAbsorberStatus = request.ShockAbsorberStatus,
                AxleAlignmentDeviationDegrees = request.AxleAlignmentDeviationDegrees,
                CalibratedBy = request.CalibratedBy,
                CalibrationDate = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.CalibratedBy
            };

            var eval = policy.EvaluateSuspensionCalibration(calibration);
            calibration.Status = eval.Status;

            _dbContext.SuspensionCalibrations.Add(calibration);
            await _dbContext.SaveChangesAsync(ct);

            string digest = policy.GenerateIntegrityDigest("SuspensionCalibration", calibration.Id, calibration.TrailerNumber, "CALIBRACION_SUSPENSION", $"Estado: {calibration.Status}");
            _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
            {
                CompanyId = calibration.CompanyId,
                EntityName = "SuspensionCalibration",
                EntityId = calibration.Id,
                Action = "CALIBRACION_SUSPENSION",
                TrailerNumber = calibration.TrailerNumber,
                PerformedBy = calibration.CalibratedBy,
                TimestampUtc = DateTime.UtcNow,
                Details = $"Calibración {calibration.Folio} remolque {calibration.TrailerNumber} - Altura real {calibration.RideHeightActualMm}mm vs objetivo {calibration.RideHeightTargetMm}mm",
                IntegrityDigest = digest
            });
            await _dbContext.SaveChangesAsync(ct);

            return (await GetSuspensionCalibrationByIdAsync(calibration.Id, ct))!;
        }
    }
}
