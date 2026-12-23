using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetWarrantiesAndDealersService
{
    public async Task<Result<IReadOnlyList<RecoveredWorkshopPartDto>>> GetRecoveredPartsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default)
    {
        await EnsureSeededDataAsync(companyId, cancellationToken);

        var query = _dbContext.RecoveredWorkshopParts
            .Where(r => r.CompanyId == companyId)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(r =>
                r.RecoveryFolio.ToLower().Contains(f) ||
                r.PartNumber.ToLower().Contains(f) ||
                r.PartDescription.ToLower().Contains(f) ||
                r.SourceUnitNumber.ToLower().Contains(f) ||
                r.PhysicalCondition.ToLower().Contains(f));
        }

        var list = await query
            .OrderByDescending(r => r.Id)
            .Select(r => new RecoveredWorkshopPartDto(
                r.Id,
                r.CompanyId,
                r.RecoveryFolio,
                r.SourceServiceOrderId,
                r.SourceUnitNumber,
                r.PartNumber,
                r.PartDescription,
                r.BrandManufacturer,
                r.ComponentCategory,
                r.PhysicalCondition,
                r.RecoveryDateUtc,
                r.InspectionDateUtc,
                r.QualityInspectorNotes,
                r.RecoveryCostMxn,
                r.EstimatedRefurbishedValueMxn,
                r.Status,
                r.WarehouseBinLocation
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<RecoveredWorkshopPartDto>>.Success(list);
    }

    public async Task<Result<RecoveredWorkshopPartDto>> CreateRecoveredPartAsync(CreateRecoveredPartRequest request, CancellationToken cancellationToken = default)
    {
        var part = new RecoveredWorkshopPart
        {
            CompanyId = request.CompanyId,
            RecoveryFolio = request.RecoveryFolio.Trim().ToUpper(),
            SourceServiceOrderId = request.SourceServiceOrderId,
            SourceUnitNumber = request.SourceUnitNumber.Trim().ToUpper(),
            PartNumber = request.PartNumber.Trim().ToUpper(),
            PartDescription = request.PartDescription.Trim(),
            BrandManufacturer = request.BrandManufacturer.Trim(),
            ComponentCategory = request.ComponentCategory.Trim().ToUpper(),
            PhysicalCondition = request.PhysicalCondition,
            RecoveryDateUtc = DateTime.UtcNow,
            RecoveryCostMxn = request.RecoveryCostMxn,
            EstimatedRefurbishedValueMxn = request.EstimatedRefurbishedValueMxn,
            Status = "IN_WORKSHOP",
            WarehouseBinLocation = request.WarehouseBinLocation,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "WORKSHOP_MECHANIC"
        };

        _dbContext.RecoveredWorkshopParts.Add(part);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new RecoveredWorkshopPartDto(
            part.Id,
            part.CompanyId,
            part.RecoveryFolio,
            part.SourceServiceOrderId,
            part.SourceUnitNumber,
            part.PartNumber,
            part.PartDescription,
            part.BrandManufacturer,
            part.ComponentCategory,
            part.PhysicalCondition,
            part.RecoveryDateUtc,
            part.InspectionDateUtc,
            part.QualityInspectorNotes,
            part.RecoveryCostMxn,
            part.EstimatedRefurbishedValueMxn,
            part.Status,
            part.WarehouseBinLocation
        );

        return Result<RecoveredWorkshopPartDto>.Success(dto);
    }

    public async Task<Result<RecoveredWorkshopPartDto>> InspectRecoveredPartAsync(InspectRecoveredPartRequest request, CancellationToken cancellationToken = default)
    {
        var part = await _dbContext.RecoveredWorkshopParts
            .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == request.CompanyId, cancellationToken);

        if (part == null)
            return Result<RecoveredWorkshopPartDto>.Failure("La refacción recuperada no existe.", "PART_NOT_FOUND");

        part.PhysicalCondition = request.PhysicalCondition;
        part.InspectionDateUtc = DateTime.UtcNow;
        part.QualityInspectorNotes = request.QualityInspectorNotes;
        part.EstimatedRefurbishedValueMxn = request.FinalRefurbishedValueMxn;
        if (!string.IsNullOrWhiteSpace(request.WarehouseBinLocation))
            part.WarehouseBinLocation = request.WarehouseBinLocation;

        part.Status = request.PhysicalCondition switch
        {
            "REFURBISHED_IN_STOCK" => "REPAIRED_READY",
            "SCRAP" => "DISCARDED_SCRAP",
            "RETURNED_TO_OEM_CORE" => "CORE_RETURNED",
            _ => "IN_WORKSHOP"
        };

        part.UpdatedAtUtc = DateTime.UtcNow;
        part.UpdatedBy = "QUALITY_INSPECTOR";

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new RecoveredWorkshopPartDto(
            part.Id,
            part.CompanyId,
            part.RecoveryFolio,
            part.SourceServiceOrderId,
            part.SourceUnitNumber,
            part.PartNumber,
            part.PartDescription,
            part.BrandManufacturer,
            part.ComponentCategory,
            part.PhysicalCondition,
            part.RecoveryDateUtc,
            part.InspectionDateUtc,
            part.QualityInspectorNotes,
            part.RecoveryCostMxn,
            part.EstimatedRefurbishedValueMxn,
            part.Status,
            part.WarehouseBinLocation
        );

        return Result<RecoveredWorkshopPartDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<VehicleVinWarrantyAssignmentDto>>> GetVinAssignmentsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default)
    {
        await EnsureSeededDataAsync(companyId, cancellationToken);

        var query = _dbContext.VehicleVinWarrantyAssignments
            .Where(v => v.CompanyId == companyId)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(v =>
                v.VehicleVin.ToLower().Contains(f) ||
                v.UnitNumber.ToLower().Contains(f) ||
                v.BrandModel.ToLower().Contains(f));
        }

        var list = await query
            .OrderBy(v => v.UnitNumber)
            .Select(v => new VehicleVinWarrantyAssignmentDto(
                v.Id,
                v.CompanyId,
                v.VehicleVin,
                v.UnitNumber,
                v.UnitType,
                v.BrandModel,
                v.DeliveryDateUtc,
                v.WarrantyStartDateUtc,
                v.WarrantyEndDateUtc,
                v.InitialWarrantyKm,
                v.ExtendedWarrantyCovered,
                v.ActiveClaimsCount,
                v.TotalRecoveredAmountMxn,
                v.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<VehicleVinWarrantyAssignmentDto>>.Success(list);
    }

    public async Task<Result<VehicleVinWarrantyAssignmentDto>> CreateVinAssignmentAsync(CreateVinAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.VehicleVinWarrantyAssignments
            .FirstOrDefaultAsync(v => v.VehicleVin == request.VehicleVin.Trim().ToUpper() && v.CompanyId == request.CompanyId, cancellationToken);

        if (existing != null)
            return Result<VehicleVinWarrantyAssignmentDto>.Failure("El VIN vehicular ya se encuentra registrado con póliza de garantía.", "VIN_ALREADY_EXISTS");

        var assignment = new VehicleVinWarrantyAssignment
        {
            CompanyId = request.CompanyId,
            VehicleVin = request.VehicleVin.Trim().ToUpper(),
            UnitNumber = request.UnitNumber.Trim().ToUpper(),
            UnitType = request.UnitType.Trim().ToUpper(),
            BrandModel = request.BrandModel.Trim(),
            DeliveryDateUtc = request.DeliveryDateUtc,
            WarrantyStartDateUtc = request.WarrantyStartDateUtc,
            WarrantyEndDateUtc = request.WarrantyEndDateUtc,
            InitialWarrantyKm = request.InitialWarrantyKm,
            ExtendedWarrantyCovered = request.ExtendedWarrantyCovered,
            ActiveClaimsCount = 0,
            TotalRecoveredAmountMxn = 0m,
            Status = "IN_WARRANTY",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "FLEET_MANAGER"
        };

        _dbContext.VehicleVinWarrantyAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new VehicleVinWarrantyAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.VehicleVin,
            assignment.UnitNumber,
            assignment.UnitType,
            assignment.BrandModel,
            assignment.DeliveryDateUtc,
            assignment.WarrantyStartDateUtc,
            assignment.WarrantyEndDateUtc,
            assignment.InitialWarrantyKm,
            assignment.ExtendedWarrantyCovered,
            assignment.ActiveClaimsCount,
            assignment.TotalRecoveredAmountMxn,
            assignment.Status
        );

        return Result<VehicleVinWarrantyAssignmentDto>.Success(dto);
    }
}
