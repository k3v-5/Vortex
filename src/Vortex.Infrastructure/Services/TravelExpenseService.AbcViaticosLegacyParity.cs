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

public partial class TravelExpenseService
{
    public async Task<Result<IReadOnlyList<TravelExpenseReasonLegacyDto>>> ListReasonsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<TravelExpenseReasonLegacyDto>>.Failure("Empresa requerida.");
        }

        var rows = await _dbContext.TravelExpenseReasons
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.IsActive)
            .OrderBy(r => r.Description)
            .Select(r => new TravelExpenseReasonLegacyDto(
                r.Id,
                r.CompanyId,
                r.Description,
                r.RequiresUnitSelection,
                r.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TravelExpenseReasonLegacyDto>>.Success(rows);
    }

    public async Task<Result<TravelExpenseReasonLegacyDto>> SaveReasonLegacyAsync(
        SaveTravelExpenseReasonLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.Description))
        {
            return Result<TravelExpenseReasonLegacyDto>.Failure("Empresa y descripción de motivo son requeridas.");
        }

        var normalizedDesc = request.Description.Trim();
        var duplicateExists = await _dbContext.TravelExpenseReasons
            .IgnoreQueryFilters()
            .AnyAsync(r => !r.IsDeleted
                && r.CompanyId == request.CompanyId
                && r.Description.ToUpper() == normalizedDesc.ToUpper()
                && r.Id != request.Id, ct);

        if (duplicateExists)
        {
            return Result<TravelExpenseReasonLegacyDto>.Failure("Ya existe un motivo de viático con esa descripción.");
        }

        var requiresUnit = request.RequiresUnitSelection
            || normalizedDesc.Equals("RESCATE", StringComparison.OrdinalIgnoreCase);

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        TravelExpenseReasonCatalog entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.TravelExpenseReasons
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
            {
                return Result<TravelExpenseReasonLegacyDto>.Failure("Motivo de viático no encontrado.");
            }

            entity.Description = normalizedDesc;
            entity.RequiresUnitSelection = requiresUnit;
            entity.UpdatedAtUtc = utcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new TravelExpenseReasonCatalog
            {
                CompanyId = request.CompanyId,
                Description = normalizedDesc,
                RequiresUnitSelection = requiresUnit,
                IsActive = true,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.TravelExpenseReasons.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TravelExpenseReasonLegacyDto>.Success(new TravelExpenseReasonLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Description,
            entity.RequiresUnitSelection,
            entity.IsActive));
    }

    public async Task<Result<TravelExpenseLegacyRequestDto>> GetLegacyRequestByIdAsync(
        int companyId,
        int advanceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || advanceId <= 0)
        {
            return Result<TravelExpenseLegacyRequestDto>.Failure("Empresa y solicitud son requeridos.");
        }

        var advance = await _dbContext.TravelExpenseAdvances
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == advanceId, ct);

        if (advance is null)
        {
            return Result<TravelExpenseLegacyRequestDto>.Failure("Solicitud de viáticos no encontrada.");
        }

        return Result<TravelExpenseLegacyRequestDto>.Success(await BuildLegacyDtoAsync(advance, ct));
    }

    public async Task<Result<TravelExpenseLegacyRequestDto>> SaveLegacyRequestAsync(
        SaveTravelExpenseLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new SaveTravelExpenseLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<TravelExpenseLegacyRequestDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var employee = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == request.CompanyId && e.Id == request.EmployeeId, ct);

        if (employee is null)
        {
            return Result<TravelExpenseLegacyRequestDto>.Failure("El trabajador solicitante no existe en la empresa.");
        }

        var reason = await _dbContext.TravelExpenseReasons
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.ReasonId, ct);

        if (reason is null)
        {
            return Result<TravelExpenseLegacyRequestDto>.Failure("El motivo de viaje seleccionado no existe.");
        }

        var mustHaveUnit = reason.RequiresUnitSelection
            || reason.Description.Trim().Equals("RESCATE", StringComparison.OrdinalIgnoreCase);

        if (mustHaveUnit && !request.UsesCompanyVehicle && (request.UnitId ?? 0) <= 0 && string.IsNullOrWhiteSpace(request.VehicleUnitCode))
        {
            return Result<TravelExpenseLegacyRequestDto>.Failure(
                $"El motivo '{reason.Description}' requiere asignar unidad o vehículo de empresa.");
        }

        var effectiveAmount = request.IsReimbursement ? 0m : decimal.Round(request.RequestedAmount, 2, MidpointRounding.AwayFromZero);
        var effectiveUnitId = request.UsesCompanyVehicle || mustHaveUnit ? request.UnitId : null;
        var effectiveVehicleCode = request.UsesCompanyVehicle || mustHaveUnit
            ? request.VehicleUnitCode?.Trim() ?? string.Empty
            : string.Empty;

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        TravelExpenseAdvance advance;
        TravelExpenseRequestExtension ext;

        if (request.Id > 0)
        {
            advance = await _dbContext.TravelExpenseAdvances
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == request.CompanyId && a.Id == request.Id, ct)
                ?? null!;

            if (advance is null)
            {
                return Result<TravelExpenseLegacyRequestDto>.Failure("Solicitud de viáticos no encontrada.");
            }

            ext = await _dbContext.TravelExpenseRequestExtensions
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TravelExpenseAdvanceId == advance.Id, ct)
                ?? null!;

            var currentLegacyStatus = ext?.LegacyStatusLabel ?? ResolveLegacyStatusLabel(advance.Status);
            if (currentLegacyStatus is "AUTORIZADA" or "LIBERADO" or "CANCELADA")
            {
                return Result<TravelExpenseLegacyRequestDto>.Failure(
                    $"La solicitud en estatus '{currentLegacyStatus}' no admite modificaciones.");
            }

            advance.EmployeeId = employee.Id;
            advance.EmployeeNumber = employee.EmployeeNumber;
            advance.EmployeeFullName = employee.FullName;
            advance.VehicleUnitCode = effectiveVehicleCode;
            advance.DestinationCity = request.DestinationCity.Trim();
            advance.RequestedAmount = effectiveAmount;
            advance.DepartureDateUtc = request.RequestDateUtc;
            advance.EstimatedReturnDateUtc = request.EstimatedReturnDateUtc;
            advance.Purpose = reason.Description;
            advance.Notes = request.Notes?.Trim() ?? string.Empty;
            advance.UpdatedAtUtc = utcNow;
            advance.UpdatedBy = actor;

            if (ext is null)
            {
                ext = CreateExtension(request, advance.Id, reason, effectiveUnitId, actor, utcNow);
                _dbContext.TravelExpenseRequestExtensions.Add(ext);
            }
            else
            {
                ext.ReasonId = reason.Id;
                ext.ReasonDescription = reason.Description;
                ext.DestinationStateId = request.DestinationStateId;
                ext.DestinationStateName = request.DestinationStateName?.Trim() ?? string.Empty;
                ext.UnitId = effectiveUnitId;
                ext.UsesCompanyVehicle = request.UsesCompanyVehicle;
                ext.VehicleTypeCode = request.VehicleTypeCode?.Trim() ?? string.Empty;
                ext.VehicleSelectionMode = request.VehicleSelectionMode;
                ext.IsReimbursement = request.IsReimbursement;
                ext.PolicyConceptText = request.PolicyConceptText?.Trim() ?? string.Empty;
                ext.UpdatedAtUtc = utcNow;
                ext.UpdatedBy = actor;
            }
        }
        else
        {
            var seq = await _dbContext.TravelExpenseAdvances
                .IgnoreQueryFilters()
                .CountAsync(a => a.CompanyId == request.CompanyId, ct) + 1;

            advance = new TravelExpenseAdvance
            {
                CompanyId = request.CompanyId,
                Folio = $"VIA-{utcNow:yyyyMMdd}-{seq:D4}",
                EmployeeId = employee.Id,
                EmployeeNumber = employee.EmployeeNumber,
                EmployeeFullName = employee.FullName,
                VehicleUnitCode = effectiveVehicleCode,
                DestinationCity = request.DestinationCity.Trim(),
                EstimatedTripDays = Math.Max(1, (int)Math.Ceiling((request.EstimatedReturnDateUtc - request.RequestDateUtc).TotalDays)),
                RequestedAmount = effectiveAmount,
                Status = TravelExpenseStatus.Solicitado,
                DepartureDateUtc = request.RequestDateUtc,
                EstimatedReturnDateUtc = request.EstimatedReturnDateUtc,
                Purpose = reason.Description,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.TravelExpenseAdvances.Add(advance);
            await _dbContext.SaveChangesAsync(ct);

            ext = CreateExtension(request, advance.Id, reason, effectiveUnitId, actor, utcNow);
            _dbContext.TravelExpenseRequestExtensions.Add(ext);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TravelExpenseLegacyRequestDto>.Success(await BuildLegacyDtoAsync(advance, ct));
    }

    private async Task<TravelExpenseLegacyRequestDto> BuildLegacyDtoAsync(TravelExpenseAdvance advance, CancellationToken ct)
    {
        var ext = await _dbContext.TravelExpenseRequestExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == advance.CompanyId && x.TravelExpenseAdvanceId == advance.Id, ct);

        var companions = await _dbContext.TravelExpenseRequestCompanions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == advance.CompanyId && c.TravelExpenseAdvanceId == advance.Id)
            .OrderBy(c => c.CompanionFullName)
            .Select(c => new TravelExpenseCompanionLegacyDto(
                c.Id,
                c.TravelExpenseAdvanceId,
                c.CompanionEmployeeId,
                c.CompanionFullName,
                c.Status))
            .ToListAsync(ct);

        var statusLabel = ext?.LegacyStatusLabel ?? ResolveLegacyStatusLabel(advance.Status);
        var permissions = new TravelExpenseButtonPermissionsDto(
            CanSave: statusLabel is "REGISTRADA" or "REVISION" or "DEVUELTO",
            CanDelete: statusLabel == "REGISTRADA" && advance.DisbursedAmount <= 0m,
            CanSendToReview: statusLabel == "REGISTRADA",
            CanManageCompanions: statusLabel is "REGISTRADA" or "REVISION");

        return new TravelExpenseLegacyRequestDto(
            advance.Id,
            advance.CompanyId,
            advance.Folio,
            advance.EmployeeId,
            advance.EmployeeFullName,
            advance.DepartureDateUtc,
            advance.EstimatedReturnDateUtc,
            ext?.ReasonId ?? 0,
            ext?.ReasonDescription ?? advance.Purpose,
            advance.DestinationCity,
            ext?.DestinationStateId,
            ext?.DestinationStateName ?? string.Empty,
            ext?.UnitId,
            advance.VehicleUnitCode,
            ext?.UsesCompanyVehicle ?? !string.IsNullOrWhiteSpace(advance.VehicleUnitCode),
            ext?.VehicleTypeCode ?? string.Empty,
            ext?.VehicleSelectionMode ?? 0,
            ext?.IsReimbursement ?? false,
            advance.RequestedAmount,
            ext?.PolicyConceptText ?? string.Empty,
            advance.Notes,
            statusLabel,
            ext?.SentToReviewAtUtc,
            permissions,
            companions);
    }

    private static TravelExpenseRequestExtension CreateExtension(
        SaveTravelExpenseLegacyRequest request,
        int advanceId,
        TravelExpenseReasonCatalog reason,
        int? effectiveUnitId,
        string actor,
        DateTime utcNow) => new()
        {
            CompanyId = request.CompanyId,
            TravelExpenseAdvanceId = advanceId,
            ReasonId = reason.Id,
            ReasonDescription = reason.Description,
            DestinationStateId = request.DestinationStateId,
            DestinationStateName = request.DestinationStateName?.Trim() ?? string.Empty,
            UnitId = effectiveUnitId,
            UsesCompanyVehicle = request.UsesCompanyVehicle,
            VehicleTypeCode = request.VehicleTypeCode?.Trim() ?? string.Empty,
            VehicleSelectionMode = request.VehicleSelectionMode,
            IsReimbursement = request.IsReimbursement,
            PolicyConceptText = request.PolicyConceptText?.Trim() ?? string.Empty,
            LegacyStatusLabel = "REGISTRADA",
            CreatedBy = actor,
            CreatedAtUtc = utcNow
        };

    private static string ResolveLegacyStatusLabel(TravelExpenseStatus status) => status switch
    {
        TravelExpenseStatus.Borrador or TravelExpenseStatus.Solicitado => "REGISTRADA",
        TravelExpenseStatus.Autorizado => "AUTORIZADA",
        TravelExpenseStatus.Dispersado or TravelExpenseStatus.EnComprobacion or TravelExpenseStatus.Comprobado or TravelExpenseStatus.Liquidado => "LIBERADO",
        TravelExpenseStatus.Cancelado => "CANCELADA",
        _ => "REGISTRADA"
    };
}
