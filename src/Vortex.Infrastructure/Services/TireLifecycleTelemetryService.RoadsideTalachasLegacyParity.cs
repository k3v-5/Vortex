using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleTelemetryService
{
    public async Task<Result<IReadOnlyList<TirePatchRepairTypeDto>>> ListTirePatchRepairTypesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TirePatchRepairTypeDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.TirePatchRepairTypeCatalogItems
            .AsNoTracking()
            .Where(t => (t.CompanyId == companyId || t.CompanyId == 0) && !t.IsDeleted && t.Status == "ACTIVO")
            .OrderBy(t => t.Name)
            .Select(t => new TirePatchRepairTypeDto(t.Id, t.CompanyId, t.Name, t.Description, t.DefaultCost, t.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TirePatchRepairTypeDto>>.Success(items);
    }

    public async Task<Result<TirePatchRepairTypeDto>> SaveTirePatchRepairTypeLegacyAsync(
        int companyId,
        SaveTirePatchRepairTypeRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TirePatchRepairTypeDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<TirePatchRepairTypeDto>.Failure("El nombre del tipo de reparación es obligatorio.");
        if (request.DefaultCost < 0m)
            return Result<TirePatchRepairTypeDto>.Failure("El costo base no puede ser negativo.");

        var name = request.Name.Trim().ToUpperInvariant();
        var currentId = request.Id ?? 0;
        var duplicate = await _dbContext.TirePatchRepairTypeCatalogItems
            .AnyAsync(t => t.CompanyId == companyId && !t.IsDeleted && t.Id != currentId && t.Name.ToUpper() == name, ct);
        if (duplicate)
            return Result<TirePatchRepairTypeDto>.Failure("Ya existe un tipo de reparación con ese nombre.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        TirePatchRepairTypeCatalogItem? entity;
        if (currentId > 0)
        {
            entity = await _dbContext.TirePatchRepairTypeCatalogItems
                .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == currentId && !t.IsDeleted, ct);
            if (entity is null)
                return Result<TirePatchRepairTypeDto>.Failure("Tipo de reparación no encontrado.");

            entity.Name = name;
            entity.Description = request.Description?.Trim() ?? string.Empty;
            entity.DefaultCost = request.DefaultCost;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new TirePatchRepairTypeCatalogItem
            {
                CompanyId = companyId,
                Name = name,
                Description = request.Description?.Trim() ?? string.Empty,
                DefaultCost = request.DefaultCost,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TirePatchRepairTypeCatalogItems.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<TirePatchRepairTypeDto>.Success(
            new TirePatchRepairTypeDto(entity.Id, entity.CompanyId, entity.Name, entity.Description, entity.DefaultCost, entity.Status));
    }

    public async Task<Result<IReadOnlyList<TireRoadsideRepairLegacyDto>>> ListRoadsideRepairsLegacyAsync(
        int companyId,
        int? operatorId = null,
        int? supplierId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TireRoadsideRepairLegacyDto>>.Failure("Empresa requerida.");

        var query = from s in _dbContext.TireRoadsideEmergencyServices.AsNoTracking()
                    join x in _dbContext.TireRoadsideLegacyExtensions.AsNoTracking()
                        on s.Id equals x.TireRoadsideEmergencyServiceId
                    where s.CompanyId == companyId && !s.IsDeleted && !x.IsDeleted
                    select new { s, x };

        if (operatorId.HasValue && operatorId.Value > 0)
            query = query.Where(r => r.x.OperatorId == operatorId.Value);

        if (supplierId.HasValue && supplierId.Value > 0)
            query = query.Where(r => r.x.SupplierId == supplierId.Value);

        var rows = await query.OrderByDescending(r => r.s.ServiceDateUtc).ThenByDescending(r => r.s.Id).ToListAsync(ct);
        var dtos = rows.Select(r => MapRoadsideLegacyDto(r.s, r.x)).ToList();
        return Result<IReadOnlyList<TireRoadsideRepairLegacyDto>>.Success(dtos);
    }

    public async Task<Result<TireRoadsideRepairLegacyDto>> GetRoadsideRepairLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireRoadsideRepairLegacyDto>.Failure("Empresa requerida.");

        var row = await (from s in _dbContext.TireRoadsideEmergencyServices.AsNoTracking()
                         join x in _dbContext.TireRoadsideLegacyExtensions.AsNoTracking()
                             on s.Id equals x.TireRoadsideEmergencyServiceId
                         where s.CompanyId == companyId && s.Id == id && !s.IsDeleted && !x.IsDeleted
                         select new { s, x }).FirstOrDefaultAsync(ct);

        return row is null
            ? Result<TireRoadsideRepairLegacyDto>.Failure("Registro de talacha no encontrado.")
            : Result<TireRoadsideRepairLegacyDto>.Success(MapRoadsideLegacyDto(row.s, row.x));
    }

    public async Task<Result<SaveTireRoadsideRepairLegacyResultDto>> SaveRoadsideRepairLegacyAsync(
        int companyId,
        SaveTireRoadsideRepairLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SaveTireRoadsideRepairLegacyResultDto>.Failure("Empresa requerida.");
        if (request.PositionNumber <= 0)
            return Result<SaveTireRoadsideRepairLegacyResultDto>.Failure("La posición de llanta debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.RouteLocation))
            return Result<SaveTireRoadsideRepairLegacyResultDto>.Failure("La ubicación de carretera es obligatoria.");
        if (request.Cost <= 0m)
            return Result<SaveTireRoadsideRepairLegacyResultDto>.Failure("El costo de la talacha debe ser mayor a cero.");
        if (request.OperatorReimbursement && request.SupplierPayment)
            return Result<SaveTireRoadsideRepairLegacyResultDto>.Failure("No se puede marcar simultáneamente reembolso a operador y pago a proveedor.");

        TirePatchRepairTypeCatalogItem? catalogRepair = null;
        if (request.RepairTypeCatalogId.HasValue && request.RepairTypeCatalogId.Value > 0)
        {
            catalogRepair = await _dbContext.TirePatchRepairTypeCatalogItems
                .AsNoTracking()
                .FirstOrDefaultAsync(t => (t.CompanyId == companyId || t.CompanyId == 0) && t.Id == request.RepairTypeCatalogId.Value && !t.IsDeleted, ct);
        }

        var repairTypeName = catalogRepair?.Name ?? request.RepairTypeName?.Trim().ToUpperInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(repairTypeName))
            return Result<SaveTireRoadsideRepairLegacyResultDto>.Failure("El tipo de reparación de talacha es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var tireCode = string.IsNullOrWhiteSpace(request.TireCode) ? "SIN-ECO" : request.TireCode.Trim().ToUpperInvariant();
        var unitPlate = string.IsNullOrWhiteSpace(request.UnitPlate) ? "SIN-PLACA" : request.UnitPlate.Trim().ToUpperInvariant();
        var posCode = $"POS-{request.PositionNumber:D2}";
        var supplierName = string.IsNullOrWhiteSpace(request.SupplierName)
            ? (request.SupplierId > 0 ? $"PROVEEDOR-{request.SupplierId}" : "AUXILIO_RUTA")
            : request.SupplierName.Trim();
        var operatorName = string.IsNullOrWhiteSpace(request.OperatorName)
            ? (request.OperatorId > 0 ? $"OPERADOR-{request.OperatorId}" : "SIN_OPERADOR")
            : request.OperatorName.Trim();

        var policy = _tenantPolicyProvider.GetPolicy<ITireLifecycleTelemetryPolicy>(companyId);
        var seal = policy.GenerateTireDigitalSeal(tireCode, unitPlate, posCode, request.Cost, 0m, actor, companyId);

        TireRoadsideEmergencyService? entity;
        TireRoadsideLegacyExtension? ext;
        int actionResult;
        string message;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.TireRoadsideEmergencyServices
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.Id.Value && !s.IsDeleted, ct);
            if (entity is null)
                return Result<SaveTireRoadsideRepairLegacyResultDto>.Failure("Registro de talacha no encontrado.");

            ext = await _dbContext.TireRoadsideLegacyExtensions
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.TireRoadsideEmergencyServiceId == entity.Id && !x.IsDeleted, ct);

            entity.TireCode = tireCode;
            entity.UnitPlate = unitPlate;
            entity.PositionCode = posCode;
            entity.RouteLocation = request.RouteLocation.Trim();
            entity.RepairType = repairTypeName;
            entity.ServiceProviderName = supplierName;
            entity.ServiceCost = request.Cost;
            entity.ServiceDateUtc = request.ServiceDateUtc == default ? entity.ServiceDateUtc : request.ServiceDateUtc;
            entity.DriverLicenseNumber = operatorName;
            entity.AuthorizedByUsername = actor;
            entity.SelloDigitalSha256 = seal;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            actionResult = 0;
            message = "Talacha actualizada correctamente.";
        }
        else
        {
            var seq = await _dbContext.TireRoadsideEmergencyServices
                .IgnoreQueryFilters()
                .CountAsync(s => s.CompanyId == companyId, ct) + 1;

            entity = new TireRoadsideEmergencyService
            {
                CompanyId = companyId,
                ServiceFolio = $"TAL-{now:yyyy}-{seq:D5}",
                TireCode = tireCode,
                UnitPlate = unitPlate,
                PositionCode = posCode,
                RouteLocation = request.RouteLocation.Trim(),
                RepairType = repairTypeName,
                ServiceProviderName = supplierName,
                ServiceCost = request.Cost,
                ServiceDateUtc = request.ServiceDateUtc == default ? now : request.ServiceDateUtc,
                DriverLicenseNumber = operatorName,
                AuthorizedByUsername = actor,
                SelloDigitalSha256 = seal,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TireRoadsideEmergencyServices.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            ext = null;
            actionResult = 1;
            message = "Talacha guardada correctamente.";
        }

        if (ext is null)
        {
            ext = new TireRoadsideLegacyExtension
            {
                CompanyId = companyId,
                TireRoadsideEmergencyServiceId = entity.Id,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TireRoadsideLegacyExtensions.Add(ext);
        }

        ext.SupplierId = request.SupplierId;
        ext.OperatorId = request.OperatorId;
        ext.PositionNumber = request.PositionNumber;
        ext.RepairTypeCatalogId = catalogRepair?.Id ?? request.RepairTypeCatalogId;
        ext.Cost = request.Cost;
        ext.EvidenceFileName = request.EvidenceFileName?.Trim() ?? string.Empty;
        ext.EvidenceContentBase64 = request.EvidenceContentBase64?.Trim() ?? string.Empty;
        ext.OperatorReimbursement = request.OperatorReimbursement;
        ext.SupplierPayment = request.SupplierPayment;
        ext.Status = "ACTIVO";
        ext.UpdatedAtUtc = now;
        ext.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<SaveTireRoadsideRepairLegacyResultDto>.Success(
            new SaveTireRoadsideRepairLegacyResultDto(actionResult, message, MapRoadsideLegacyDto(entity, ext)));
    }

    public async Task<Result<string>> DeleteRoadsideRepairLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.TireRoadsideEmergencyServices
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Registro de talacha no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        var ext = await _dbContext.TireRoadsideLegacyExtensions
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.TireRoadsideEmergencyServiceId == entity.Id && !x.IsDeleted, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.Status = "CANCELADO";
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó el registro.");
    }

    private static TireRoadsideRepairLegacyDto MapRoadsideLegacyDto(TireRoadsideEmergencyService s, TireRoadsideLegacyExtension x) => new(
        s.Id,
        s.CompanyId,
        s.ServiceFolio,
        x.SupplierId,
        s.ServiceProviderName,
        x.OperatorId,
        s.DriverLicenseNumber,
        s.TireCode,
        s.UnitPlate,
        x.PositionNumber,
        s.PositionCode,
        s.RouteLocation,
        s.ServiceDateUtc,
        x.RepairTypeCatalogId,
        s.RepairType,
        x.Cost,
        x.EvidenceFileName,
        !string.IsNullOrWhiteSpace(x.EvidenceContentBase64),
        x.OperatorReimbursement,
        x.SupplierPayment,
        x.Status,
        s.SelloDigitalSha256);
}
