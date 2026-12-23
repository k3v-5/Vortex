using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<IReadOnlyList<WorkerTerminationRequestRowLegacyDto>>> ListWorkerTerminationRequestsLegacyAsync(
        int companyId,
        string? statusFilter = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkerTerminationRequestRowLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        string effectiveStatus = string.IsNullOrWhiteSpace(statusFilter)
            ? "PENDIENTE"
            : statusFilter.Trim().ToUpperInvariant();

        var query = _dbContext.EmployeeSeparationRequestLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && r.RequestStatus != "ELIMINADO");

        if (!string.Equals(effectiveStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(r => r.RequestStatus == effectiveStatus);

        var rows = await query
            .OrderByDescending(r => r.Id)
            .Select(r => new WorkerTerminationRequestRowLegacyDto(
                r.Id,
                r.CompanyId,
                r.EmployeeTerminationRequestId,
                r.RequesterEmployeeId,
                r.RequesterEmployeeName,
                r.TargetEmployeeId,
                r.TargetEmployeeName,
                r.Observations,
                r.RequestStatus,
                r.AuthorizedBy,
                r.AuthorizedAtUtc,
                !string.Equals(r.RequestStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase),
                r.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WorkerTerminationRequestRowLegacyDto>>.Success(rows);
    }

    public async Task<Result<WorkerTerminationBatchActionResultLegacyDto>> AuthorizeWorkerTerminationRequestsLegacyAsync(
        BatchWorkerTerminationRequestLegacyDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.RequestIds == null || request.RequestIds.Count == 0)
            return Result<WorkerTerminationBatchActionResultLegacyDto>.Failure("Seleccione los trabajadores que desea dar de baja ", "VALIDATION_ERROR");

        var validation = await new BatchWorkerTerminationRequestLegacyDtoValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerTerminationBatchActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();
        var ids = request.RequestIds.Distinct().ToList();

        var records = await _dbContext.EmployeeSeparationRequestLegacyRecords
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id) && r.RequestStatus == "PENDIENTE")
            .ToListAsync(cancellationToken);

        int processed = 0;
        foreach (var record in records)
        {
            record.RequestStatus = "AUTORIZADO";
            record.AuthorizedBy = actor;
            record.AuthorizedAtUtc = now;
            record.UpdatedBy = actor;
            record.UpdatedAtUtc = now;

            if (record.EmployeeTerminationRequestId.HasValue)
            {
                var linked = await _dbContext.EmployeeTerminationRequests
                    .FirstOrDefaultAsync(t => t.Id == record.EmployeeTerminationRequestId.Value && t.CompanyId == request.CompanyId && !t.IsDeleted, cancellationToken);
                if (linked != null)
                {
                    linked.HrApprovalStatus = "Approved";
                    linked.HrApprovedBy = actor;
                    linked.HrApprovedAtUtc = now;
                    linked.UpdatedBy = actor;
                    linked.UpdatedAtUtc = now;
                }
            }

            processed++;
        }

        if (processed > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WorkerTerminationBatchActionResultLegacyDto>.Success(
            new WorkerTerminationBatchActionResultLegacyDto(processed, $"Se autorizaron {processed} solicitudes."));
    }

    public async Task<Result<WorkerTerminationBatchActionResultLegacyDto>> RejectWorkerTerminationRequestsLegacyAsync(
        BatchWorkerTerminationRequestLegacyDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.RequestIds == null || request.RequestIds.Count == 0)
            return Result<WorkerTerminationBatchActionResultLegacyDto>.Failure("Seleccione las solicitudes que desea rechazar ", "VALIDATION_ERROR");

        var validation = await new BatchWorkerTerminationRequestLegacyDtoValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<WorkerTerminationBatchActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();
        var ids = request.RequestIds.Distinct().ToList();

        var records = await _dbContext.EmployeeSeparationRequestLegacyRecords
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id) && r.RequestStatus != "ELIMINADO" && r.RequestStatus != "AUTORIZADO")
            .ToListAsync(cancellationToken);

        int processed = 0;
        foreach (var record in records)
        {
            record.RequestStatus = "RECHAZADO";
            record.UpdatedBy = actor;
            record.UpdatedAtUtc = now;
            processed++;
        }

        if (processed > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WorkerTerminationBatchActionResultLegacyDto>.Success(
            new WorkerTerminationBatchActionResultLegacyDto(processed, $"Se eliminaron {processed} solicitudes."));
    }

    public async Task<Result<string>> DeleteWorkerTerminationRequestLegacyAsync(
        DeleteSingleWorkerTerminationRequestLegacyDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new DeleteSingleWorkerTerminationRequestLegacyDtoValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<string>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var record = await _dbContext.EmployeeSeparationRequestLegacyRecords
            .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == request.CompanyId && !r.IsDeleted, cancellationToken);

        if (record == null)
            return Result<string>.Failure("Solicitud de baja no encontrada.", "NOT_FOUND");

        if (string.Equals(record.RequestStatus, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
            return Result<string>.Failure("No se puede eliminar una solicitud ya autorizada.", "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();
        record.RequestStatus = "ELIMINADO";
        record.UpdatedBy = actor;
        record.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("La solicitud fue Eliminado!.");
    }
}
