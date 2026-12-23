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
    public async Task<Result<AccessoryTransferLogDto>> TransferAccessoryAsync(long companyId, TransferAccessoryRequest request, string user, CancellationToken ct = default)
    {
        var val = await _transferValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AccessoryTransferLogDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var assignment = await _dbContext.VehicleAccessoryAssignments
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.AssignmentId && !a.IsDeleted, ct);

        if (assignment == null)
            return Result<AccessoryTransferLogDto>.Failure("Asignación de accesorio no encontrada.");

        var transferFolio = $"TRF-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";
        var prevOrigin = !string.IsNullOrEmpty(assignment.VehicleEcoNumber) ? assignment.VehicleEcoNumber : assignment.CustodianEmployeeName;
        var prevCustodian = assignment.CustodianEmployeeName ?? assignment.OperatorName;

        var transfer = new AccessoryTransferLog
        {
            CompanyId = companyId,
            Folio = transferFolio,
            AssignmentId = assignment.Id,
            AccessoryId = assignment.AccessoryId,
            AccessoryCode = assignment.AccessoryCode,
            TransferType = request.NewTargetType == assignment.TargetType ? AccessoryTransferType.InterUnitTransfer : AccessoryTransferType.CustodianChange,
            OriginTargetType = assignment.TargetType,
            OriginIdentifier = prevOrigin,
            DestinationTargetType = request.NewTargetType,
            DestinationIdentifier = !string.IsNullOrEmpty(request.NewVehicleEcoNumber) ? request.NewVehicleEcoNumber : (request.NewCustodianEmployeeName ?? "REASIGNADO"),
            PreviousCustodianName = prevCustodian,
            NewCustodianName = request.NewCustodianEmployeeName ?? prevCustodian,
            Reason = request.Reason.Trim(),
            AuthorizedBy = request.AuthorizedBy.Trim(),
            TransferDateUtc = DateTime.UtcNow,
            Status = "Completed",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        assignment.TargetType = request.NewTargetType;
        assignment.VehicleUnitId = request.NewVehicleUnitId;
        assignment.VehicleEcoNumber = request.NewVehicleEcoNumber ?? string.Empty;
        if (request.NewCustodianEmployeeId.HasValue)
        {
            assignment.CustodianEmployeeId = request.NewCustodianEmployeeId.Value;
            assignment.CustodianEmployeeName = request.NewCustodianEmployeeName ?? string.Empty;
        }
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = user;

        _dbContext.AccessoryTransferLogs.Add(transfer);

        var audit = new AccessoryAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(VehicleAccessoryAssignment),
            EntityId = assignment.Id,
            Action = "TRANSFER_ACCESSORY",
            Details = $"Traspaso de accesorio {assignment.AccessoryCode} de {prevOrigin} hacia {transfer.DestinationIdentifier}",
            AuditHash = Guid.NewGuid().ToString("N"),
            TimestampUtc = DateTime.UtcNow,
            PerformedBy = user
        };
        _dbContext.AccessoryAuditLogs.Add(audit);

        await _dbContext.SaveChangesAsync(ct);

        var dto = new AccessoryTransferLogDto(
            transfer.Id,
            transfer.CompanyId,
            transfer.Folio,
            transfer.AssignmentId,
            transfer.AccessoryId,
            transfer.AccessoryCode,
            transfer.TransferType,
            transfer.OriginTargetType,
            transfer.OriginIdentifier,
            transfer.DestinationTargetType,
            transfer.DestinationIdentifier,
            transfer.PreviousCustodianName,
            transfer.NewCustodianName,
            transfer.Reason,
            transfer.AuthorizedBy,
            transfer.TransferDateUtc,
            transfer.Status
        );

        return Result<AccessoryTransferLogDto>.Success(dto);
    }

    public async Task<Result<AccessoryTransferLogDto>> ReturnAccessoryToWarehouseAsync(long companyId, ReturnAccessoryRequest request, string user, CancellationToken ct = default)
    {
        var val = await _returnValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AccessoryTransferLogDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var assignment = await _dbContext.VehicleAccessoryAssignments
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.AssignmentId && !a.IsDeleted, ct);

        if (assignment == null)
            return Result<AccessoryTransferLogDto>.Failure("Asignación de accesorio no encontrada.");

        var transferFolio = $"RET-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpperInvariant()}";
        var prevOrigin = !string.IsNullOrEmpty(assignment.VehicleEcoNumber) ? assignment.VehicleEcoNumber : assignment.CustodianEmployeeName;

        var transfer = new AccessoryTransferLog
        {
            CompanyId = companyId,
            Folio = transferFolio,
            AssignmentId = assignment.Id,
            AccessoryId = assignment.AccessoryId,
            AccessoryCode = assignment.AccessoryCode,
            TransferType = AccessoryTransferType.ReturnToWarehouse,
            OriginTargetType = assignment.TargetType,
            OriginIdentifier = prevOrigin,
            DestinationTargetType = AccessoryAssignmentTargetType.EmployeeCustodian,
            DestinationIdentifier = "ALMACEN_CENTRAL",
            PreviousCustodianName = assignment.CustodianEmployeeName ?? assignment.OperatorName ?? assignment.VehicleEcoNumber,
            NewCustodianName = request.ReceivedByWarehouseEmployee,
            Reason = request.Reason.Trim(),
            AuthorizedBy = user,
            TransferDateUtc = DateTime.UtcNow,
            Status = "Completed",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        assignment.Status = AccessoryAssignmentStatus.ReturnedToWarehouse;
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = user;

        _dbContext.AccessoryTransferLogs.Add(transfer);

        var audit = new AccessoryAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(VehicleAccessoryAssignment),
            EntityId = assignment.Id,
            Action = "RETURN_ACCESSORY_WAREHOUSE",
            Details = $"Devolución de accesorio {assignment.AccessoryCode} de {prevOrigin} a almacén",
            AuditHash = Guid.NewGuid().ToString("N"),
            TimestampUtc = DateTime.UtcNow,
            PerformedBy = user
        };
        _dbContext.AccessoryAuditLogs.Add(audit);

        await _dbContext.SaveChangesAsync(ct);

        var dto = new AccessoryTransferLogDto(
            transfer.Id,
            transfer.CompanyId,
            transfer.Folio,
            transfer.AssignmentId,
            transfer.AccessoryId,
            transfer.AccessoryCode,
            transfer.TransferType,
            transfer.OriginTargetType,
            transfer.OriginIdentifier,
            transfer.DestinationTargetType,
            transfer.DestinationIdentifier,
            transfer.PreviousCustodianName,
            transfer.NewCustodianName,
            transfer.Reason,
            transfer.AuthorizedBy,
            transfer.TransferDateUtc,
            transfer.Status
        );

        return Result<AccessoryTransferLogDto>.Success(dto);
    }

    public async Task<PagedResult<AccessoryTransferLogDto>> GetTransferHistoryPagedAsync(
        long companyId,
        long? assignmentId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _dbContext.AccessoryTransferLogs
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (assignmentId.HasValue)
        {
            query = query.Where(t => t.AssignmentId == assignmentId.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(t => t.TransferDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new AccessoryTransferLogDto(
                t.Id,
                t.CompanyId,
                t.Folio,
                t.AssignmentId,
                t.AccessoryId,
                t.AccessoryCode,
                t.TransferType,
                t.OriginTargetType,
                t.OriginIdentifier,
                t.DestinationTargetType,
                t.DestinationIdentifier,
                t.PreviousCustodianName,
                t.NewCustodianName,
                t.Reason,
                t.AuthorizedBy,
                t.TransferDateUtc,
                t.Status
            ))
            .ToListAsync(ct);

        return PagedResult<AccessoryTransferLogDto>.Create(items, total, page, pageSize);
    }
}
