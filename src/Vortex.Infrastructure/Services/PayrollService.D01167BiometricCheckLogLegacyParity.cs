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

public partial class PayrollService
{
    public async Task<Result<List<BiometricAttendancePunchLegacyDto>>> QueryBiometricAttendancePunchesLegacyAsync(
        int companyId,
        int? deviceId = null,
        int? sentinelId = null,
        int? deviceUserId = null,
        string? search = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<BiometricAttendancePunchLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwLogChecadas.aspx Page_Load defaults: first day of current month through end of today.
        var effectiveStart = startDateUtc ?? new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var effectiveEnd = endDateUtc ?? DateTime.UtcNow.Date.AddDays(1).AddTicks(-1);

        if (effectiveStart > effectiveEnd)
            return Result<List<BiometricAttendancePunchLegacyDto>>.Failure("FechaIn no puede ser mayor a FechaFin.", "INVALID_DATE_RANGE");

        var query = _dbContext.BiometricAttendancePunchLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId
                && x.CheckTimestampUtc >= effectiveStart
                && x.CheckTimestampUtc <= effectiveEnd);

        if (deviceId is > 0)
            query = query.Where(x => x.DeviceId == deviceId.Value);

        if (sentinelId is > 0)
            query = query.Where(x => x.SentinelId == sentinelId.Value);

        if (deviceUserId is > 0)
            query = query.Where(x => x.DeviceUserId == deviceUserId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.EmployeeNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.EmployeeFullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.DeviceName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var rows = await query.OrderByDescending(x => x.CheckTimestampUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<BiometricAttendancePunchLegacyDto>>.Success(rows.Select(MapPunchDto).ToList());
    }

    public async Task<Result<BiometricAttendancePunchLegacyDto>> RecordBiometricAttendancePunchLegacyAsync(
        UpsertBiometricAttendancePunchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertBiometricAttendancePunchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<BiometricAttendancePunchLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new BiometricAttendancePunchLegacyRecord
        {
            CompanyId = request.CompanyId,
            DeviceId = request.DeviceId,
            SentinelId = request.SentinelId,
            DeviceUserId = request.DeviceUserId,
            DeviceName = request.DeviceName.Trim(),
            EmployeeNumber = request.EmployeeNumber.Trim(),
            EmployeeFullName = request.EmployeeFullName.Trim(),
            CheckType = request.CheckType.Trim().ToUpperInvariant(),
            VerificationMethod = request.VerificationMethod.Trim().ToUpperInvariant(),
            IsManualOverride = request.IsManualOverride,
            CheckTimestampUtc = request.CheckTimestampUtc == default ? DateTime.UtcNow : request.CheckTimestampUtc,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _dbContext.BiometricAttendancePunchLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<BiometricAttendancePunchLegacyDto>.Success(MapPunchDto(entity));
    }

    private static BiometricAttendancePunchLegacyDto MapPunchDto(BiometricAttendancePunchLegacyRecord x) => new(
        x.Id, x.CompanyId, x.DeviceId, x.SentinelId, x.DeviceUserId, x.DeviceName,
        x.EmployeeNumber, x.EmployeeFullName, x.CheckType, x.VerificationMethod,
        x.IsManualOverride, x.CheckTimestampUtc);
}
