using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TrailerAirBrakeAndSuspensionService
{
    public async Task<Result<SaveSuspensionCalibrationLegacyResultDto>> SaveSuspensionCalibrationLegacyAsync(
        long companyId,
        SaveSuspensionCalibrationLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SaveSuspensionCalibrationLegacyResultDto>.Failure("El ID de empresa es obligatorio.");

        var policy = ResolvePolicy(companyId);
        var actor = string.IsNullOrWhiteSpace(user) ? request.CalibratedBy.Trim() : user.Trim();
        var now = DateTime.UtcNow;

        SuspensionCalibration? calibration;
        int actionResult;
        string message;
        string auditAction;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            calibration = await _dbContext.SuspensionCalibrations
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.Id.Value && !s.IsDeleted, ct);
            if (calibration is null)
                return Result<SaveSuspensionCalibrationLegacyResultDto>.Failure("Calibración de suspensión no encontrada.");

            calibration.TrailerBrakeOrderId = request.TrailerBrakeOrderId;
            calibration.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
            calibration.SuspensionType = request.SuspensionType.Trim().ToUpperInvariant();
            calibration.RideHeightTargetMm = request.RideHeightTargetMm;
            calibration.RideHeightActualMm = request.RideHeightActualMm;
            calibration.AirBagCondition = request.AirBagCondition.Trim().ToUpperInvariant();
            calibration.ShockAbsorberStatus = request.ShockAbsorberStatus.Trim().ToUpperInvariant();
            calibration.AxleAlignmentDeviationDegrees = request.AxleAlignmentDeviationDegrees;
            calibration.CalibratedBy = request.CalibratedBy.Trim();
            calibration.UpdatedAtUtc = now;
            calibration.UpdatedBy = actor;
            actionResult = 0;
            message = "Calibración actualizada correctamente.";
            auditAction = "ACTUALIZACION_CALIBRACION_SUSPENSION";
        }
        else
        {
            long count = await _dbContext.SuspensionCalibrations
                .IgnoreQueryFilters()
                .CountAsync(s => s.CompanyId == companyId, ct);

            calibration = new SuspensionCalibration
            {
                CompanyId = companyId,
                Folio = $"SUSP-{now:yyyy}-{(count + 1):D4}",
                TrailerBrakeOrderId = request.TrailerBrakeOrderId,
                TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant(),
                SuspensionType = request.SuspensionType.Trim().ToUpperInvariant(),
                RideHeightTargetMm = request.RideHeightTargetMm,
                RideHeightActualMm = request.RideHeightActualMm,
                AirBagCondition = request.AirBagCondition.Trim().ToUpperInvariant(),
                ShockAbsorberStatus = request.ShockAbsorberStatus.Trim().ToUpperInvariant(),
                AxleAlignmentDeviationDegrees = request.AxleAlignmentDeviationDegrees,
                CalibratedBy = request.CalibratedBy.Trim(),
                CalibrationDate = now,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.SuspensionCalibrations.Add(calibration);
            actionResult = 1;
            message = "Calibración guardada correctamente.";
            auditAction = "CALIBRACION_SUSPENSION";
        }

        var eval = policy.EvaluateSuspensionCalibration(calibration);
        calibration.Status = eval.Status;
        await _dbContext.SaveChangesAsync(ct);

        string digest = policy.GenerateIntegrityDigest(
            "SuspensionCalibration",
            calibration.Id,
            calibration.TrailerNumber,
            auditAction,
            $"Estado: {calibration.Status}");

        _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
        {
            CompanyId = calibration.CompanyId,
            EntityName = "SuspensionCalibration",
            EntityId = calibration.Id,
            Action = auditAction,
            TrailerNumber = calibration.TrailerNumber,
            PerformedBy = actor,
            TimestampUtc = now,
            Details = $"Calibración {calibration.Folio} remolque {calibration.TrailerNumber} - Altura real {calibration.RideHeightActualMm}mm vs objetivo {calibration.RideHeightTargetMm}mm",
            IntegrityDigest = digest
        });
        await _dbContext.SaveChangesAsync(ct);

        var dto = new SuspensionCalibrationDto(
            calibration.Id,
            calibration.CompanyId,
            calibration.Folio,
            calibration.TrailerBrakeOrderId,
            calibration.TrailerNumber,
            calibration.SuspensionType,
            calibration.RideHeightTargetMm,
            calibration.RideHeightActualMm,
            calibration.AirBagCondition,
            calibration.ShockAbsorberStatus,
            calibration.AxleAlignmentDeviationDegrees,
            calibration.CalibratedBy,
            calibration.CalibrationDate,
            calibration.Status);

        return Result<SaveSuspensionCalibrationLegacyResultDto>.Success(
            new SaveSuspensionCalibrationLegacyResultDto(actionResult, message, dto));
    }

    public async Task<Result<string>> DeleteSuspensionCalibrationLegacyAsync(
        long companyId,
        long id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("El ID de empresa es obligatorio.");

        var calibration = await _dbContext.SuspensionCalibrations
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);
        if (calibration is null)
            return Result<string>.Failure("Calibración de suspensión no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        calibration.IsDeleted = true;
        calibration.Status = "CANCELADO";
        calibration.DeletedAtUtc = now;
        calibration.DeletedBy = actor;
        calibration.UpdatedAtUtc = now;
        calibration.UpdatedBy = actor;

        var policy = ResolvePolicy(companyId);
        string digest = policy.GenerateIntegrityDigest(
            "SuspensionCalibration",
            calibration.Id,
            calibration.TrailerNumber,
            "BAJA_CALIBRACION_SUSPENSION",
            "Registro cancelado");

        _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
        {
            CompanyId = calibration.CompanyId,
            EntityName = "SuspensionCalibration",
            EntityId = calibration.Id,
            Action = "BAJA_CALIBRACION_SUSPENSION",
            TrailerNumber = calibration.TrailerNumber,
            PerformedBy = actor,
            TimestampUtc = now,
            Details = $"Baja lógica de calibración {calibration.Folio}",
            IntegrityDigest = digest
        });

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó el registro.");
    }
}
