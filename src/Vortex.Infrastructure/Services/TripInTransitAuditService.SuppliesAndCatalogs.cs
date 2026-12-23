using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripInTransitAuditService
{
    public async Task<Result<IReadOnlyList<TripRequiredSupplyDto>>> GetRequiredSuppliesAsync(
        int companyId, 
        CancellationToken ct = default)
    {
        var list = await _dbContext.TripRequiredSupplies
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderBy(s => s.ItemCategory)
            .ThenBy(s => s.ItemName)
            .Select(s => MapToSupplyDto(s))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripRequiredSupplyDto>>.Success(list);
    }

    public async Task<Result<TripRequiredSupplyDto>> CreateRequiredSupplyAsync(
        CreateTripRequiredSupplyRequest request, 
        string currentUser, 
        CancellationToken ct = default)
    {
        var validation = await _supplyValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripRequiredSupplyDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var exists = await _dbContext.TripRequiredSupplies
            .AnyAsync(s => s.CompanyId == request.CompanyId && s.ItemCode == request.ItemCode && !s.IsDeleted, ct);

        if (exists)
        {
            return Result<TripRequiredSupplyDto>.Failure($"Ya existe un artículo requerido con la clave '{request.ItemCode}'.");
        }

        var supply = new TripRequiredSupply
        {
            CompanyId = request.CompanyId,
            ProductId = request.ProductId,
            ItemCode = request.ItemCode.Trim().ToUpperInvariant(),
            ItemName = request.ItemName.Trim(),
            DefaultRequiredQuantity = request.DefaultRequiredQuantity,
            UnitOfMeasure = request.UnitOfMeasure.Trim().ToUpperInvariant(),
            ItemCategory = request.ItemCategory.Trim().ToUpperInvariant(),
            RequiresSerialNumberAudit = request.RequiresSerialNumberAudit,
            Remarks = request.Remarks,
            IsActive = true,
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripRequiredSupplies.Add(supply);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripRequiredSupplyDto>.Success(MapToSupplyDto(supply));
    }

    public async Task<Result<TripRequiredSupplyDto>> GetRequiredSupplyByIdAsync(
        int id, 
        int companyId, 
        CancellationToken ct = default)
    {
        var item = await _dbContext.TripRequiredSupplies
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted && (companyId == 0 || s.CompanyId == companyId), ct);

        if (item == null)
            return Result<TripRequiredSupplyDto>.Failure($"Artículo requerido {id} no encontrado.");

        return Result<TripRequiredSupplyDto>.Success(MapToSupplyDto(item));
    }

    public async Task<Result<bool>> DeleteRequiredSupplyAsync(
        int id, 
        int companyId, 
        string currentUser, 
        CancellationToken ct = default)
    {
        var item = await _dbContext.TripRequiredSupplies
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted && (companyId == 0 || s.CompanyId == companyId), ct);

        if (item == null)
            return Result<bool>.Failure("Hubo un error al borar el registro");

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = currentUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<TripSupplyDispersionDto>>> GetSupplyDispersionsAsync(
        int companyId, 
        int? tripAssignmentId = null, 
        CancellationToken ct = default)
    {
        var query = _dbContext.TripSupplyDispersions
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (tripAssignmentId.HasValue && tripAssignmentId.Value > 0)
        {
            query = query.Where(d => d.TripAssignmentId == tripAssignmentId.Value);
        }

        var list = await query
            .OrderByDescending(d => d.DispersionDateUtc)
            .Select(d => MapToDispersionDto(d))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripSupplyDispersionDto>>.Success(list);
    }

    public async Task<Result<TripSupplyDispersionDto>> DisperseSupplyToTripAsync(
        DisperseSupplyToTripRequest request, 
        CancellationToken ct = default)
    {
        var validation = await _dispersionValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripSupplyDispersionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(request.CompanyId);
        if (policy.RequiresIso17712BoltSeals && request.SupplyName.Contains("SELLO", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(request.SerialNumbersOrTags) || !request.SerialNumbersOrTags.Contains("ISO17712", StringComparison.OrdinalIgnoreCase))
            {
                return Result<TripSupplyDispersionDto>.Failure("Seguridad Regla: La dispersión de sellos fiscales exige prefijo certificado 'ISO17712' y serie auditable.");
            }
        }

        var dispersion = new TripSupplyDispersion
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            RequiredSupplyId = request.RequiredSupplyId,
            SupplyName = request.SupplyName,
            DispersedQuantity = request.DispersedQuantity,
            UnitOfMeasure = request.UnitOfMeasure,
            SerialNumbersOrTags = request.SerialNumbersOrTags,
            DispersedToOperatorId = request.DispersedToOperatorId,
            DispersedToOperatorName = request.DispersedToOperatorName,
            DispersedToSubcontractorVendorId = request.DispersedToSubcontractorVendorId,
            SubcontractorVendorName = request.SubcontractorVendorName,
            DispersionStatus = "DISPERSED",
            DispersionDateUtc = DateTime.UtcNow,
            DispersedBy = request.DispersedBy,
            AuditNotes = request.AuditNotes,
            CreatedBy = request.DispersedBy,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripSupplyDispersions.Add(dispersion);

        var seriesInfo = string.IsNullOrWhiteSpace(request.SerialNumbersOrTags) ? "N/A" : request.SerialNumbersOrTags;
        var auditLog = new TripInTransitAuditLog
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            FieldName = "SUPPLY_DISPERSION",
            PreviousValue = "PENDIENTE",
            NewValue = $"{request.SupplyName} ({request.DispersedQuantity} {request.UnitOfMeasure})",
            ActionType = "SUPPLY_DISPATCH",
            PerformedBy = request.DispersedBy,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = $"Dispersión: {request.SupplyName}. Series: {seriesInfo}",
            IntegrityHash = policy.GenerateAuditIntegrityDigest($"DISP|{request.TripAssignmentId}|{request.RequiredSupplyId}|{request.DispersedQuantity}|{DateTime.UtcNow:s}"),
            CreatedBy = request.DispersedBy
        };
        _dbContext.TripInTransitAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripSupplyDispersionDto>.Success(MapToDispersionDto(dispersion));
    }

    public async Task<Result<IReadOnlyList<TripMovementTypeDto>>> GetMovementTypesAsync(
        int companyId, 
        CancellationToken ct = default)
    {
        var list = await _dbContext.TripMovementTypes
            .Where(m => m.CompanyId == companyId && !m.IsDeleted)
            .OrderBy(m => m.MovementCode)
            .Select(m => MapToMovementTypeDto(m))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripMovementTypeDto>>.Success(list);
    }

    public async Task<Result<TripMovementTypeDto>> CreateMovementTypeAsync(
        CreateTripMovementTypeRequest request, 
        string currentUser, 
        CancellationToken ct = default)
    {
        var validation = await _movementTypeValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripMovementTypeDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var exists = await _dbContext.TripMovementTypes
            .AnyAsync(m => m.CompanyId == request.CompanyId && m.MovementCode == request.MovementCode && !m.IsDeleted, ct);

        if (exists)
        {
            return Result<TripMovementTypeDto>.Failure($"Ya existe un tipo de movimiento con clave '{request.MovementCode}'.");
        }

        var movement = new TripMovementType
        {
            CompanyId = request.CompanyId,
            MovementCode = request.MovementCode.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            OperatorRateAmount = request.OperatorRateAmount,
            IsLoaded = request.IsLoaded,
            RequiresCustomerOrder = request.RequiresCustomerOrder,
            IsActive = true,
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripMovementTypes.Add(movement);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripMovementTypeDto>.Success(MapToMovementTypeDto(movement));
    }

    public async Task<Result<IReadOnlyList<TripEmptyConceptDto>>> GetEmptyConceptsAsync(
        int companyId, 
        CancellationToken ct = default)
    {
        var list = await _dbContext.TripEmptyConcepts
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.ConceptCode)
            .Select(c => MapToEmptyConceptDto(c))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripEmptyConceptDto>>.Success(list);
    }

    public async Task<Result<TripEmptyConceptDto>> CreateEmptyConceptAsync(
        CreateTripEmptyConceptRequest request, 
        string currentUser, 
        CancellationToken ct = default)
    {
        var validation = await _emptyConceptValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripEmptyConceptDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var exists = await _dbContext.TripEmptyConcepts
            .AnyAsync(c => c.CompanyId == request.CompanyId && c.ConceptCode == request.ConceptCode && !c.IsDeleted, ct);

        if (exists)
        {
            return Result<TripEmptyConceptDto>.Failure($"Ya existe un concepto de viaje con clave '{request.ConceptCode}'.");
        }

        var concept = new TripEmptyConcept
        {
            CompanyId = request.CompanyId,
            ConceptCode = request.ConceptCode.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            IsPayableToDriver = request.IsPayableToDriver,
            IsBillableToCustomer = request.IsBillableToCustomer,
            DefaultRate = request.DefaultRate,
            IsActive = true,
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripEmptyConcepts.Add(concept);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripEmptyConceptDto>.Success(MapToEmptyConceptDto(concept));
    }

    public async Task<Result<IReadOnlyList<TripInTransitAuditLogDto>>> GetAuditLogsAsync(
        int companyId, 
        int tripAssignmentId, 
        CancellationToken ct = default)
    {
        var list = await _dbContext.TripInTransitAuditLogs
            .Where(l => l.CompanyId == companyId && l.TripAssignmentId == tripAssignmentId && !l.IsDeleted)
            .OrderByDescending(l => l.EventTimestampUtc)
            .Select(l => MapToAuditLogDto(l))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripInTransitAuditLogDto>>.Success(list);
    }

    public async Task<Result<TripInTransitAuditLogDto>> CreateAuditLogAsync(
        RecordTripAuditLogRequest request, 
        CancellationToken ct = default)
    {
        var validation = await _auditLogValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TripInTransitAuditLogDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _policyProvider.GetPolicy<ITripInTransitAuditPolicy>(request.CompanyId);
        var hash = policy.GenerateAuditIntegrityDigest($"{request.CompanyId}|{request.TripAssignmentId}|{request.FieldName}|{request.NewValue}|{DateTime.UtcNow:s}");

        var log = new TripInTransitAuditLog
        {
            CompanyId = request.CompanyId,
            TripAssignmentId = request.TripAssignmentId,
            WaybillNumber = request.WaybillNumber,
            FieldName = request.FieldName,
            PreviousValue = request.PreviousValue,
            NewValue = request.NewValue,
            ActionType = request.ActionType,
            PerformedBy = request.PerformedBy,
            EventTimestampUtc = DateTime.UtcNow,
            Comments = request.Comments,
            IntegrityHash = hash,
            CreatedBy = request.PerformedBy
        };

        _dbContext.TripInTransitAuditLogs.Add(log);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripInTransitAuditLogDto>.Success(MapToAuditLogDto(log));
    }
}
