using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.WorkshopAndWarehouse.DTOs;
using Vortex.Application.Features.WorkshopAndWarehouse.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopAndWarehouseService : IWorkshopAndWarehouseService
{
    public async Task<Result<WorkOrderPartRequisitionDto>> RequestPartForWorkOrderAsync(CreatePartRequisitionPayload payload, int companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _partRequisitionValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<WorkOrderPartRequisitionDto>.Failure(errors);
        }

        var order = await _dbContext.WorkshopWorkOrders
            .FirstOrDefaultAsync(o => o.Id == payload.WorkOrderId && o.CompanyId == companyId, cancellationToken);

        if (order == null)
            return Result<WorkOrderPartRequisitionDto>.Failure($"La orden de mantenimiento con ID {payload.WorkOrderId} no existe.");

        var policy = _policyProvider.GetPolicy<IWorkshopAndWarehousePolicy>(companyId);

        var requisition = new WorkOrderPartRequisition
        {
            CompanyId = companyId,
            WorkOrderId = payload.WorkOrderId,
            ProductPartId = payload.ProductPartId,
            ProductCode = payload.ProductCode.Trim().ToUpperInvariant(),
            PartDescription = payload.PartDescription.Trim(),
            QuantityRequested = payload.QuantityRequested,
            QuantityDispatched = 0m,
            UnitCost = payload.UnitCost,
            TotalCost = 0m,
            Status = "Pendiente",
            WarehouseLocationCode = string.IsNullOrWhiteSpace(payload.WarehouseLocationCode) ? "BOD-CENTRAL" : payload.WarehouseLocationCode.Trim(),
            RequisitionDateUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "AlmacenUser"
        };

        _dbContext.WorkOrderPartRequisitions.Add(requisition);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WorkOrderPartRequisitionDto>.Success(MapRequisitionToDto(requisition));
    }

    public async Task<Result<WorkOrderPartRequisitionDto>> DispatchPartRequisitionAsync(int requisitionId, decimal quantityToDispatch, string dispatchedBy, int companyId, CancellationToken cancellationToken = default)
    {
        if (quantityToDispatch <= 0)
            return Result<WorkOrderPartRequisitionDto>.Failure("La cantidad a despachar debe ser mayor a cero.");

        var req = await _dbContext.WorkOrderPartRequisitions
            .FirstOrDefaultAsync(r => r.Id == requisitionId && r.CompanyId == companyId, cancellationToken);

        if (req == null)
            return Result<WorkOrderPartRequisitionDto>.Failure($"No se encontró la requisición con ID {requisitionId}.");

        var policy = _policyProvider.GetPolicy<IWorkshopAndWarehousePolicy>(companyId);

        var partProduct = await _dbContext.CatalogPartProductItems
            .FirstOrDefaultAsync(p => p.PartCode == req.ProductCode && p.CompanyId == companyId, cancellationToken);

        if (partProduct != null)
        {
            if (policy.EnforceStockVerificationBeforeDispatch(companyId) && partProduct.CurrentStock < quantityToDispatch)
            {
                return Result<WorkOrderPartRequisitionDto>.Failure($"Existencias insuficientes para {req.ProductCode}. Stock actual: {partProduct.CurrentStock}, solicitado: {quantityToDispatch}.");
            }

            partProduct.CurrentStock -= quantityToDispatch;
        }

        req.QuantityDispatched += quantityToDispatch;
        req.TotalCost = req.QuantityDispatched * req.UnitCost;
        req.Status = "Surtida";
        req.DispatchedBy = string.IsNullOrWhiteSpace(dispatchedBy) ? "JefeAlmacen" : dispatchedBy.Trim();
        req.UpdatedAtUtc = DateTime.UtcNow;

        var order = await _dbContext.WorkshopWorkOrders
            .FirstOrDefaultAsync(o => o.Id == req.WorkOrderId && o.CompanyId == companyId, cancellationToken);

        if (order != null)
        {
            var totalParts = await _dbContext.WorkOrderPartRequisitions
                .Where(r => r.WorkOrderId == req.WorkOrderId && r.CompanyId == companyId && r.Status == "Surtida")
                .SumAsync(r => r.TotalCost, cancellationToken) + (req.QuantityDispatched * req.UnitCost - (req.TotalCost - req.QuantityDispatched * req.UnitCost));

            order.TotalPartsCost = totalParts;
            order.TotalCost = order.TotalLaborCost + order.TotalPartsCost;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WorkOrderPartRequisitionDto>.Success(MapRequisitionToDto(req));
    }

    public async Task<Result<IReadOnlyList<WorkOrderPartRequisitionDto>>> GetPartRequisitionsByWorkOrderAsync(int workOrderId, int companyId, CancellationToken cancellationToken = default)
    {
        var requisitions = await _dbContext.WorkOrderPartRequisitions
            .Where(r => r.WorkOrderId == workOrderId && r.CompanyId == companyId)
            .OrderBy(r => r.RequisitionDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WorkOrderPartRequisitionDto>>.Success(requisitions.Select(MapRequisitionToDto).ToList());
    }

    public async Task<Result<MechanicLaborActionDto>> CreateMechanicActionAsync(CreateMechanicLaborActionPayload payload, int companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _laborActionValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<MechanicLaborActionDto>.Failure(errors);
        }

        var order = await _dbContext.WorkshopWorkOrders
            .FirstOrDefaultAsync(o => o.Id == payload.WorkOrderId && o.CompanyId == companyId, cancellationToken);

        if (order == null)
            return Result<MechanicLaborActionDto>.Failure($"La orden de mantenimiento con ID {payload.WorkOrderId} no existe.");

        var policy = _policyProvider.GetPolicy<IWorkshopAndWarehousePolicy>(companyId);
        var rate = payload.HourlyRate.HasValue && payload.HourlyRate > 0
            ? payload.HourlyRate.Value
            : policy.GetStandardMechanicHourlyRate(companyId);

        var totalAmount = payload.HoursSpent * rate;

        var action = new MechanicLaborAction
        {
            CompanyId = companyId,
            WorkOrderId = payload.WorkOrderId,
            MechanicEmployeeId = payload.MechanicEmployeeId,
            MechanicName = payload.MechanicName.Trim(),
            ActionDescription = payload.ActionDescription.Trim(),
            Category = payload.Category,
            HoursSpent = payload.HoursSpent,
            HourlyRate = rate,
            TotalLaborAmount = totalAmount,
            ActionDateUtc = DateTime.UtcNow,
            IsApprovedBySupervisor = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = payload.MechanicName
        };

        _dbContext.MechanicLaborActions.Add(action);

        order.TotalLaborCost += totalAmount;
        order.TotalCost = order.TotalLaborCost + order.TotalPartsCost;
        if (order.Status == "Abierta")
            order.Status = "EnProceso";

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MechanicLaborActionDto>.Success(MapActionToDto(action));
    }

    public async Task<Result<IReadOnlyList<MechanicLaborActionDto>>> GetMechanicActionsByWorkOrderAsync(int workOrderId, int companyId, CancellationToken cancellationToken = default)
    {
        var actions = await _dbContext.MechanicLaborActions
            .Where(a => a.WorkOrderId == workOrderId && a.CompanyId == companyId)
            .OrderBy(a => a.ActionDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MechanicLaborActionDto>>.Success(actions.Select(MapActionToDto).ToList());
    }

    public async Task<Result<WarehouseStorageLocationDto>> CreateWarehouseLocationAsync(CreateWarehouseStorageLocationPayload payload, int companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _locationValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<WarehouseStorageLocationDto>.Failure(errors);
        }

        var loc = new WarehouseStorageLocation
        {
            CompanyId = companyId,
            WarehouseCode = payload.WarehouseCode.Trim().ToUpperInvariant(),
            WarehouseName = payload.WarehouseName.Trim(),
            Aisle = payload.Aisle.Trim().ToUpperInvariant(),
            Rack = payload.Rack.Trim().ToUpperInvariant(),
            Shelf = payload.Shelf.Trim().ToUpperInvariant(),
            Bin = payload.Bin.Trim().ToUpperInvariant(),
            CapacityVolumeM3 = payload.CapacityVolumeM3,
            IsHazardousMaterialStorage = payload.IsHazardousMaterialStorage,
            IsActive = true,
            ResponsiblePerson = string.IsNullOrWhiteSpace(payload.ResponsiblePerson) ? "JefeAlmacen" : payload.ResponsiblePerson.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "AdminAlmacen"
        };

        _dbContext.WarehouseStorageLocations.Add(loc);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WarehouseStorageLocationDto>.Success(MapLocationToDto(loc));
    }

    public async Task<Result<IReadOnlyList<WarehouseStorageLocationDto>>> GetWarehouseLocationsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var locations = await _dbContext.WarehouseStorageLocations
            .Where(l => l.CompanyId == companyId)
            .OrderBy(l => l.WarehouseCode)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WarehouseStorageLocationDto>>.Success(locations.Select(MapLocationToDto).ToList());
    }

    public async Task<Result<CatalogPartProductItemDto>> CreatePartProductAsync(CreateCatalogPartProductPayload payload, int companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _partProductValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<CatalogPartProductItemDto>.Failure(errors);
        }

        var part = new CatalogPartProductItem
        {
            CompanyId = companyId,
            PartCode = payload.PartCode.Trim().ToUpperInvariant(),
            PartName = payload.PartName.Trim(),
            BrandName = string.IsNullOrWhiteSpace(payload.BrandName) ? "Generico" : payload.BrandName.Trim(),
            SatProductServiceCode = payload.SatProductServiceCode.Trim(),
            SatUnitCode = payload.SatUnitCode.Trim(),
            BarcodeSku = string.IsNullOrWhiteSpace(payload.BarcodeSku) ? payload.PartCode.Trim().ToUpperInvariant() : payload.BarcodeSku.Trim(),
            CurrentStock = payload.CurrentStock,
            MinimumStock = payload.MinimumStock,
            ReorderPoint = payload.ReorderPoint,
            UnitCost = payload.UnitCost,
            SalePrice = payload.SalePrice,
            IsKit = payload.IsKit,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "CatalogoAdmin"
        };

        _dbContext.CatalogPartProductItems.Add(part);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CatalogPartProductItemDto>.Success(MapPartToDto(part));
    }

    public async Task<Result<IReadOnlyList<CatalogPartProductItemDto>>> GetCatalogPartsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var parts = await _dbContext.CatalogPartProductItems
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.PartCode)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CatalogPartProductItemDto>>.Success(parts.Select(MapPartToDto).ToList());
    }

    public async Task<Result<PreconfiguredMaintenanceKitDto>> CreateMaintenanceKitAsync(CreateMaintenanceKitPayload payload, int companyId, CancellationToken cancellationToken = default)
    {
        var validation = await _kitValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<PreconfiguredMaintenanceKitDto>.Failure(errors);
        }

        var kit = new PreconfiguredMaintenanceKit
        {
            CompanyId = companyId,
            KitCode = payload.KitCode.Trim().ToUpperInvariant(),
            KitName = payload.KitName.Trim(),
            MaintenanceServiceType = payload.MaintenanceServiceType,
            EstimatedLaborHours = payload.EstimatedLaborHours,
            StandardKitCost = payload.StandardKitCost,
            IncludedItemsSummary = payload.IncludedItemsSummary.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TallerSupervisor"
        };

        _dbContext.PreconfiguredMaintenanceKits.Add(kit);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PreconfiguredMaintenanceKitDto>.Success(MapKitToDto(kit));
    }

    public async Task<Result<IReadOnlyList<PreconfiguredMaintenanceKitDto>>> GetMaintenanceKitsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var kits = await _dbContext.PreconfiguredMaintenanceKits
            .Where(k => k.CompanyId == companyId)
            .OrderBy(k => k.KitCode)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PreconfiguredMaintenanceKitDto>>.Success(kits.Select(MapKitToDto).ToList());
    }

    private static WorkOrderPartRequisitionDto MapRequisitionToDto(WorkOrderPartRequisition r) =>
        new(r.Id, r.CompanyId, r.WorkOrderId, r.ProductPartId, r.ProductCode, r.PartDescription, r.QuantityRequested,
            r.QuantityDispatched, r.UnitCost, r.TotalCost, r.Status, r.WarehouseLocationCode, r.BatchNumber,
            r.RequisitionDateUtc, r.DispatchedBy);

    private static MechanicLaborActionDto MapActionToDto(MechanicLaborAction a) =>
        new(a.Id, a.CompanyId, a.WorkOrderId, a.MechanicEmployeeId, a.MechanicName, a.ActionDescription, a.Category,
            a.HoursSpent, a.HourlyRate, a.TotalLaborAmount, a.ActionDateUtc, a.IsApprovedBySupervisor);

    private static WarehouseStorageLocationDto MapLocationToDto(WarehouseStorageLocation l) =>
        new(l.Id, l.CompanyId, l.WarehouseCode, l.WarehouseName, l.Aisle, l.Rack, l.Shelf, l.Bin,
            l.CapacityVolumeM3, l.IsHazardousMaterialStorage, l.IsActive, l.ResponsiblePerson);

    private static CatalogPartProductItemDto MapPartToDto(CatalogPartProductItem p) =>
        new(p.Id, p.CompanyId, p.PartCode, p.PartName, p.BrandName, p.SatProductServiceCode, p.SatUnitCode,
            p.BarcodeSku, p.CurrentStock, p.MinimumStock, p.ReorderPoint, p.UnitCost, p.SalePrice, p.IsKit, p.IsActive);

    private static PreconfiguredMaintenanceKitDto MapKitToDto(PreconfiguredMaintenanceKit k) =>
        new(k.Id, k.CompanyId, k.KitCode, k.KitName, k.MaintenanceServiceType, k.EstimatedLaborHours,
            k.StandardKitCost, k.IncludedItemsSummary, k.IsActive);
}
