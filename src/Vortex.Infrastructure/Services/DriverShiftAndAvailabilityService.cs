using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class DriverShiftAndAvailabilityService : IDriverShiftAndAvailabilityService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<DriverShiftAndAvailabilityService> _logger;

    public DriverShiftAndAvailabilityService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<DriverShiftAndAvailabilityService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    #region 1. Disponibilidad Diaria de Operadores

    public async Task<Result<DriverDailyAvailabilityRecordDto>> CreateDailyAvailabilityAsync(
        RegisterDriverDailyAvailabilityRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new RegisterDriverDailyAvailabilityValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<DriverDailyAvailabilityRecordDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var policy = _policyProvider.GetPolicy<IDriverShiftAndAvailabilityPolicy>(request.CompanyId);
            var dateOnly = request.AvailabilityDateUtc.Date;

            var rawSig = $"{policy.CryptoSealPrefix}:{request.CompanyId}:{request.DriverId}:{dateOnly:yyyyMMdd}:{request.AvailabilityStatus}:{request.DrivingHoursAccumulated}:{request.RestHoursAccumulated}";
            var signature = ComputeSha256(rawSig);

            var existing = await _dbContext.DriverDailyAvailabilityRecords
                .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId &&
                                         r.AvailabilityDateUtc.Date == dateOnly &&
                                         r.DriverId == request.DriverId &&
                                         !r.IsDeleted, ct);

            if (existing != null)
            {
                existing.DriverName = request.DriverName;
                existing.DriverEmployeeNumber = request.DriverEmployeeNumber;
                existing.AssignedTractorId = request.AssignedTractorId;
                existing.TractorEconomicNumber = request.TractorEconomicNumber;
                existing.AssignedTrailerId = request.AssignedTrailerId;
                existing.TrailerEconomicNumber = request.TrailerEconomicNumber;
                existing.OperationalCellId = request.OperationalCellId;
                existing.OperationalCellName = request.OperationalCellName;
                existing.AvailabilityStatus = request.AvailabilityStatus;
                existing.DrivingHoursAccumulated = request.DrivingHoursAccumulated;
                existing.RestHoursAccumulated = request.RestHoursAccumulated;
                existing.IsOnCallGuard = request.IsOnCallGuard;
                existing.IsTeamDrivingEligible = request.IsTeamDrivingEligible;
                existing.Notes = request.Notes;
                existing.DigitalSignatureSha256 = signature;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = request.CreatedBy;

                await _dbContext.SaveChangesAsync(ct);
                return Result<DriverDailyAvailabilityRecordDto>.Success(MapToDto(existing));
            }

            var record = new DriverDailyAvailabilityRecord
            {
                CompanyId = request.CompanyId,
                AvailabilityDateUtc = dateOnly,
                DriverId = request.DriverId,
                DriverName = request.DriverName,
                DriverEmployeeNumber = request.DriverEmployeeNumber,
                AssignedTractorId = request.AssignedTractorId,
                TractorEconomicNumber = request.TractorEconomicNumber,
                AssignedTrailerId = request.AssignedTrailerId,
                TrailerEconomicNumber = request.TrailerEconomicNumber,
                OperationalCellId = request.OperationalCellId,
                OperationalCellName = request.OperationalCellName,
                AvailabilityStatus = request.AvailabilityStatus,
                DrivingHoursAccumulated = request.DrivingHoursAccumulated,
                RestHoursAccumulated = request.RestHoursAccumulated,
                IsOnCallGuard = request.IsOnCallGuard,
                IsTeamDrivingEligible = request.IsTeamDrivingEligible,
                Notes = request.Notes,
                DigitalSignatureSha256 = signature,
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            _dbContext.DriverDailyAvailabilityRecords.Add(record);
            await _dbContext.SaveChangesAsync(ct);

            return Result<DriverDailyAvailabilityRecordDto>.Success(MapToDto(record));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar disponibilidad diaria para el operador {DriverId}", request.DriverId);
            return Result<DriverDailyAvailabilityRecordDto>.Failure($"Error al registrar disponibilidad: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<DriverDailyAvailabilityRecordDto>>> GetDailyAvailabilityRecordsAsync(
        int companyId,
        DateTime? date = null,
        string? status = null,
        int? cellId = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.DriverDailyAvailabilityRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (date.HasValue)
            {
                var targetDate = date.Value.Date;
                query = query.Where(r => r.AvailabilityDateUtc.Date == targetDate);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.AvailabilityStatus == status);
            }

            if (cellId.HasValue && cellId.Value > 0)
            {
                query = query.Where(r => r.OperationalCellId == cellId.Value);
            }

            var records = await query
                .OrderByDescending(r => r.AvailabilityDateUtc)
                .ThenBy(r => r.DriverName)
                .ToListAsync(ct);

            var dtos = records.Select(MapToDto).ToList();
            return Result<IReadOnlyList<DriverDailyAvailabilityRecordDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar registros de disponibilidad para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<DriverDailyAvailabilityRecordDto>>.Failure($"Error al consultar disponibilidad: {ex.Message}");
        }
    }

    #endregion

    #region Mappings y Helpers Criptográficos

    private static DriverDailyAvailabilityRecordDto MapToDto(DriverDailyAvailabilityRecord entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.AvailabilityDateUtc,
            entity.DriverId,
            entity.DriverName,
            entity.DriverEmployeeNumber,
            entity.AssignedTractorId,
            entity.TractorEconomicNumber,
            entity.AssignedTrailerId,
            entity.TrailerEconomicNumber,
            entity.OperationalCellId,
            entity.OperationalCellName,
            entity.AvailabilityStatus,
            entity.DrivingHoursAccumulated,
            entity.RestHoursAccumulated,
            entity.IsOnCallGuard,
            entity.IsTeamDrivingEligible,
            entity.Notes,
            entity.DigitalSignatureSha256,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

    private static string ComputeSha256(string input)
    {
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(input);
    }

    #endregion
}
