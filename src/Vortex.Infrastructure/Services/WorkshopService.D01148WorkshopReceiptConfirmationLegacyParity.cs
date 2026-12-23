using System;
using System.Collections.Generic;
using System.Globalization;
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
    public async Task<Result<List<WorkshopPartReceiptLegacyDto>>> ListWorkshopPartReceiptsLegacyAsync(
        int companyId,
        string? itemCode = null,
        string? productName = null,
        string? warehouseName = null,
        bool? onlyPending = null,
        int? maintenanceOrderId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<WorkshopPartReceiptLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WorkshopPartReceiptConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(itemCode))
            query = query.Where(x => x.ItemCode.Contains(itemCode.Trim()));

        if (!string.IsNullOrWhiteSpace(productName))
            query = query.Where(x => x.ProductName.Contains(productName.Trim()));

        if (!string.IsNullOrWhiteSpace(warehouseName))
            query = query.Where(x => x.WarehouseName.Contains(warehouseName.Trim()));

        if (onlyPending == true)
            query = query.Where(x => x.Status == "PENDIENTE");

        if (maintenanceOrderId is > 0)
            query = query.Where(x => x.MaintenanceOrderId == maintenanceOrderId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<WorkshopPartReceiptLegacyDto>>.Success(rows.Select(MapWorkshopPartReceiptDto).ToList());
    }

    public async Task<Result<int?>> GetAssignedWorkerForMaintenanceDetailLegacyAsync(
        int companyId,
        int maintenanceDetailId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || maintenanceDetailId <= 0)
            return Result<int?>.Failure("Parámetros inválidos.", "VALIDATION_ERROR");

        var workerId = await _dbContext.WorkshopPartReceiptConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.MaintenanceDetailId == maintenanceDetailId && x.AssignedWorkerId != null)
            .Select(x => x.AssignedWorkerId)
            .FirstOrDefaultAsync(ct);

        return Result<int?>.Success(workerId);
    }

    public async Task<Result<WorkshopPartReceiptLegacyDto>> UpsertWorkshopPartReceiptLegacyAsync(
        UpsertWorkshopPartReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWorkshopPartReceiptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WorkshopPartReceiptLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = new WorkshopPartReceiptConfirmationRecord
        {
            CompanyId = request.CompanyId,
            MaintenanceOrderId = request.MaintenanceOrderId,
            MaintenanceDetailId = request.MaintenanceDetailId,
            AssignedWorkerId = request.AssignedWorkerId,
            ItemCode = request.ItemCode.Trim().ToUpperInvariant(),
            ProductName = request.ProductName.Trim(),
            WarehouseName = request.WarehouseName.Trim(),
            Quantity = request.Quantity,
            UnitCost = request.UnitCost,
            DofExchangeRateApplied = 1m,
            IsDofRateApplied = false,
            Status = "PENDIENTE",
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _dbContext.WorkshopPartReceiptConfirmationRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopPartReceiptLegacyDto>.Success(MapWorkshopPartReceiptDto(entity));
    }

    public async Task<Result<List<WorkshopPartReceiptLegacyDto>>> ConfirmWorkshopPartReceiptsBatchLegacyAsync(
        ConfirmWorkshopPartReceiptsBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ConfirmWorkshopPartReceiptsBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<WorkshopPartReceiptLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        if (request.ReceiverId <= 0 || string.IsNullOrWhiteSpace(request.ReceiverPinOrPassword))
            return Result<List<WorkshopPartReceiptLegacyDto>>.Failure("Usuario y/o Password No Valido.", "INVALID_RECEIVER_CREDENTIALS");

        var distinctIds = request.ReceiptIds.Where(x => x > 0).Distinct().ToList();
        var entities = await _dbContext.WorkshopPartReceiptConfirmationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (entities.Count == 0)
            return Result<List<WorkshopPartReceiptLegacyDto>>.Failure(
                "El registro no fue Actualizado! intente mas tarde o llame a soporte por favor.",
                "NOT_FOUND");

        // Legacy parity (brwConfirmarRecepcionTaller.aspx.cs L237-250): VALIDA_TOMA_TC_DOF_PARA_SALIDAS_DE_ALMACEN
        var dofRuleActive = await _dbContext.CompanyBusinessRuleConfigRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.RuleCode == "VALIDA_TOMA_TC_DOF_PARA_SALIDAS_DE_ALMACEN"
                && x.IsActive, ct);

        decimal dofRate = 1m;
        if (dofRuleActive)
        {
            var dofParam = await _dbContext.CompanyParameterSettings
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ParameterKey == "DOF_EXCHANGE_RATE")
                .Select(x => x.ParameterValue)
                .FirstOrDefaultAsync(ct);

            if (!string.IsNullOrWhiteSpace(dofParam)
                && decimal.TryParse(dofParam.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedRate)
                && parsedRate > 0m)
            {
                dofRate = parsedRate;
            }
        }

        var actor = request.User.Trim();
        var receiverType = string.IsNullOrWhiteSpace(request.ReceiverUserType) ? "TRABAJADOR" : request.ReceiverUserType.Trim().ToUpperInvariant();
        var nowUtc = DateTime.UtcNow;

        foreach (var entity in entities)
        {
            entity.Status = "CONFIRMADO";
            entity.ConfirmedReceiverId = request.ReceiverId;
            entity.ConfirmedReceiverType = receiverType;
            entity.IsDofRateApplied = dofRuleActive;
            entity.DofExchangeRateApplied = dofRuleActive ? dofRate : 1m;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<WorkshopPartReceiptLegacyDto>>.Success(entities.Select(MapWorkshopPartReceiptDto).ToList());
    }

    public async Task<Result<bool>> CancelWorkshopPartReceiptLegacyAsync(
        int companyId,
        int receiptId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.WorkshopPartReceiptConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == receiptId, ct);

        if (entity == null)
            return Result<bool>.Failure("El registro no fue Cancelado! intente mas tarde o llame a soporte por favor.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static WorkshopPartReceiptLegacyDto MapWorkshopPartReceiptDto(WorkshopPartReceiptConfirmationRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.MaintenanceOrderId,
            x.MaintenanceDetailId,
            x.AssignedWorkerId,
            x.ItemCode,
            x.ProductName,
            x.WarehouseName,
            x.Quantity,
            x.UnitCost,
            x.DofExchangeRateApplied,
            x.IsDofRateApplied,
            x.Status,
            x.AuthorizedBy,
            x.ConfirmedReceiverId,
            x.ConfirmedReceiverType);
}
