using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetAccessoryAndEquipmentService : IFleetAccessoryAndEquipmentService
{
    public async Task<PagedResult<VehicleAccessoryAssignmentDto>> GetAssignmentsPagedAsync(
        long companyId,
        long? unitId,
        AccessoryAssignmentTargetType? targetType,
        AccessoryAssignmentStatus? status,
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _dbContext.VehicleAccessoryAssignments
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (unitId.HasValue)
        {
            query = query.Where(a => a.VehicleUnitId == unitId.Value);
        }

        if (targetType.HasValue)
        {
            query = query.Where(a => a.TargetType == targetType.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(a => a.Folio.ToLower().Contains(s) || 
                                     a.AccessoryCode.ToLower().Contains(s) || 
                                     a.AccessoryName.ToLower().Contains(s) || 
                                     a.VehicleEcoNumber.ToLower().Contains(s) ||
                                     a.SerialNumber.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(a => a.MountingDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new VehicleAccessoryAssignmentDto(
                a.Id,
                a.CompanyId,
                a.Folio,
                a.AccessoryId,
                a.AccessoryCode,
                a.AccessoryName,
                a.TargetType,
                a.VehicleUnitId,
                a.VehicleEcoNumber,
                a.OperatorId,
                a.OperatorName,
                a.CustodianEmployeeId,
                a.CustodianEmployeeName,
                a.SerialNumber,
                a.BrandModel,
                a.MountingDateUtc,
                a.InstalledKilometers,
                a.PhysicalCondition,
                a.AssignedQuantity,
                a.AcquisitionCostMxn,
                a.WarrantyExpirationUtc,
                a.Status,
                a.Notes
            ))
            .ToListAsync(ct);

        return PagedResult<VehicleAccessoryAssignmentDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<VehicleAccessoryAssignmentDto>> AssignAccessoryAsync(long companyId, AssignAccessoryRequest request, string user, CancellationToken ct = default)
    {
        var val = await _assignValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VehicleAccessoryAssignmentDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var accessory = await _dbContext.FleetAccessories
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.AccessoryId && !a.IsDeleted, ct);

        if (accessory == null)
            return Result<VehicleAccessoryAssignmentDto>.Failure("El accesorio especificado no existe o no pertenece a la empresa.");

        var folio = $"ASG-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";
        var policy = _tenantPolicyProvider.GetPolicy<IFleetAccessoryAndEquipmentPolicy>((int)companyId);

        var assignment = new VehicleAccessoryAssignment
        {
            CompanyId = companyId,
            Folio = folio,
            AccessoryId = accessory.Id,
            AccessoryCode = accessory.Code,
            AccessoryName = accessory.Name,
            TargetType = request.TargetType,
            VehicleUnitId = request.VehicleUnitId,
            VehicleEcoNumber = request.VehicleEcoNumber ?? string.Empty,
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName ?? string.Empty,
            CustodianEmployeeId = request.CustodianEmployeeId,
            CustodianEmployeeName = request.CustodianEmployeeName ?? string.Empty,
            SerialNumber = request.SerialNumber?.Trim() ?? string.Empty,
            BrandModel = request.BrandModel?.Trim() ?? string.Empty,
            MountingDateUtc = DateTime.UtcNow,
            InstalledKilometers = request.InstalledKilometers,
            PhysicalCondition = request.PhysicalCondition,
            AssignedQuantity = request.AssignedQuantity,
            AcquisitionCostMxn = request.AcquisitionCostMxn > 0 ? request.AcquisitionCostMxn : accessory.EstimatedValueMxn,
            WarrantyExpirationUtc = request.WarrantyExpirationUtc,
            Status = AccessoryAssignmentStatus.Active,
            Notes = request.Notes ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.VehicleAccessoryAssignments.Add(assignment);

        var transferFolio = $"TRF-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";
        var transfer = new AccessoryTransferLog
        {
            CompanyId = companyId,
            Folio = transferFolio,
            AssignmentId = assignment.Id,
            AccessoryId = accessory.Id,
            AccessoryCode = accessory.Code,
            TransferType = AccessoryTransferType.InitialMounting,
            OriginTargetType = AccessoryAssignmentTargetType.EmployeeCustodian,
            OriginIdentifier = "ALMACEN_CENTRAL",
            DestinationTargetType = request.TargetType,
            DestinationIdentifier = !string.IsNullOrEmpty(request.VehicleEcoNumber) ? request.VehicleEcoNumber : (request.CustodianEmployeeName ?? "OPERADOR"),
            PreviousCustodianName = "ALMACEN",
            NewCustodianName = request.CustodianEmployeeName ?? request.OperatorName ?? request.VehicleEcoNumber ?? "ASIGNADO",
            Reason = "Asignación y resguardo inicial de equipamiento",
            AuthorizedBy = user,
            TransferDateUtc = DateTime.UtcNow,
            Status = "Completed",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.AccessoryTransferLogs.Add(transfer);

        var integrityHash = policy.GenerateIntegrityHash(companyId, folio, accessory.Code, assignment.SerialNumber, user);

        var audit = new AccessoryAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(VehicleAccessoryAssignment),
            EntityId = assignment.Id,
            Action = "ASSIGN_ACCESSORY",
            Details = $"Asignación de accesorio {accessory.Code} a {request.TargetType} ({request.VehicleEcoNumber ?? request.CustodianEmployeeName})",
            AuditHash = integrityHash,
            TimestampUtc = DateTime.UtcNow,
            PerformedBy = user
        };
        _dbContext.AccessoryAuditLogs.Add(audit);

        await _dbContext.SaveChangesAsync(ct);

        var dto = new VehicleAccessoryAssignmentDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.Folio,
            assignment.AccessoryId,
            assignment.AccessoryCode,
            assignment.AccessoryName,
            assignment.TargetType,
            assignment.VehicleUnitId,
            assignment.VehicleEcoNumber,
            assignment.OperatorId,
            assignment.OperatorName,
            assignment.CustodianEmployeeId,
            assignment.CustodianEmployeeName,
            assignment.SerialNumber,
            assignment.BrandModel,
            assignment.MountingDateUtc,
            assignment.InstalledKilometers,
            assignment.PhysicalCondition,
            assignment.AssignedQuantity,
            assignment.AcquisitionCostMxn,
            assignment.WarrantyExpirationUtc,
            assignment.Status,
            assignment.Notes
        );

        return Result<VehicleAccessoryAssignmentDto>.Success(dto);
    }
}
