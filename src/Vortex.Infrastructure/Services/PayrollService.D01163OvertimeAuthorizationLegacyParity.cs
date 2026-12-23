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
    public async Task<Result<List<OvertimeAuthorizationLegacyDto>>> ListOvertimeAuthorizationsLegacyAsync(
        int companyId,
        int? workerId = null,
        string? roleMode = null,
        string? approvalStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<OvertimeAuthorizationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.OvertimeAuthorizationLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (workerId is > 0)
            query = query.Where(x => x.WorkerId == workerId.Value);

        var mode = string.IsNullOrWhiteSpace(roleMode) ? "BOTH" : roleMode.Trim().ToUpperInvariant();
        var rows = await query.OrderByDescending(x => x.RequestDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var mapped = rows.Select(x => MapOvertimeDto(x, mode)).ToList();

        if (!string.IsNullOrWhiteSpace(approvalStatus))
        {
            var st = approvalStatus.Trim().ToUpperInvariant();
            mapped = mapped.Where(x => x.ApprovalStatus == st).ToList();
        }

        return Result<List<OvertimeAuthorizationLegacyDto>>.Success(mapped);
    }

    public async Task<Result<OvertimeAuthorizationLegacyDto>> UpsertOvertimeAuthorizationLegacyAsync(
        UpsertOvertimeAuthorizationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertOvertimeAuthorizationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OvertimeAuthorizationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        OvertimeAuthorizationLegacyRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.OvertimeAuthorizationLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<OvertimeAuthorizationLegacyDto>.Failure($"Solicitud de horas extra #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new OvertimeAuthorizationLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.OvertimeAuthorizationLegacyRecords.Add(entity);
        }

        var overtimeType = request.OvertimeType.Trim().ToUpperInvariant();
        var multiplier = overtimeType switch
        {
            "TRIPLE" => 3m,
            "DOBLE" => 2m,
            _ => 1m
        };

        entity.Folio = request.Folio.Trim();
        entity.WorkerId = request.WorkerId;
        entity.PayrollNumber = request.PayrollNumber.Trim();
        entity.WorkerName = request.WorkerName.Trim();
        entity.Department = request.Department.Trim();
        entity.OvertimeType = overtimeType;
        entity.RequestDateUtc = request.RequestDateUtc;
        entity.StartTime = request.StartTime.Trim();
        entity.EndTime = request.EndTime.Trim();
        entity.Hours = request.Hours;
        entity.HourlyRateMxn = request.HourlyRateMxn;
        entity.TotalAmountMxn = Math.Round(request.Hours * request.HourlyRateMxn * multiplier, 4);
        entity.Reason = request.Reason.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<OvertimeAuthorizationLegacyDto>.Success(MapOvertimeDto(entity, "BOTH"));
    }

    public async Task<Result<OvertimeAuthorizationLegacyDto>> ProcessOvertimeAuthorizationLegacyAsync(
        ProcessOvertimeAuthorizationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ProcessOvertimeAuthorizationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OvertimeAuthorizationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _dbContext.OvertimeAuthorizationLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.RequestId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<OvertimeAuthorizationLegacyDto>.Failure($"Solicitud de horas extra #{request.RequestId} no encontrada.", "NOT_FOUND");

        var stage = request.ApprovalStage.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        if (stage == "JEFE")
        {
            entity.SupervisorApproved = request.Approve;
            entity.SupervisorApprovedAtUtc = request.Approve ? DateTime.UtcNow : null;
            entity.SupervisorApprovedBy = request.Approve ? actor : null;
        }
        else
        {
            entity.HrApproved = request.Approve;
            entity.HrApprovedAtUtc = request.Approve ? DateTime.UtcNow : null;
            entity.HrApprovedBy = request.Approve ? actor : null;
        }

        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<OvertimeAuthorizationLegacyDto>.Success(MapOvertimeDto(entity, stage));
    }

    private static OvertimeAuthorizationLegacyDto MapOvertimeDto(OvertimeAuthorizationLegacyRecord x, string roleMode)
    {
        var allowJefe = roleMode is "JEFE" or "BOTH";
        var allowRh = roleMode is "RH" or "BOTH";
        var approvalStatus = x.HrApproved
            ? "APPROVED"
            : (x.SupervisorApproved ? "SUPERVISOR_APPROVED" : "PENDING");

        return new OvertimeAuthorizationLegacyDto(
            x.Id,
            x.CompanyId,
            x.Folio,
            x.WorkerId,
            x.PayrollNumber,
            x.WorkerName,
            x.Department,
            x.OvertimeType,
            x.RequestDateUtc,
            x.StartTime,
            x.EndTime,
            x.Hours,
            x.HourlyRateMxn,
            x.TotalAmountMxn,
            x.Reason,
            approvalStatus,
            x.SupervisorApproved,
            x.SupervisorApprovedAtUtc,
            x.SupervisorApprovedBy,
            x.HrApproved,
            x.HrApprovedAtUtc,
            x.HrApprovedBy,
            allowJefe && !x.SupervisorApproved,
            allowJefe && x.SupervisorApproved,
            allowRh && !x.HrApproved,
            allowRh && x.HrApproved);
    }
}
