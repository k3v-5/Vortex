using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    // =========================================================================
    // L717: brwcertificadospreenfriado.aspx (YardPreCoolingCertificateRecords)
    // =========================================================================

    public async Task<Result<List<YardPreCoolingCertificateItemLegacyDto>>> GetYardPreCoolingCertificatesAsync(
        int companyId,
        string? filter = null,
        bool? isInspectionApproved = null,
        string? inspectionYardLocation = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<YardPreCoolingCertificateItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.YardPreCoolingCertificateRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var term = filter.Trim().ToUpperInvariant();
                query = query.Where(x =>
                    x.CertificateFolio.ToUpper().Contains(term) ||
                    x.TrailerEconomicNumber.ToUpper().Contains(term) ||
                    x.ReeferEquipmentCode.ToUpper().Contains(term) ||
                    x.InspectorFullName.ToUpper().Contains(term));
            }

            if (isInspectionApproved.HasValue)
                query = query.Where(x => x.IsInspectionApproved == isInspectionApproved.Value);

            if (!string.IsNullOrWhiteSpace(inspectionYardLocation))
            {
                var yard = inspectionYardLocation.Trim().ToUpperInvariant();
                query = query.Where(x => x.InspectionYardLocation.ToUpper() == yard);
            }

            var entities = await query.OrderByDescending(x => x.InspectionDateUtc).ToListAsync(ct);
            return Result<List<YardPreCoolingCertificateItemLegacyDto>>.Success(entities.Select(MapPreCoolingDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<YardPreCoolingCertificateItemLegacyDto>>.Failure(
                $"Error al consultar certificados de pre-enfriado: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<YardPreCoolingCertificateItemLegacyDto>> SaveYardPreCoolingCertificateAsync(
        SaveYardPreCoolingCertificateLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SaveYardPreCoolingCertificateLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<YardPreCoolingCertificateItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            // Regla de hermeticidad y temperatura meta alcanzada
            bool isApproved = request.AreDoorSealsIntact
                && request.FinalPreCoolTemperatureCelsius <= request.TargetPreCoolTemperatureCelsius;

            var nowUtc = DateTime.UtcNow;
            var actor = request.User.Trim();
            YardPreCoolingCertificateRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.YardPreCoolingCertificateRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

                if (entity == null)
                    return Result<YardPreCoolingCertificateItemLegacyDto>.Failure("Certificado de pre-enfriado no encontrado.", "NOT_FOUND");
            }
            else
            {
                var count = await _dbContext.YardPreCoolingCertificateRecords.CountAsync(x => x.CompanyId == request.CompanyId, ct);
                entity = new YardPreCoolingCertificateRecord
                {
                    CompanyId = request.CompanyId,
                    CertificateFolio = $"PREC-{nowUtc:yyyy}-{(count + 1):D5}",
                    InspectionDateUtc = nowUtc,
                    Status = "ACTIVO",
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor
                };
                _dbContext.YardPreCoolingCertificateRecords.Add(entity);
            }

            entity.TrailerEconomicNumber = request.TrailerEconomicNumber.Trim().ToUpperInvariant();
            entity.ReeferEquipmentCode = request.ReeferEquipmentCode.Trim().ToUpperInvariant();
            entity.InspectionYardLocation = request.InspectionYardLocation.Trim();
            entity.AmbientTemperatureCelsius = request.AmbientTemperatureCelsius;
            entity.InitialBoxTemperatureCelsius = request.InitialBoxTemperatureCelsius;
            entity.TargetPreCoolTemperatureCelsius = request.TargetPreCoolTemperatureCelsius;
            entity.FinalPreCoolTemperatureCelsius = request.FinalPreCoolTemperatureCelsius;
            entity.PreCoolingDurationMinutes = request.PreCoolingDurationMinutes;
            entity.AreDoorSealsIntact = request.AreDoorSealsIntact;
            entity.IsInspectionApproved = isApproved;
            entity.InspectorFullName = request.InspectorFullName.Trim();
            entity.Observations = request.Observations?.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<YardPreCoolingCertificateItemLegacyDto>.Success(MapPreCoolingDto(entity));
        }
        catch (Exception ex)
        {
            return Result<YardPreCoolingCertificateItemLegacyDto>.Failure(
                $"Error al guardar certificado de pre-enfriado: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L721: brwcitasmuelledock.aspx (YardDockAppointmentRecords)
    // =========================================================================

    public async Task<Result<List<YardDockAppointmentItemLegacyDto>>> GetYardDockAppointmentsAsync(
        int companyId,
        string? filter = null,
        string? status = null,
        string? appointmentType = null,
        CancellationToken ct = default)
    {
        try
        {
            if (companyId <= 0)
                return Result<List<YardDockAppointmentItemLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var query = _dbContext.YardDockAppointmentRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var term = filter.Trim().ToUpperInvariant();
                query = query.Where(x =>
                    x.Folio.ToUpper().Contains(term) ||
                    x.YardName.ToUpper().Contains(term) ||
                    x.AssignedDockDoor.ToUpper().Contains(term) ||
                    x.VehiclePlates.ToUpper().Contains(term) ||
                    x.DriverName.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var st = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.Status.ToUpper() == st);
            }

            if (!string.IsNullOrWhiteSpace(appointmentType))
            {
                var at = appointmentType.Trim().ToUpperInvariant();
                query = query.Where(x => x.AppointmentType.ToUpper() == at);
            }

            var entities = await query.OrderBy(x => x.ScheduledStartUtc).ToListAsync(ct);
            return Result<List<YardDockAppointmentItemLegacyDto>>.Success(entities.Select(MapDockAppointmentDto).ToList());
        }
        catch (Exception ex)
        {
            return Result<List<YardDockAppointmentItemLegacyDto>>.Failure(
                $"Error al consultar citas de muelle y descarga: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<YardDockAppointmentItemLegacyDto>> SaveYardDockAppointmentAsync(
        SaveYardDockAppointmentLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new SaveYardDockAppointmentLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<YardDockAppointmentItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var yard = request.YardName.Trim();
            var door = request.AssignedDockDoor.Trim().ToUpperInvariant();

            bool conflict = await _dbContext.YardDockAppointmentRecords
                .AsNoTracking()
                .AnyAsync(x => !x.IsDeleted
                    && x.CompanyId == request.CompanyId
                    && x.Id != request.Id
                    && x.Status != "CANCELADA"
                    && x.Status != "COMPLETADA"
                    && x.YardName == yard
                    && x.AssignedDockDoor == door
                    && request.ScheduledStartUtc < x.ScheduledEndUtc
                    && request.ScheduledEndUtc > x.ScheduledStartUtc, ct);

            if (conflict)
                return Result<YardDockAppointmentItemLegacyDto>.Failure(
                    $"La rampa '{door}' en '{yard}' ya tiene una cita empalmada en el horario indicado.", "CONFLICTING_DOCK_SLOT");

            var nowUtc = DateTime.UtcNow;
            var actor = request.User.Trim();
            YardDockAppointmentRecord? entity = null;

            if (request.Id > 0)
            {
                entity = await _dbContext.YardDockAppointmentRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);
                if (entity == null)
                    return Result<YardDockAppointmentItemLegacyDto>.Failure("Cita de muelle no encontrada.", "NOT_FOUND");
            }
            else
            {
                var count = await _dbContext.YardDockAppointmentRecords.CountAsync(x => x.CompanyId == request.CompanyId, ct);
                entity = new YardDockAppointmentRecord
                {
                    CompanyId = request.CompanyId,
                    Folio = $"CITA-{nowUtc:yyyy}-{(count + 1):D5}",
                    Status = "PROGRAMADA",
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor
                };
                _dbContext.YardDockAppointmentRecords.Add(entity);
            }

            entity.YardName = yard;
            entity.AppointmentType = request.AppointmentType.Trim().ToUpperInvariant();
            entity.ScheduledStartUtc = request.ScheduledStartUtc;
            entity.ScheduledEndUtc = request.ScheduledEndUtc;
            entity.AssignedDockDoor = door;
            entity.VehiclePlates = request.VehiclePlates.Trim().ToUpperInvariant();
            entity.DriverName = request.DriverName.Trim();
            entity.CargoDescription = request.CargoDescription?.Trim();
            entity.PalletsOrPackagesCount = request.PalletsOrPackagesCount;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;

            await _dbContext.SaveChangesAsync(ct);
            return Result<YardDockAppointmentItemLegacyDto>.Success(MapDockAppointmentDto(entity));
        }
        catch (Exception ex)
        {
            return Result<YardDockAppointmentItemLegacyDto>.Failure(
                $"Error al programar cita de muelle: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<YardDockAppointmentItemLegacyDto>> UpdateYardDockAppointmentStatusAsync(
        UpdateYardDockAppointmentStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var valResult = await new UpdateYardDockAppointmentStatusLegacyRequestValidator().ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Result<YardDockAppointmentItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");

            var entity = await _dbContext.YardDockAppointmentRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (entity == null)
                return Result<YardDockAppointmentItemLegacyDto>.Failure("Cita de muelle no encontrada.", "NOT_FOUND");

            entity.Status = request.NewStatus.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = request.User.Trim();

            await _dbContext.SaveChangesAsync(ct);
            return Result<YardDockAppointmentItemLegacyDto>.Success(MapDockAppointmentDto(entity));
        }
        catch (Exception ex)
        {
            return Result<YardDockAppointmentItemLegacyDto>.Failure(
                $"Error al actualizar estatus de cita de muelle: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static YardPreCoolingCertificateItemLegacyDto MapPreCoolingDto(YardPreCoolingCertificateRecord x) => new(
        x.Id, x.CompanyId, x.CertificateFolio, x.TrailerEconomicNumber, x.ReeferEquipmentCode,
        x.InspectionYardLocation, x.InspectionDateUtc, x.AmbientTemperatureCelsius, x.InitialBoxTemperatureCelsius,
        x.TargetPreCoolTemperatureCelsius, x.FinalPreCoolTemperatureCelsius, x.PreCoolingDurationMinutes,
        x.AreDoorSealsIntact, x.IsInspectionApproved, x.InspectorFullName, x.Observations,
        x.Status, x.CreatedAtUtc, x.CreatedBy);

    private static YardDockAppointmentItemLegacyDto MapDockAppointmentDto(YardDockAppointmentRecord x) => new(
        x.Id, x.CompanyId, x.Folio, x.YardName, x.AppointmentType, x.ScheduledStartUtc, x.ScheduledEndUtc,
        x.AssignedDockDoor, x.VehiclePlates, x.DriverName, x.CargoDescription, x.PalletsOrPackagesCount,
        x.Status, x.CreatedAtUtc, x.CreatedBy);
}
