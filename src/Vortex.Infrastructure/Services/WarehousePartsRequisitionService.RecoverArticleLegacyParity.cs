using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehousePartsRequisitionService
{
    public async Task<Result<IReadOnlyList<WorkshopPartRecoveryRequisitionLegacyDto>>> ListRecoveryRequisitionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<WorkshopPartRecoveryRequisitionLegacyDto>>.Failure("Empresa requerida.");

        var requisitions = await _dbContext.WorkshopPartRecoveryRequisitions
            .AsNoTracking()
            .Include(r => r.RecoveryEntries)
            .Where(r => r.CompanyId == companyId)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopPartRecoveryRequisitionLegacyDto>>.Success(
            requisitions.Select(MapToRecoveryRequisitionDto).ToList());
    }

    public async Task<Result<WorkshopPartRecoveryRequisitionLegacyDto>> GetRecoveryRequisitionLegacyByIdAsync(
        int companyId,
        int requisitionId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("Empresa requerida.");
        var req = await _dbContext.WorkshopPartRecoveryRequisitions
            .AsNoTracking()
            .Include(r => r.RecoveryEntries)
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == requisitionId, ct);

        if (req is null)
            return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("Requisición de artículo para recuperación no encontrada.");

        return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Success(MapToRecoveryRequisitionDto(req));
    }

    public async Task<Result<WorkshopPartRecoveryRequisitionLegacyDto>> CreateRecoveryRequisitionLegacyAsync(
        CreateWorkshopPartRecoveryRequisitionRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0) return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("Empresa requerida.");
        if (request.WarehouseId <= 0) return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("El almacén es obligatorio.");
        if (request.ArticleId <= 0) return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("El artículo es obligatorio.");
        if (request.SuppliedQuantity <= 0) return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("La cantidad surtida debe ser mayor a cero.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var req = new WorkshopPartRecoveryRequisition
        {
            CompanyId = request.CompanyId,
            WorkOrderFolio = request.WorkOrderFolio.Trim(),
            MaintenanceOrderId = request.MaintenanceOrderId,
            WarehouseId = request.WarehouseId,
            WarehouseName = request.WarehouseName.Trim(),
            ArticleId = request.ArticleId,
            ArticleName = request.ArticleName.Trim(),
            DestinationArea = request.DestinationArea?.Trim() ?? string.Empty,
            RequestDateUtc = DateTime.UtcNow,
            RequestedBy = request.RequestedBy?.Trim() ?? actor,
            Comments = request.Comments?.Trim() ?? string.Empty,
            SuppliedQuantity = request.SuppliedQuantity,
            UnitOfMeasure = string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PZA" : request.UnitOfMeasure.Trim(),
            Status = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.WorkshopPartRecoveryRequisitions.Add(req);
        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Success(MapToRecoveryRequisitionDto(req));
    }

    public async Task<Result<WorkshopPartRecoveryRequisitionLegacyDto>> AuthorizeRecoveryRequisitionLegacyAsync(
        int companyId,
        int requisitionId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("Empresa requerida.");
        var req = await _dbContext.WorkshopPartRecoveryRequisitions
            .Include(r => r.RecoveryEntries)
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == requisitionId, ct);

        if (req is null)
            return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("Requisición de recuperación no encontrada.");

        if (!string.IsNullOrWhiteSpace(req.AuthorizationUser))
            return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Failure("El detalle de requisición ya fue autorizado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        req.AuthorizationUser = actor;
        req.AuthorizationDateUtc = DateTime.UtcNow;
        req.Status = "AUTORIZADO";
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopPartRecoveryRequisitionLegacyDto>.Success(MapToRecoveryRequisitionDto(req));
    }

    public async Task<Result<WorkshopPartRecoveryEntryLegacyDto>> SaveRecoveryEntryLegacyAsync(
        SaveWorkshopPartRecoveryEntryRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0) return Result<WorkshopPartRecoveryEntryLegacyDto>.Failure("Empresa requerida.");
        if (request.RecoveredQuantity <= 0) return Result<WorkshopPartRecoveryEntryLegacyDto>.Failure("La cantidad a recuperar debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.DeliveredBy) || string.IsNullOrWhiteSpace(request.ReceivedBy))
            return Result<WorkshopPartRecoveryEntryLegacyDto>.Failure("Los usuarios que entregan y reciben son obligatorios.");

        var req = await _dbContext.WorkshopPartRecoveryRequisitions
            .Include(r => r.RecoveryEntries)
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.RecoveryRequisitionId, ct);

        if (req is null)
            return Result<WorkshopPartRecoveryEntryLegacyDto>.Failure("Requisición de recuperación no encontrada.");

        var alreadyRecovered = req.RecoveryEntries.Where(e => !e.IsDeleted).Sum(e => e.RecoveredQuantity);
        var remaining = req.SuppliedQuantity - alreadyRecovered;
        if (remaining <= 0 || request.RecoveredQuantity > remaining)
            return Result<WorkshopPartRecoveryEntryLegacyDto>.Failure($"La cantidad excede la diferencia pendiente por recuperar ({Math.Max(0, remaining):N2}).");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entry = new WorkshopPartRecoveryEntry
        {
            CompanyId = request.CompanyId,
            RecoveryRequisitionId = req.Id,
            MaintenanceOrderId = request.MaintenanceOrderId > 0 ? request.MaintenanceOrderId : req.MaintenanceOrderId,
            WarehouseId = request.WarehouseId > 0 ? request.WarehouseId : req.WarehouseId,
            ArticleId = request.ArticleId > 0 ? request.ArticleId : req.ArticleId,
            DeliveredBy = request.DeliveredBy.Trim(),
            ReceivedBy = request.ReceivedBy.Trim(),
            RecoveredQuantity = request.RecoveredQuantity,
            Status = "RECUPERADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.WorkshopPartRecoveryEntries.Add(entry);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopPartRecoveryEntryLegacyDto>.Success(new WorkshopPartRecoveryEntryLegacyDto(
            entry.Id, entry.RecoveryRequisitionId, entry.MaintenanceOrderId, entry.WarehouseId, entry.ArticleId,
            entry.DeliveredBy, entry.ReceivedBy, entry.RecoveredQuantity, entry.Status));
    }

    public async Task<Result<string>> DeleteRecoveryEntryLegacyAsync(
        int companyId,
        int entryId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var entry = await _dbContext.WorkshopPartRecoveryEntries
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == entryId, ct);

        if (entry is null)
            return Result<string>.Failure("Registro de recuperación no encontrado.");

        entry.IsDeleted = true;
        entry.DeletedAtUtc = DateTime.UtcNow;
        entry.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entry.Status = "CANCELADO";

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {entry.Id} fue Cancelado!.");
    }

    private static WorkshopPartRecoveryRequisitionLegacyDto MapToRecoveryRequisitionDto(WorkshopPartRecoveryRequisition r)
    {
        var active = r.RecoveryEntries.Where(e => !e.IsDeleted)
            .OrderBy(e => e.Id)
            .Select(e => new WorkshopPartRecoveryEntryLegacyDto(
                e.Id, e.RecoveryRequisitionId, e.MaintenanceOrderId, e.WarehouseId, e.ArticleId,
                e.DeliveredBy, e.ReceivedBy, e.RecoveredQuantity, e.Status))
            .ToList();

        var recoveredTotal = active.Sum(a => a.RecoveredQuantity);
        var difference = Math.Max(0m, r.SuppliedQuantity - recoveredTotal);

        return new WorkshopPartRecoveryRequisitionLegacyDto(
            r.Id, r.CompanyId, r.WorkOrderFolio, r.MaintenanceOrderId, r.WarehouseId, r.WarehouseName,
            r.ArticleId, r.ArticleName, r.DestinationArea, r.RequestDateUtc, r.RequestedBy, r.Comments,
            r.SuppliedQuantity, recoveredTotal, difference, r.UnitOfMeasure, r.Status,
            r.AuthorizationUser, r.AuthorizationDateUtc, active);
    }
}
