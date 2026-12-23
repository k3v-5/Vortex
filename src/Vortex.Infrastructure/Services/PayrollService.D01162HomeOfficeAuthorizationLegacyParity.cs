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
    public async Task<Result<List<HomeOfficeAuthorizationLegacyDto>>> ListHomeOfficeAuthorizationsLegacyAsync(
        int companyId,
        int? workerId = null,
        string? roleMode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<HomeOfficeAuthorizationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.HomeOfficeAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (workerId is > 0)
            query = query.Where(x => x.WorkerId == workerId.Value);

        var mode = string.IsNullOrWhiteSpace(roleMode) ? "BOTH" : roleMode.Trim().ToUpperInvariant();
        var rows = await query.OrderByDescending(x => x.RequestDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);

        return Result<List<HomeOfficeAuthorizationLegacyDto>>.Success(rows.Select(x => MapHomeOfficeDto(x, mode)).ToList());
    }

    public async Task<Result<HomeOfficeAuthorizationLegacyDto>> UpsertHomeOfficeRequestLegacyAsync(
        UpsertHomeOfficeRequestLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertHomeOfficeRequestLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<HomeOfficeAuthorizationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        HomeOfficeAuthorizationRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.HomeOfficeAuthorizationRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<HomeOfficeAuthorizationLegacyDto>.Failure($"Solicitud Home Office #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new HomeOfficeAuthorizationRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.HomeOfficeAuthorizationRecords.Add(entity);
        }

        entity.PayrollNumber = request.PayrollNumber.Trim();
        entity.WorkerId = request.WorkerId;
        entity.WorkerName = request.WorkerName.Trim();
        entity.RequestDateUtc = request.RequestDateUtc;
        entity.StartTime = request.StartTime.Trim();
        entity.EndTime = request.EndTime.Trim();
        entity.Hours = request.Hours;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<HomeOfficeAuthorizationLegacyDto>.Success(MapHomeOfficeDto(entity, "BOTH"));
    }

    public async Task<Result<HomeOfficeAuthorizationLegacyDto>> ProcessHomeOfficeAuthorizationLegacyAsync(
        ProcessHomeOfficeAuthorizationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ProcessHomeOfficeAuthorizationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<HomeOfficeAuthorizationLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _dbContext.HomeOfficeAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.RequestId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<HomeOfficeAuthorizationLegacyDto>.Failure($"Solicitud Home Office #{request.RequestId} no encontrada.", "NOT_FOUND");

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
        return Result<HomeOfficeAuthorizationLegacyDto>.Success(MapHomeOfficeDto(entity, stage));
    }

    private static HomeOfficeAuthorizationLegacyDto MapHomeOfficeDto(HomeOfficeAuthorizationRecord x, string roleMode)
    {
        var allowJefe = roleMode is "JEFE" or "BOTH";
        var allowRh = roleMode is "RH" or "BOTH";
        return new HomeOfficeAuthorizationLegacyDto(
            x.Id,
            x.CompanyId,
            x.PayrollNumber,
            x.WorkerId,
            x.WorkerName,
            x.RequestDateUtc,
            x.StartTime,
            x.EndTime,
            x.Hours,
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
