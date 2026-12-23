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

public partial class WorkshopService
{
    public async Task<Result<List<AssignedToolLoanLegacyDto>>> ListAssignedToolLoansLegacyAsync(
        int companyId,
        string? bitacoraFolio = null,
        string? trailerNumber = null,
        string? workerName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AssignedToolLoanLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.AssignedToolLoanRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(bitacoraFolio))
            query = query.Where(x => x.BitacoraFolio.Contains(bitacoraFolio.Trim()));

        if (!string.IsNullOrWhiteSpace(trailerNumber))
            query = query.Where(x => x.TrailerNumber.Contains(trailerNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(workerName))
            query = query.Where(x => x.WorkerName.Contains(workerName.Trim()));

        if (startDateUtc.HasValue)
            query = query.Where(x => x.LoanDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.LoanDateUtc <= endDateUtc.Value);

        var rows = await query
            .OrderByDescending(x => x.LoanDateUtc)
            .ThenBy(x => x.WorkerName)
            .ToListAsync(ct);

        return Result<List<AssignedToolLoanLegacyDto>>.Success(rows.Select(MapToolLoanDto).ToList());
    }

    public async Task<Result<AssignedToolLoanLegacyDto>> UpsertAssignedToolLoanLegacyAsync(
        UpsertAssignedToolLoanLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertAssignedToolLoanLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AssignedToolLoanLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        AssignedToolLoanRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.AssignedToolLoanRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<AssignedToolLoanLegacyDto>.Failure($"Resguardo de herramienta #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new AssignedToolLoanRecord
            {
                CompanyId = request.CompanyId,
                PendingReturnQty = decimal.Round(request.AssignedQty, 4),
                LastMovementType = 1,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.AssignedToolLoanRecords.Add(entity);
        }

        entity.WorkerId = request.WorkerId;
        entity.WorkerName = request.WorkerName.Trim();
        entity.WarehouseId = request.WarehouseId;
        entity.ToolId = request.ToolId;
        entity.ToolName = request.ToolName.Trim();
        entity.BitacoraFolio = request.BitacoraFolio.Trim();
        entity.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
        entity.LoanDateUtc = request.LoanDateUtc;
        entity.AssignedQty = decimal.Round(request.AssignedQty, 4);
        if (request.Id == 0)
            entity.PendingReturnQty = entity.AssignedQty;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<AssignedToolLoanLegacyDto>.Success(MapToolLoanDto(entity));
    }

    public async Task<Result<AssignedToolLoanLegacyDto>> ReturnAssignedToolLegacyAsync(
        ReturnAssignedToolLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ReturnAssignedToolLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AssignedToolLoanLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _dbContext.AssignedToolLoanRecords
            .FirstOrDefaultAsync(x => x.Id == request.LoanId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<AssignedToolLoanLegacyDto>.Failure($"Resguardo de herramienta #{request.LoanId} no encontrado.", "NOT_FOUND");

        if (request.ReturnQty <= 0m || request.ReturnQty > entity.PendingReturnQty)
            return Result<AssignedToolLoanLegacyDto>.Failure(
                "Cantidad a ingresar en el almacén no es correcta.",
                "INVALID_RETURN_QUANTITY");

        var movementType = request.ReturnQty < entity.PendingReturnQty ? 3 : 2;
        entity.PendingReturnQty = decimal.Round(entity.PendingReturnQty - request.ReturnQty, 4);
        entity.LastMovementType = movementType;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<AssignedToolLoanLegacyDto>.Success(MapToolLoanDto(entity));
    }

    private static AssignedToolLoanLegacyDto MapToolLoanDto(AssignedToolLoanRecord r) => new(
        r.Id, r.CompanyId, r.WorkerId, r.WorkerName, r.WarehouseId, r.ToolId, r.ToolName,
        r.BitacoraFolio, r.TrailerNumber, r.LoanDateUtc, r.AssignedQty, r.PendingReturnQty, r.LastMovementType);
}
