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
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetAccessoryAndEquipmentService : IFleetAccessoryAndEquipmentService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly IValidator<CreateFleetAccessoryRequest> _createValidator;
    private readonly IValidator<UpdateFleetAccessoryRequest> _updateValidator;
    private readonly IValidator<AssignAccessoryRequest> _assignValidator;
    private readonly IValidator<TransferAccessoryRequest> _transferValidator;
    private readonly IValidator<ReturnAccessoryRequest> _returnValidator;
    private readonly IValidator<RecordInspectionComplianceRequest> _inspectionValidator;

    public FleetAccessoryAndEquipmentService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        IValidator<CreateFleetAccessoryRequest> createValidator,
        IValidator<UpdateFleetAccessoryRequest> updateValidator,
        IValidator<AssignAccessoryRequest> assignValidator,
        IValidator<TransferAccessoryRequest> transferValidator,
        IValidator<ReturnAccessoryRequest> returnValidator,
        IValidator<RecordInspectionComplianceRequest> inspectionValidator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _createValidator = createValidator ?? throw new ArgumentNullException(nameof(createValidator));
        _updateValidator = updateValidator ?? throw new ArgumentNullException(nameof(updateValidator));
        _assignValidator = assignValidator ?? throw new ArgumentNullException(nameof(assignValidator));
        _transferValidator = transferValidator ?? throw new ArgumentNullException(nameof(transferValidator));
        _returnValidator = returnValidator ?? throw new ArgumentNullException(nameof(returnValidator));
        _inspectionValidator = inspectionValidator ?? throw new ArgumentNullException(nameof(inspectionValidator));
    }

    public async Task<AccessoryDashboardKpiDto> GetDashboardKpisAsync(long companyId, CancellationToken ct = default)
    {
        var totalCatalog = await _dbContext.FleetAccessories
            .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted, ct);

        var activeAssignments = await _dbContext.VehicleAccessoryAssignments
            .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == AccessoryAssignmentStatus.Active, ct);

        var inWarehouse = await _dbContext.VehicleAccessoryAssignments
            .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == AccessoryAssignmentStatus.ReturnedToWarehouse, ct);

        var damagedOrPending = await _dbContext.VehicleAccessoryAssignments
            .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && 
                (a.PhysicalCondition == AccessoryPhysicalCondition.Damaged || a.PhysicalCondition == AccessoryPhysicalCondition.PendingCalibration), ct);

        var nonCompliant = await _dbContext.AccessoryInspectionCompliances
            .CountAsync(c => c.CompanyId == companyId && !c.IsDeleted && c.Status == "NonCompliantDefect", ct);

        var totalValue = await _dbContext.VehicleAccessoryAssignments
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == AccessoryAssignmentStatus.Active)
            .SumAsync(a => (decimal?)a.AcquisitionCostMxn, ct) ?? 0m;

        return new AccessoryDashboardKpiDto(
            totalCatalog,
            activeAssignments,
            inWarehouse,
            damagedOrPending,
            nonCompliant,
            totalValue
        );
    }

    public async Task<PagedResult<FleetAccessorySummaryDto>> GetAccessoriesPagedAsync(
        long companyId,
        FleetAccessoryCategory? category,
        FleetAccessoryStatus? status,
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _dbContext.FleetAccessories
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (category.HasValue)
        {
            query = query.Where(a => a.Category == category.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(a => a.Code.ToLower().Contains(s) || a.Name.ToLower().Contains(s) || a.FamilyClassification.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(a => a.Code)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new FleetAccessorySummaryDto(
                a.Id,
                a.CompanyId,
                a.Code,
                a.Name,
                a.Category,
                a.FamilyClassification,
                a.SubClassification,
                a.IsLightOrElectrical,
                a.DefaultLocation,
                a.RequiredQuantityInspection,
                a.InspectionOrder,
                a.IsMandatoryNom068,
                a.IsMandatoryCtpat,
                a.EstimatedValueMxn,
                a.Observations,
                a.Status
            ))
            .ToListAsync(ct);

        return PagedResult<FleetAccessorySummaryDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<FleetAccessorySummaryDto>> GetAccessoryByIdAsync(long companyId, long id, CancellationToken ct = default)
    {
        var accessory = await _dbContext.FleetAccessories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, ct);

        if (accessory == null)
            return Result<FleetAccessorySummaryDto>.Failure("Accesorio no encontrado.");

        if (companyId > 0 && accessory.CompanyId != 0 && accessory.CompanyId != companyId)
            return Result<FleetAccessorySummaryDto>.Failure("Accesorio no encontrado o no pertenece a la empresa solicitante.");

        var dto = new FleetAccessorySummaryDto(
            accessory.Id,
            accessory.CompanyId,
            accessory.Code,
            accessory.Name,
            accessory.Category,
            accessory.FamilyClassification,
            accessory.SubClassification,
            accessory.IsLightOrElectrical,
            accessory.DefaultLocation,
            accessory.RequiredQuantityInspection,
            accessory.InspectionOrder,
            accessory.IsMandatoryNom068,
            accessory.IsMandatoryCtpat,
            accessory.EstimatedValueMxn,
            accessory.Observations,
            accessory.Status
        );

        return Result<FleetAccessorySummaryDto>.Success(dto);
    }

    public async Task<Result<FleetAccessorySummaryDto>> CreateAccessoryAsync(long companyId, CreateFleetAccessoryRequest request, string user, CancellationToken ct = default)
    {
        var val = await _createValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FleetAccessorySummaryDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        bool codeExists = await _dbContext.FleetAccessories
            .AnyAsync(a => a.CompanyId == companyId && a.Code == request.Code && !a.IsDeleted, ct);

        if (codeExists)
            return Result<FleetAccessorySummaryDto>.Failure($"Ya existe un accesorio con la clave '{request.Code}' en esta empresa.");

        var accessory = new FleetAccessoryMaster
        {
            CompanyId = companyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Category = request.Category,
            FamilyClassification = request.FamilyClassification ?? string.Empty,
            SubClassification = request.SubClassification ?? string.Empty,
            IsLightOrElectrical = request.IsLightOrElectrical,
            DefaultLocation = request.DefaultLocation ?? string.Empty,
            RequiredQuantityInspection = request.RequiredQuantityInspection,
            InspectionOrder = request.InspectionOrder,
            IsMandatoryNom068 = request.IsMandatoryNom068,
            IsMandatoryCtpat = request.IsMandatoryCtpat,
            EstimatedValueMxn = request.EstimatedValueMxn,
            Observations = request.Observations ?? string.Empty,
            Status = FleetAccessoryStatus.Active,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.FleetAccessories.Add(accessory);

        var audit = new AccessoryAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(FleetAccessoryMaster),
            EntityId = accessory.Id,
            Action = "CREATE_ACCESSORY",
            Details = $"Alta de accesorio {accessory.Code} - {accessory.Name} en categoría {accessory.Category}",
            AuditHash = Guid.NewGuid().ToString("N"),
            TimestampUtc = DateTime.UtcNow,
            PerformedBy = user
        };
        _dbContext.AccessoryAuditLogs.Add(audit);

        await _dbContext.SaveChangesAsync(ct);

        return await GetAccessoryByIdAsync(companyId, accessory.Id, ct);
    }

    public async Task<Result<FleetAccessorySummaryDto>> UpdateAccessoryAsync(long companyId, long id, UpdateFleetAccessoryRequest request, string user, CancellationToken ct = default)
    {
        var val = await _updateValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FleetAccessorySummaryDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var accessory = await _dbContext.FleetAccessories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, ct);

        if (accessory == null)
            return Result<FleetAccessorySummaryDto>.Failure("Accesorio no encontrado.");

        if (companyId > 0 && accessory.CompanyId != 0 && accessory.CompanyId != companyId)
            return Result<FleetAccessorySummaryDto>.Failure("Accesorio no encontrado o no pertenece a la empresa solicitante.");

        accessory.Name = request.Name.Trim();
        accessory.Category = request.Category;
        accessory.FamilyClassification = request.FamilyClassification ?? string.Empty;
        accessory.SubClassification = request.SubClassification ?? string.Empty;
        accessory.IsLightOrElectrical = request.IsLightOrElectrical;
        accessory.DefaultLocation = request.DefaultLocation ?? string.Empty;
        accessory.RequiredQuantityInspection = request.RequiredQuantityInspection;
        accessory.InspectionOrder = request.InspectionOrder;
        accessory.IsMandatoryNom068 = request.IsMandatoryNom068;
        accessory.IsMandatoryCtpat = request.IsMandatoryCtpat;
        accessory.EstimatedValueMxn = request.EstimatedValueMxn;
        accessory.Observations = request.Observations ?? string.Empty;
        accessory.Status = request.Status;
        accessory.UpdatedAtUtc = DateTime.UtcNow;
        accessory.UpdatedBy = user;

        var audit = new AccessoryAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(FleetAccessoryMaster),
            EntityId = accessory.Id,
            Action = "UPDATE_ACCESSORY",
            Details = $"Actualización de accesorio {accessory.Code}",
            AuditHash = Guid.NewGuid().ToString("N"),
            TimestampUtc = DateTime.UtcNow,
            PerformedBy = user
        };
        _dbContext.AccessoryAuditLogs.Add(audit);

        await _dbContext.SaveChangesAsync(ct);

        return await GetAccessoryByIdAsync(companyId, accessory.Id, ct);
    }

    public async Task<Result<bool>> DeleteAccessoryAsync(long companyId, long id, string user, CancellationToken ct = default)
    {
        var accessory = await _dbContext.FleetAccessories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, ct);

        if (accessory == null)
            return Result<bool>.Failure("Accesorio no encontrado.");

        if (companyId > 0 && accessory.CompanyId != 0 && accessory.CompanyId != companyId)
            return Result<bool>.Failure("Accesorio no encontrado o no pertenece a la empresa solicitante.");

        bool hasActiveAssignments = await _dbContext.VehicleAccessoryAssignments
            .IgnoreQueryFilters()
            .AnyAsync(a => a.CompanyId == companyId && a.AccessoryId == id && a.Status == AccessoryAssignmentStatus.Active && !a.IsDeleted, ct);

        if (hasActiveAssignments)
            return Result<bool>.Failure("No se puede eliminar el accesorio porque tiene asignaciones activas en unidades u operadores.");

        accessory.IsDeleted = true;
        accessory.DeletedAtUtc = DateTime.UtcNow;
        accessory.DeletedBy = user;

        var audit = new AccessoryAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(FleetAccessoryMaster),
            EntityId = accessory.Id,
            Action = "DELETE_ACCESSORY",
            Details = $"Baja lógica de accesorio {accessory.Code}",
            AuditHash = Guid.NewGuid().ToString("N"),
            TimestampUtc = DateTime.UtcNow,
            PerformedBy = user
        };
        _dbContext.AccessoryAuditLogs.Add(audit);

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
